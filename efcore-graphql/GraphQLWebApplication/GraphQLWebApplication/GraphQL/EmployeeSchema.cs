using GraphQL.Types;

namespace GraphQLWebApplication.GraphQL;

public class EmployeeSchema : Schema
{
    public EmployeeSchema(IServiceProvider provider) : base(provider)
    {
        Query = provider.GetRequiredService<EmployeeQuery>();
    }
}
