using GraphQL;
using GraphQLWebApplication.DbContexts;
using GraphQLWebApplication.GraphQL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection を設定してください。");
// GraphQLは、1つのクエリの中の項目を同時に取得する。DbContextは同時に使えないため、取得のたびに作る。
builder.Services.AddDbContextFactory<GraphQLTestContext>(options => options.UseMySQL(connectionString));
builder.Services.AddSingleton<IEmployeeRepository, EmployeeRepository>();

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
    await DatabaseInitializer.InitializeAsync(scope.ServiceProvider.GetRequiredService<GraphQLTestContext>());

    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseGraphQLGraphiQL("/ui/graphiql");
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseGraphQL("/graphql");
app.MapControllers();

app.Run();
