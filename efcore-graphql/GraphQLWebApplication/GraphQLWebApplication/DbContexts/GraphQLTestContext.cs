using GraphQLWebApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQLWebApplication.DbContexts;

public class GraphQLTestContext(DbContextOptions<GraphQLTestContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("employee");
            entity.Property(e => e.Name).HasMaxLength(120);
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.Mobile).HasMaxLength(50);
            entity.Property(e => e.Company).HasMaxLength(100);
            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.ShortDescription).HasMaxLength(1000);
            entity.Property(e => e.LongDescription).HasColumnType("longtext");

            // 動作確認用のデータ
            entity.HasData(
                new Employee { Id = 1, Name = "山田 太郎", Email = "taro@example.com", Company = "サンプル商事" },
                new Employee { Id = 2, Name = "佐藤 花子", Email = "hanako@example.com", Company = "サンプル工業" });
        });
    }
}
