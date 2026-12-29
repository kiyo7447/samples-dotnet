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
    const status = element("#status");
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
        button.disabled = !connected;
        status.textContent = connected ? "接続済み" : "未接続";
    };
    connection.onreconnecting(update);
    connection.onreconnected(update);
    connection.onclose(update);
    form.addEventListener("submit", async (event) => {
        event.preventDefault();
        try {
            await connection.invoke("SendAll", input.value, ...options.extraArgs);
            input.value = "";
        }
        catch (error) {
            console.error(error);
            status.textContent = "送信に失敗しました";
        }
    });
    try {
        await connection.start();
    }
    catch (error) {
        console.error(error);
    }
    update();
}
void setup({ url: "/system/chat", form: "#form1", extraArgs: [], format: text => text });
void setup({ url: "/system/chat2", form: "#form2", extraArgs: [4936], format: (text, text2) => `${text}:${text2}` });
