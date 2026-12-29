using GraphQL;
using GraphQL.Types;

namespace GraphQLWebApplication.GraphQL;

/// <summary>
/// スキーマはシングルトンだが、DbContextはリクエストごとに作る必要がある。
/// そのため、リポジトリーはコンストラクターではなく、リゾルバーの中でRequestServicesから取得する。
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
