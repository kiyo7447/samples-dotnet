// ExampleJsInterop.csから、必要になったときに読み込まれるモジュール

export function showPrompt(message) {
    return prompt(message, 'Type anything here');
}

export function showConfirm(message) {
    return confirm(message);
}

export function focusById(id) {
    const element = document.getElementById(id);
    if (element) {
        focusAndSelect(element);
    }
}

export function focusAndSelect(element) {
    element.focus();
    element.select?.();
}

// ユーザーの現在の位置情報を取得する。
export function getCurrentPosition() {
    return new Promise((resolve, reject) => {
        if (!navigator.geolocation) {
            reject(new Error('Geolocation APIが使用できません。'));
            return;
        }
        navigator.geolocation.getCurrentPosition(
            ({ coords }) => resolve({
                latitude: coords.latitude,
                longitude: coords.longitude,
                accuracy: coords.accuracy,
                altitude: coords.altitude,
            }),
            error => {
                const messages = {
                    1: '位置情報の利用が許可されていません',
                    2: 'デバイスの位置が判定できません',
                    3: 'タイムアウトしました',
                };
                reject(new Error(messages[error.code] ?? error.message));
            },
            { timeout: 10000 });
    });
}
