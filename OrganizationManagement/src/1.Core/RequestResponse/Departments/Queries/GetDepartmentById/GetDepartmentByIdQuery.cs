using Padin.Core.RequestResponse.Queries;

namespace OrganizationManagement.Core.RequestResponse.Departments.Queries.GetDepartmentById;

public sealed class GetDepartmentByIdQuery : IQuery<GetDepartmentByIdQueryResult?>
{
    public int Id { get; set; }
}