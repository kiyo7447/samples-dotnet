const express = require("express");

//
// Setup event handlers.
//
function setupHandlers(app) {
    // ... THIS IS A STUB MICROSERVICE: SETUP YOUR HTTP ROUTES HERE ...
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
    console.log("Hello world!");
    
    return startHttpServer();
}

main()
    .then(() => console.log("Microservice online."))
    .catch(err => {
        console.error("Microservice failed to start.");
        console.error(err && err.stack || err);
        process.exit(1); // 接続が残っていても終了する。
    });