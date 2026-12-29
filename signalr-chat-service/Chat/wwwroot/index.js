"use strict";
function element(selector) {
    const found = document.querySelector(selector);
    if (!found) {
        throw new Error(`要素が見つかりません: ${selector}`);
    }
    return found;
}
/** ハブに接続し、入力欄と一覧をつなぐ。 */
async function setup(options) {
    const form = element(options.form);
    const input = element(`${options.form} input`);
    const button = element(`${options.form} button`);
    const list = element(`${options.form} ul`);
    const status = element(`${options.form} .status`);
    let sending = false;
    const connection = new signalR.HubConnectionBuilder()
        .withUrl(options.url)
        .withAutomaticReconnect()
        .build();
    connection.on("Receive", (...values) => {
        const item = document.createElement("li");
        // innerHTMLを使うと、受け取ったメッセージに含まれるタグが実行されてしまう。
        item.textContent = options.format(...values);
        list.append(item);
    });
    const update = () => {
        const connected = connection.state === signalR.HubConnectionState.Connected;
        // 送信が終わるまでボタンを無効にして、同じメッセージを続けて送らないようにする。
        button.disabled = !connected || sending;
        status.textContent = connected ? "接続済み" : "未接続";
    };
    connection.onreconnecting(update);
    connection.onreconnected(update);
    // 最初の接続に失敗したときと、自動の再接続をあきらめたときは、5秒後に接続し直す。
    // withAutomaticReconnectは、一度つながった後の切断だけを扱う。
    const start = async () => {
        try {
            await connection.start();
        }
        catch (error) {
            console.error(error);
            setTimeout(start, 5000);
        }
        update();
    };
    connection.onclose(() => {
        update();
        setTimeout(start, 5000);
    });
    form.addEventListener("submit", async (event) => {
        event.preventDefault();
        if (button.disabled) {
            return;
        }
        const text = input.value;
        let failed = false;
        sending = true;
        update();
        try {
            await connection.invoke("SendAll", text, ...options.extraArgs);
            // 送信を待つ間に入力した内容は消さない。
            if (input.value === text) {
                input.value = "";
            }
        }
        catch (error) {
            console.error(error);
            failed = true;
        }
        sending = false;
        update();
        if (failed) {
            status.textContent = "送信に失敗しました";
        }
    });
    await start();
}
void setup({ url: "/system/chat", form: "#form1", extraArgs: [], format: text => text });
void setup({ url: "/system/chat2", form: "#form2", extraArgs: [4936], format: (text, text2) => `${text}:${text2}` });
