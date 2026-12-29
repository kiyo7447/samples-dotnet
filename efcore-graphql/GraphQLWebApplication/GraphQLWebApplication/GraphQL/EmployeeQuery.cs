using GraphQL;
using GraphQL.Types;

namespace GraphQLWebApplication.GraphQL;

/// <summary>
/// employeesとemployeeを1つのクエリに書くと、2つの取得が同時に動く。
/// DbContextを共有しないように、リポジトリーが取得のたびに作る。
/// </summary>
public class EmployeeQuery : ObjectGraphType
{
    public EmployeeQuery()
    {
        Field<ListGraphType<EmployeeType>>("employees")
            .ResolveAsync(async context =>
                await GetRepository(context).GetEmployeesAsync(context.CancellationToken));

        Field<EmployeeType>("employee")
            .Argument<NonNullGraphType<IntGraphType>>("id")
            .ResolveAsync(async context =>
                await GetRepository(context).GetEmployeeAsync(context.GetArgument<int>("id"), context.CancellationToken));
    }

    private static IEmployeeRepository GetRepository(IResolveFieldContext context) =>
        context.RequestServices!.GetRequiredService<IEmployeeRepository>();
}
