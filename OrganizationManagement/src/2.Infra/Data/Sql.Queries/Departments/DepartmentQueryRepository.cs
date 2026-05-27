using Microsoft.EntityFrameworkCore;
using Padin.Core.RequestResponse.Queries;
using Padin.Infra.Data.Sql.Queries;
using Padin.Utilities;
using OrganizationManagement.Core.Contracts.Departments.Queries;
using OrganizationManagement.Core.RequestResponse.Departments.Queries.GetDepartmentPagedFilter;
using OrganizationManagement.Infra.Data.Sql.Queries.Common;
using OrganizationManagement.Infra.Data.Sql.Queries.Departments.Entities;

namespace OrganizationManagement.Infra.Data.Sql.Queries.Departments;

public sealed class DepartmentQueryRepository : BaseQueryRepository<OrganizationManagementQueryDbContext>, IDepartmentQueryRepository
{
    private readonly OrganizationManagementQueryDbContext _queryDbContext;
    private readonly PadinServices _padinServices;

    public DepartmentQueryRepository(OrganizationManagementQueryDbContext queryDbContext, PadinServices padinServices)
        : base(queryDbContext)
    {
        _queryDbContext = queryDbContext;
        _padinServices = padinServices;
    }

    public async Task<T?> GetDepartmentByIdAsync<T>(int departmentId)
    {
        var rawQuery = _queryDbContext.Set<Department>()
            .Where(department => department.Id == departmentId);

        var projected = _padinServices.MapperFacade.ProjectTo<Department, T>(rawQuery);
        return await projected.FirstOrDefaultAsync();
    }

    public async Task<List<T>> GetDepartmentSelectListAsync<T>()
    {
        var rawQuery = _queryDbContext.Set<Department>();

        var projected = _padinServices.MapperFacade.ProjectTo<Department, T>(rawQuery);
        return await projected.ToListAsync();
    }

    public async Task<PagedData<GetDepartmentPagedFilterQueryResult>> GetDepartmentPagedFilterAsync(GetDepartmentPagedFilterQuery query)
    {
        var filter = _queryDbContext.Set<Department>();

        return await filter.ToPagedData<Department, GetDepartmentPagedFilterQuery, GetDepartmentPagedFilterQueryResult>(query, _padinServices.MapperFacade);
    }
}
