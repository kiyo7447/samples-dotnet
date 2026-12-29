// ハブに接続し、入力欄と一覧をつなぐ。
async function setup(url, formId, inputId, listId, extraArgs, format) {
    const form = document.getElementById(formId);
    const input = document.getElementById(inputId);
    const button = form.querySelector('button');
    const status = document.getElementById('status');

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
        button.disabled = !connected;
        status.textContent = connected ? '接続済み' : '未接続';
    };
    connection.onreconnecting(update);
    connection.onreconnected(update);
    connection.onclose(update);

    form.addEventListener('submit', async event => {
        event.preventDefault();
        try {
            await connection.invoke('SendAll', input.value, ...extraArgs);
            input.value = '';
        } catch (error) {
            console.error(error);
            status.textContent = '送信に失敗しました';
        }
    });

    try {
        await connection.start();
    } catch (error) {
        console.error(error);
    }
    update();
}

setup('/system/chat', 'form1', 'message', 'list', [], text => text);
setup('/system/chat2', 'form2', 'message2', 'list2', [4936], (text, text2) => `${text}:${text2}`);
