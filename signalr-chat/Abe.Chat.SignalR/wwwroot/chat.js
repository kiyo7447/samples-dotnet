// ハブに接続し、入力欄と一覧をつなぐ。
async function setup(url, formId, inputId, listId, extraArgs, format) {
    const form = document.getElementById(formId);
    const input = document.getElementById(inputId);
    const button = form.querySelector('button');
    const status = form.querySelector('.status');
    let sending = false;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl(url)
        .withAutomaticReconnect()
        .build();

    connection.on('Receive', (...values) => {
        const item = document.createElement('li');
        // innerHTMLを使うと、受け取ったメッセージに含まれるタグが実行されてしまう。
        item.textContent = format(...values);
        document.getElementById(listId).append(item);
    });

    const update = () => {
        const connected = connection.state === signalR.HubConnectionState.Connected;
        // 送信が終わるまでボタンを無効にして、同じメッセージを続けて送らないようにする。
        button.disabled = !connected || sending;
        status.textContent = connected ? '接続済み' : '未接続';
    };
    connection.onreconnecting(update);
    connection.onreconnected(update);
    // 最初の接続に失敗したときと、自動の再接続をあきらめたときは、5秒後に接続し直す。
    // withAutomaticReconnectは、一度つながった後の切断だけを扱う。
    const start = async () => {
        try {
            await connection.start();
        } catch (error) {
            console.error(error);
            setTimeout(start, 5000);
        }
        update();
    };
    connection.onclose(() => {
        update();
        setTimeout(start, 5000);
    });

    form.addEventListener('submit', async event => {
        event.preventDefault();
        if (button.disabled) {
            return;
        }
        const text = input.value;
        let failed = false;
        sending = true;
        update();
        try {
            await connection.invoke('SendAll', text, ...extraArgs);
            // 送信を待つ間に入力した内容は消さない。
            if (input.value === text) {
                input.value = '';
            }
        } catch (error) {
            console.error(error);
            failed = true;
        }
        sending = false;
        update();
        if (failed) {
            status.textContent = '送信に失敗しました';
        }
    });

    await start();
}

setup('/system/chat', 'form1', 'message', 'list', [], text => text);
setup('/system/chat2', 'form2', 'message2', 'list2', [4936], (text, text2) => `${text}:${text2}`);
