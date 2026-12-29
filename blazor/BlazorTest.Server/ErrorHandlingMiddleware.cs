namespace BlazorTest.Server
{
	/// <summary>処理されなかった例外をログに記録し、JSONで500を返す。</summary>
	public class ErrorHandlingMiddleware(
		RequestDelegate next,
		ILogger<ErrorHandlingMiddleware> logger,
		IHostEnvironment environment)
	{
		public async Task Invoke(HttpContext context)
		{
			try
			{
				await next(context);
			}
			catch (Exception ex) when (!context.Response.HasStarted)
			{
				logger.LogError(ex, "処理中に例外が発生しました。Path={Path}", context.Request.Path);
				context.Response.StatusCode = StatusCodes.Status500InternalServerError;
				// 例外の内容は、開発時だけ返す。
				await context.Response.WriteAsJsonAsync(new
				{
					error = environment.IsDevelopment() ? ex.Message : "サーバーでエラーが発生しました。"
				});
			}
		}
	}
}
