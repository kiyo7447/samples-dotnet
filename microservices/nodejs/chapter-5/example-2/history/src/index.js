const express = require("express");
const mongodb = require("mongodb");

if (!process.env.DBHOST) {
    throw new Error("Please specify the database host using environment variable DBHOST.");
}

if (!process.env.DBNAME) {
    throw new Error("Please specify the name of the database using environment variable DBNAME");
}

const DBHOST = process.env.DBHOST;
const DBNAME = process.env.DBNAME;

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
// Setup event handlers.
//
function setupHandlers(app, db) {

    const videosCollection = db.collection("videos");

    app.post("/viewed", (req, res) => { // Handle the "viewed" message via HTTP POST request.
        const videoPath = req.body?.videoPath; // Read JSON body from HTTP request.
        if (typeof videoPath !== "string") {
            res.sendStatus(400);
            return;
        }
        videosCollection.insertOne({ videoPath: videoPath }) // Record the "view" in the database.
            .then(() => {
                console.log(`Added video ${videoPath} to history.`);
                res.sendStatus(200);
            })
            .catch(err => {
                console.error(`Error adding video ${videoPath} to history.`);
                console.error(err && err.stack || err);
                res.sendStatus(500);
            });
    });

    app.get("/history", (req, res) => {
        // 指定がないときや数値でないときは、先頭から100件を返す。
        const skip = Math.max(parseInt(req.query.skip) || 0, 0);
        const limit = Math.min(Math.max(parseInt(req.query.limit) || 100, 1), 100);
        videosCollection.find()
            .skip(skip)
            .limit(limit)
            .toArray()
            .then(documents => {
                res.json({ history: documents });
            })
            .catch(err => {
                console.error(`Error retrieving history from database.`);
                console.error(err && err.stack || err);
                res.sendStatus(500);
            });
    });

}

//
// Start the HTTP server.
//
function startHttpServer(db) {
    return new Promise((resolve, reject) => { // Wrap in a promise so we can be notified when the server has started.
        const app = express();
        app.use(express.json()); // Enable JSON body for HTTP requests.
        setupHandlers(app, db);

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
    return connectDb(DBHOST)            // Connect to the database...
        .then(db => {                   // then...
            return startHttpServer(db); // start the HTTP server.
        });
}

main()
    .then(() => console.log("Microservice online."))
    .catch(err => {
        console.error("Microservice failed to start.");
        console.error(err && err.stack || err);
        process.exit(1); // 接続が残っていても終了する。
    });