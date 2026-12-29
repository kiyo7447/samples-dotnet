using GraphQLWebApplication.DbContexts;
using GraphQLWebApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQLWebApplication.GraphQL;

public class EmployeeRepository(IDbContextFactory<GraphQLTestContext> factory) : IEmployeeRepository
{
    public async Task<List<Employee>> GetEmployeesAsync(CancellationToken cancellationToken)
    {
        await using var context = await factory.CreateDbContextAsync(cancellationToken);
        return await context.Employees.AsNoTracking().OrderBy(e => e.Id).ToListAsync(cancellationToken);
    }

    public async Task<Employee?> GetEmployeeAsync(int id, CancellationToken cancellationToken)
    {
        await using var context = await factory.CreateDbContextAsync(cancellationToken);
        return await context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }
}
