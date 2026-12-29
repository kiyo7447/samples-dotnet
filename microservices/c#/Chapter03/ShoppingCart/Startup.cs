namespace ShoppingCart
{
  using System;
  using System.Linq;
  using Microsoft.AspNetCore.Builder;
  using Microsoft.Extensions.DependencyInjection;

  public class Startup
  {
    public void ConfigureServices(IServiceCollection services)
    {
      services.Scan(selector => selector
        .FromAssemblyOf<Startup>()
        .AddClasses(c => c.Where(t => t != typeof(ProductCatalogClient) && t.GetMethods().All(m => m.Name != "<Clone>$")))
        .AsImplementedInterfaces());
      services.AddHttpClient<IProductCatalogClient, ProductCatalogClient>()
        // 一時的なエラーのときに、待ち時間を延ばしながら再試行する。タイムアウトとサーキットブレーカーも含む。
        .AddStandardResilienceHandler();
      services.AddControllers();
    }

    public void Configure(IApplicationBuilder app)
    {
      app.UseHttpsRedirection();
      app.UseRouting();
      app.UseEndpoints(endpoints => endpoints.MapControllers());
    }
  }
}