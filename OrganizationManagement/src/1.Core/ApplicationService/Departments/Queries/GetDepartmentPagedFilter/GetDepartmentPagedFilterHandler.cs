using Padin.Core.ApplicationServices.Queries;
using Padin.Core.RequestResponse.Queries;
using Padin.Utilities;
using OrganizationManagement.Core.Contracts.Departments.Queries;
using OrganizationManagement.Core.RequestResponse.Departments.Queries.GetDepartmentPagedFilter;

namespace OrganizationManagement.Core.ApplicationService.Departments.Queries.GetDepartmentPagedFilter;

public sealed class GetDepartmentPagedFilterHandler : QueryHandler<GetDepartmentPagedFilterQuery, PagedData<GetDepartmentPagedFilterQueryResult>>
{
    private readonly IDepartmentQueryRepository _departmentQueryRepository;

    public GetDepartmentPagedFilterHandler(PadinServices padinServices, IDepartmentQueryRepository departmentQueryRepository): base(padinServices)
    {
        _departmentQueryRepository = departmentQueryRepository;
    }

    public override async Task<QueryResult<PagedData<GetDepartmentPagedFilterQueryResult>>> Handle(GetDepartmentPagedFilterQuery getDepartmentPagedFilterQuery)
    {
        return await ResultAsync(await _departmentQueryRepository.GetDepartmentPagedFilterAsync(getDepartmentPagedFilterQuery));
    }
}