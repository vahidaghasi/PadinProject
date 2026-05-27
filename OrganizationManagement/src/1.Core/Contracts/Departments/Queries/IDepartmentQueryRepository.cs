using Padin.Core.RequestResponse.Queries;
using OrganizationManagement.Core.RequestResponse.Departments.Queries.GetDepartmentPagedFilter;

namespace OrganizationManagement.Core.Contracts.Departments.Queries;

public interface IDepartmentQueryRepository
{
    Task<T?> GetDepartmentByIdAsync<T>(int departmentId);

    Task<List<T>> GetDepartmentSelectListAsync<T>();

    Task<PagedData<GetDepartmentPagedFilterQueryResult>> GetDepartmentPagedFilterAsync(GetDepartmentPagedFilterQuery getDepartmentPagedFilterQuery);
}