using AutoMapper;
using OrganizationManagement.Core.RequestResponse.Departments.Queries.GetDepartmentById;
using OrganizationManagement.Core.RequestResponse.Departments.Queries.GetDepartmentPagedFilter;
using OrganizationManagement.Core.RequestResponse.Departments.Queries.GetDepartmentSelectList;
using OrganizationManagement.Infra.Data.Sql.Queries.Departments.Entities;

namespace OrganizationManagement.Infra.Data.Sql.Queries.MapperProfile
{
    public class MapperProfiles: Profile
    {
        public MapperProfiles() 
        {


            #region Department
            CreateMap<Department, GetDepartmentByIdQueryResult>();
            CreateMap<Department, GetDepartmentSelectListQueryResult>();
            CreateMap<Department, GetDepartmentPagedFilterQueryResult>();
            #endregion
        }
    }
}
