using Padin.Core.ApplicationServices.Queries;
using Padin.Core.RequestResponse.Queries;
using Padin.Utilities;
using OrganizationManagement.Core.Contracts.Departments.Queries;
using OrganizationManagement.Core.RequestResponse.Departments.Queries.GetDepartmentById;

namespace OrganizationManagement.Core.ApplicationService.Departments.Queries.GetDepartmentById;

public sealed class GetDepartmentByIdHandler : QueryHandler<GetDepartmentByIdQuery, GetDepartmentByIdQueryResult?>
{
    private readonly IDepartmentQueryRepository _departmentQueryRepository;

    public GetDepartmentByIdHandler(PadinServices padinServices, IDepartmentQueryRepository departmentQueryRepository): base(padinServices)
    {
        _departmentQueryRepository = departmentQueryRepository;
    }

    public override async Task<QueryResult<GetDepartmentByIdQueryResult?>> Handle(GetDepartmentByIdQuery getDepartmentByIdQuery)
    {
        return await ResultAsync(await _departmentQueryRepository.GetDepartmentByIdAsync<GetDepartmentByIdQueryResult>(getDepartmentByIdQuery.Id));
    }
}