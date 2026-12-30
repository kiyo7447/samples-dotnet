const express = require("express");
const mongodb = require("mongodb");
const amqp = require('amqplib');

if (!process.env.DBHOST) {
    throw new Error("Please specify the database host using environment variable DBHOST.");
}

if (!process.env.DBNAME) {
    throw new Error("Please specify the name of the database using environment variable DBNAME");
}

if (!process.env.RABBIT) {
    throw new Error("Please specify the name of the RabbitMQ host using environment variable RABBIT");
}

const DBHOST = process.env.DBHOST;
const DBNAME = process.env.DBNAME;
const RABBIT = process.env.RABBIT;

//
// Connect to the database.
//
function connectDb() {
    return mongodb.MongoClient.connect(DBHOST) 
        .then(client => {
            return client.db(DBNAME);
        });
}

//
// Connect to the RabbitMQ server.
//
function connectRabbit() {

    console.log(`Connecting to RabbitMQ server at ${new URL(RABBIT).host}.`); // 接続文字列にはパスワードが含まれるため、ホストだけを出力する。

    return amqp.connect(RABBIT) // Connect to the RabbitMQ server.
        .then(messagingConnection => {
            console.log("Connected to RabbitMQ.");

            return messagingConnection.createChannel(); // Create a RabbitMQ messaging channel.
        });
}

//
// Setup event handlers.
//
function setupHandlers(app, db, messageChannel) {

    const videosCollection = db.collection("videos");

    // ... YOU CAN PUT HTTP ROUTES AND OTHER MESSAGE HANDLERS HERE ...

    function consumeViewedMessage(msg) { // Handler for coming messages.
        console.log("Received a 'viewed' message");

        let videoPath;
        try {
            videoPath = JSON.parse(msg.content.toString()).videoPath; // Parse the JSON message.
        }
        catch (err) {
            console.error("メッセージの形式が正しくないため、破棄します。", err);
            messageChannel.nack(msg, false, false);
            return;
        }

        // ackが届く前に接続が切れると、同じメッセージがもう一度届く。
        // 視聴のIDを_id（重複できない）に使い、二重に登録しない。
        const view = { videoPath: videoPath };
        if (msg.properties.messageId) {
            view._id = msg.properties.messageId;
        }

        return videosCollection.insertOne(view) // Record the "view" in the database.
            .catch(err => {
                if (err.code !== 11000) { // 11000: 同じ_idが登録済み
                    throw err;
                }
                console.log("このメッセージは登録済みです。");
            })
            .then(() => {
                console.log("Acknowledging message was handled.");
                
                messageChannel.ack(msg); // If there is no error, acknowledge the message.
            })
            .catch(err => {
                console.error("メッセージの処理に失敗しました。", err);
                // データベースが一時的に使えないときに備えて、少し待ってからキューに戻す。捨てると視聴履歴が失われる。
                setTimeout(() => messageChannel.nack(msg, false, true), 5000);
            });
    };

    return messageChannel.assertExchange("viewed", "fanout") // Assert that we have a "viewed" exchange.
        .then(() => {
            // 停止している間のメッセージも残るように、名前を付けたキューを使う。
            // recommendationsのような匿名のキューは、接続が切れると削除される。
            return messageChannel.assertQueue("history.viewed", { durable: true });
        })
        .then(response => {
            const queueName = response.queue;
            console.log(`Created queue ${queueName}, binding it to "viewed" exchange.`);
            return messageChannel.bindQueue(queueName, "viewed", "") // Bind the queue to the exchange.
                .then(() => {
                    return messageChannel.consume(queueName, consumeViewedMessage); // Start receiving messages from the queue.
                });
        });
}

//
// Start the HTTP server.
//
async function startHttpServer(db, messageChannel) {
    const app = express();
    app.use(express.json()); // Enable JSON body for HTTP requests.
    await setupHandlers(app, db, messageChannel); // Wait until the message handlers are ready.

    return new Promise((resolve, reject) => { // Wrap in a promise so we can be notified when the server has started.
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
    return connectDb()                                          // Connect to the database...
        .then(db => {                                           // then...
            return connectRabbit()                              // connect to RabbitMQ...
                .then(messageChannel => {                       // then...
                    return startHttpServer(db, messageChannel); // start the HTTP server.
                });
        });
}

main()
    .then(() => console.log("Microservice online."))
    .catch(err => {
        console.error("Microservice failed to start.");
        console.error(err && err.stack || err);
        process.exit(1); // 接続が残っていても終了する。
    });