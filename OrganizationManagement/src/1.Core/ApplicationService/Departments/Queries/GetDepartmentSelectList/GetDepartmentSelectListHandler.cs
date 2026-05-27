using Padin.Core.ApplicationServices.Queries;
using Padin.Core.RequestResponse.Queries;
using Padin.Utilities;
using OrganizationManagement.Core.Contracts.Departments.Queries;
using OrganizationManagement.Core.RequestResponse.Departments.Queries.GetDepartmentSelectList;

namespace OrganizationManagement.Core.ApplicationService.Departments.Queries.GetDepartmentSelectList;

public sealed class GetDepartmentSelectListHandler : QueryHandler<GetDepartmentSelectListQuery, List<GetDepartmentSelectListQueryResult>>
{
    private readonly IDepartmentQueryRepository _departmentQueryRepository;

    public GetDepartmentSelectListHandler(PadinServices padinServices, IDepartmentQueryRepository departmentQueryRepository): base(padinServices)
    {
        _departmentQueryRepository = departmentQueryRepository;
    }

    public override async Task<QueryResult<List<GetDepartmentSelectListQueryResult>>> Handle(GetDepartmentSelectListQuery getDepartmentSelectListQuery)
    {
        return await ResultAsync(await _departmentQueryRepository.GetDepartmentSelectListAsync<GetDepartmentSelectListQueryResult>());
    }
}