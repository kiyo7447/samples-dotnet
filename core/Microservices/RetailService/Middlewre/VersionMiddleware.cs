using Microsoft.AspNetCore.Http;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;

namespace RetailService
{
    public class VersionMiddleware
    {
        private readonly RequestDelegate _next;
        static readonly string _version = 
            System.Reflection.Assembly.GetEntryAssembly()?.GetName().Version?.ToString();


        public VersionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            var version = new { Version = _version };
            var content = JsonSerializer.Serialize(version);
            await context.Response.WriteAsync(content);
        }
    }
}
