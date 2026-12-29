using GraphQL.Types;
using GraphQLWebApplication.Models;

namespace GraphQLWebApplication.GraphQL;

public class EmployeeType : ObjectGraphType<Employee>
{
    public EmployeeType()
    {
        Name = "Employee";
        Field(a => a.Id);
        // データベースでNULLになる列は、nullableにする。
        Field(a => a.Name, nullable: true);
        Field(a => a.Email, nullable: true);
        Field(a => a.Mobile, nullable: true);
        Field(a => a.Company, nullable: true);
        Field(a => a.Address, nullable: true);
        Field(a => a.ShortDescription, nullable: true);
        Field(a => a.LongDescription, nullable: true);
    }
}
