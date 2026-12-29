using GraphQL;
using GraphQLWebApplication.DbContexts;
using GraphQLWebApplication.GraphQL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection を設定してください。");
builder.Services.AddDbContext<GraphQLTestContext>(options => options.UseMySQL(connectionString));
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

builder.Services.AddGraphQL(graphql => graphql
    .AddSchema<EmployeeSchema>()
    .AddGraphTypes(typeof(EmployeeSchema).Assembly)
    .AddSystemTextJson()
    // 例外の詳細は、開発時だけ応答に含める。
    .AddErrorInfoProvider(options => options.ExposeExceptionDetails = builder.Environment.IsDevelopment()));

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // サンプル用のテーブルとデータを作る。すでにあるときは何もしない。
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<GraphQLTestContext>().Database.EnsureCreatedAsync();

    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseGraphQLGraphiQL("/ui/graphiql");
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseGraphQL("/graphql");
app.MapControllers();

app.Run();
