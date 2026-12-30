namespace ShoppingCart
{
  using System;
  using System.Linq;
  using EventFeed;
  using KurrentDB.Client;
  using Microsoft.AspNetCore.Builder;
  using Microsoft.Extensions.Configuration;
  using Microsoft.Extensions.DependencyInjection;

  public class Startup
  {
    private readonly IConfiguration configuration;

    public Startup(IConfiguration configuration) => this.configuration = configuration;

    public void ConfigureServices(IServiceCollection services)
    {
      services
        .Scan(selector => selector.FromAssemblyOf<Startup>()
          .AddClasses(c =>
            c.Where(t =>
              t != typeof(ProductCatalogClient)
              && t != typeof(KurrentDbEventPublisher)
              && !typeof(IEventStore).IsAssignableFrom(t)
              && t.GetMethods().All(m => m.Name != "<Clone>$")))
          .AsImplementedInterfaces());
      if (this.configuration["EventStore"] == "KurrentDB")
      {
        // クライアントは接続を使い回すため、シングルトンで登録する。
        services.AddSingleton(new KurrentDBClient(KurrentDBClientSettings.Create(
          this.configuration.GetConnectionString("KurrentDB") ?? "kurrentdb://localhost:2113?tls=false")));
        services.AddSingleton<IEventStore, EsEventStore>();
        services.AddHostedService<KurrentDbEventPublisher>();
      }
      else
        services.AddTransient<IEventStore, SqlEventStore>();
      services.AddHttpClient<IProductCatalogClient, ProductCatalogClient>()
        // 一時的なエラーのときに、待ち時間を延ばしながら再試行する。タイムアウトとサーキットブレーカーも含む。
        .AddStandardResilienceHandler();
      services.AddControllers();
    }

    public void Configure(IApplicationBuilder app)
    {
      app.UseRouting();
      app.UseEndpoints(endpoints => endpoints.MapControllers());
    }
  }
}