const express = require("express");
const fs = require("fs");
const { pipeline } = require("stream");
const { randomUUID } = require("crypto");
const amqp = require('amqplib');

if (!process.env.RABBIT) {
    throw new Error("Please specify the name of the RabbitMQ host using environment variable RABBIT");
}

const RABBIT = process.env.RABBIT;

//
// Connect to the RabbitMQ server.
//
function connectRabbit() {

    console.log(`Connecting to RabbitMQ server at ${new URL(RABBIT).host}.`); // 接続文字列にはパスワードが含まれるため、ホストだけを出力する。

    return amqp.connect(RABBIT) // Connect to the RabbitMQ server.
        .then(connection => {
            console.log("Connected to RabbitMQ.");

            return connection.createChannel() // Create a RabbitMQ messaging channel.
                .then(messageChannel => {
                    return messageChannel.assertExchange("viewed", "fanout") // Assert that we have a "viewed" exchange.
                        .then(() => {
                            // historyより先に起動しても、送ったメッセージが失われないように、ここでもキューを作る。
                            // キューのないexchangeに送ったメッセージは、どこにも残らない。
                            return messageChannel.assertQueue("history.viewed", { durable: true });
                        })
                        .then(() => {
                            return messageChannel.bindQueue("history.viewed", "viewed", "");
                        })
                        .then(() => {
                            return messageChannel;
                        });
                });
        });
}

//
// Send the "viewed" to the history microservice.
//
function sendViewedMessage(messageChannel, videoPath) {
    console.log(`Publishing message on "viewed" exchange.`);
        
    const msg = { videoPath: videoPath };
    const jsonMsg = JSON.stringify(msg);
    messageChannel.publish("viewed", "", Buffer.from(jsonMsg), {
        persistent: true,
        messageId: randomUUID(), // 視聴ごとのID。同じメッセージが2回届いたときに、受信側が見分ける。
    }); // Publish message to the "viewed" exchange.
}

//
// Setup event handlers.
//
function setupHandlers(app, messageChannel) {
    app.get("/video", (req, res) => { // Route for streaming video.

        const videoPath = "./videos/SampleVideo_1280x720_1mb.mp4";
        fs.stat(videoPath, (err, stats) => {
            if (err) {
                console.error("An error occurred ");
                res.sendStatus(500);
                return;
            }
    
            res.writeHead(200, {
                "Content-Length": stats.size,
                "Content-Type": "video/mp4",
            });
    
            pipeline(fs.createReadStream(videoPath), res, err => {
                if (err && err.code !== "ERR_STREAM_PREMATURE_CLOSE") { // 視聴者が途中で閉じたときは無視する。
                    console.error("動画の配信に失敗しました。", err);
                }
            });

            sendViewedMessage(messageChannel, videoPath); // Send message to "history" microservice that this video has been "viewed".
        });
    });
}

//
// Start the HTTP server.
//
function startHttpServer(messageChannel) {
    return new Promise((resolve, reject) => { // Wrap in a promise so we can be notified when the server has started.
        const app = express();
        setupHandlers(app, messageChannel);

        const port = process.env.PORT && parseInt(process.env.PORT) || 3000;
        app.listen(port, err => {
            // Express 5では、待ち受けに失敗したときもこのコールバックが呼ばれる。
            if (err) {
                reject(err);
                return;
            }
            resolve(); // HTTP server is listening, resolve the promise.
        });
    });
}

//
// Application entry point.
//
function main() {
    return connectRabbit()                          // Connect to RabbitMQ...
        .then(messageChannel => {                   // then...
            return startHttpServer(messageChannel); // start the HTTP server.
        });
}

main()
    .then(() => console.log("Microservice online."))
    .catch(err => {
        console.error("Microservice failed to start.");
        console.error(err && err.stack || err);
        process.exit(1); // 接続が残っていても終了する。
    });