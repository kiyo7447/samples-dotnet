using GraphQLWebApplication.DbContexts;
using GraphQLWebApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQLWebApplication.GraphQL;

public class EmployeeRepository(GraphQLTestContext context) : IEmployeeRepository
{
    public Task<List<Employee>> GetEmployeesAsync(CancellationToken cancellationToken) =>
        context.Employees.AsNoTracking().OrderBy(e => e.Id).ToListAsync(cancellationToken);

    public Task<Employee?> GetEmployeeAsync(int id, CancellationToken cancellationToken) =>
        context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
}
