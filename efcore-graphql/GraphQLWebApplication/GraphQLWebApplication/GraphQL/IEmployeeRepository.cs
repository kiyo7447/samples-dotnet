using GraphQLWebApplication.Models;

namespace GraphQLWebApplication.GraphQL;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetEmployeesAsync(CancellationToken cancellationToken);

    Task<Employee?> GetEmployeeAsync(int id, CancellationToken cancellationToken);
}
