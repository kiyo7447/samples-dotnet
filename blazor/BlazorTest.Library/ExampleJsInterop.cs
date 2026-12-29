using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BlazorTest.Library
{
    /// <summary>
    /// JavaScriptの関数を呼び出す。Program.csで登録し、@injectで受け取って使う。
    /// </summary>
    public class ExampleJsInterop(IJSRuntime js) : IAsyncDisposable
    {
        private readonly Lazy<Task<IJSObjectReference>> module = new(() =>
            js.InvokeAsync<IJSObjectReference>("import", "./_content/BlazorTest.Library/exampleJsInterop.js").AsTask());

        /// <summary>入力欄のあるダイアログを出す。キャンセルするとnullを返す。</summary>
        public async Task<string> Prompt(string message) =>
            await (await module.Value).InvokeAsync<string>("showPrompt", message);

        public async Task<bool> Confirm(string message) =>
            await (await module.Value).InvokeAsync<bool>("showConfirm", message);

        public async Task SetFocus(string id) =>
            await (await module.Value).InvokeVoidAsync("focusById", id);

        /// <summary>フォーカスを移し、入力済みの文字を選択する。</summary>
        public async Task SetFocus(ElementReference element) =>
            await (await module.Value).InvokeVoidAsync("focusAndSelect", element);

        public async Task<GeoPosition> GetCurrentPosition() =>
            await (await module.Value).InvokeAsync<GeoPosition>("getCurrentPosition");

        public async ValueTask DisposeAsync()
        {
            if (module.IsValueCreated)
            {
                await (await module.Value).DisposeAsync();
            }
        }
    }

    public record GeoPosition(double Latitude, double Longitude, double Accuracy, double? Altitude);
}
