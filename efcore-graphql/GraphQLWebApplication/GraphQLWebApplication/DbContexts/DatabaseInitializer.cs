using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace GraphQLWebApplication.DbContexts;

public static class DatabaseInitializer
{
    /// <summary>employeeテーブルがなければ、データと一緒に作る。</summary>
    public static async Task InitializeAsync(GraphQLTestContext context)
    {
        // EnsureCreatedAsyncは、データベースにほかのテーブルが1つでもあると何も作らない。
        // 同じデータベースをほかのサンプルでも使うため、テーブルの有無を確かめて、なければ作る。
        if (await context.Database.EnsureCreatedAsync())
        {
            return;
        }

        var count = await context.Database.SqlQuery<long>(
            $"SELECT COUNT(*) AS Value FROM information_schema.tables WHERE table_schema = DATABASE() AND table_name = 'employee'").SingleAsync();
        if (count == 0)
        {
            await context.GetService<IRelationalDatabaseCreator>().CreateTablesAsync();
        }
    }
}
