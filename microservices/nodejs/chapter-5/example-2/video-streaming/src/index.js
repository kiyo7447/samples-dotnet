const express = require("express");
const fs = require("fs");
const { pipeline } = require("stream");

//
// Send the "viewed" to the history microservice.
//
async function sendViewedMessage(videoPath) {
    try {
        const response = await fetch("http://history/viewed", {
            method: "POST", // Sets the request method as POST.
            headers: {
                "Content-Type": "application/json", // Sets the content type for the request's body.
            },
            body: JSON.stringify({ videoPath }), // Body of the HTTP POST request.
        });
        if (!response.ok) {
            throw new Error(`History microservice returned ${response.status}.`);
        }
        console.log("Sent 'viewed' message to history microservice.");
    }
    catch (err) { // 履歴の記録に失敗しても、動画の配信は続ける。
        console.error("Failed to send 'viewed' message!");
        console.error(err && err.stack || err);
    }
}

//
// Setup event handlers.
//
function setupHandlers(app) {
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

            sendViewedMessage(videoPath); // Send message to "history" microservice that this video has been "viewed".
        });
    });
}

//
// Start the HTTP server.
//
function startHttpServer() {
    return new Promise((resolve, reject) => { // Wrap in a promise so we can be notified when the server has started.
        const app = express();
        setupHandlers(app);
        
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
    return startHttpServer();
}

main()
    .then(() => console.log("Microservice online."))
    .catch(err => {
        console.error("Microservice failed to start.");
        console.error(err && err.stack || err);
        process.exit(1); // 接続が残っていても終了する。
    });