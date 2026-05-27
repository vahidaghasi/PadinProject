using Microsoft.AspNetCore.Mvc;
using Padin.Core.RequestResponse.Queries;
using Padin.EndPoints.Web.Controllers;
using Padin.Extensions.Authorization.Abstractions.Attributes;
using OrganizationManagement.Core.RequestResponse.Departments.Commands.CreateDepartment;
using OrganizationManagement.Core.RequestResponse.Departments.Commands.DeleteDepartment;
using OrganizationManagement.Core.RequestResponse.Departments.Commands.UpdateDepartment;
using OrganizationManagement.Core.RequestResponse.Departments.Queries.GetDepartmentById;
using OrganizationManagement.Core.RequestResponse.Departments.Queries.GetDepartmentPagedFilter;
using OrganizationManagement.Core.RequestResponse.Departments.Queries.GetDepartmentSelectList;

namespace OrganizationManagement.Endpoints.API.Departments;

[PadinPermissionResource("department", Title = "Department", Description = "Manage Department")]
[Route("api/[controller]")]
public sealed class DepartmentController : BaseController
{
    #region Commands
    [PadinPermissionAction("create-department", Title = "Create Department", Description = "Create Department")]
    [HttpPost("CreateDepartment")]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentCommand createDepartmentCommand)
        => await Create<CreateDepartmentCommand, int>(createDepartmentCommand);

    [PadinPermissionAction("update-department", Title = "Update Department", Description = "Update Department")]
    [HttpPut("UpdateDepartment")]
    public async Task<IActionResult> UpdateDepartment([FromBody] UpdateDepartmentCommand updateDepartmentCommand)
        => await Edit(updateDepartmentCommand);

    [PadinPermissionAction("delete-department", Title = "Delete Department", Description = "Delete Department")]
    [HttpDelete("DeleteDepartment")]
    public async Task<IActionResult> DeleteDepartment([FromBody] DeleteDepartmentCommand deleteDepartmentCommand)
        => await Delete(deleteDepartmentCommand);
    #endregion

    #region Queries
    [PadinPermissionAction("get-department-by-id", Title = "Get Department by id", Description = "Get Department by id")]
    [HttpGet("GetDepartmentById")]
    public async Task<IActionResult> GetDepartmentById([FromQuery] GetDepartmentByIdQuery getDepartmentByIdQuery)
        => await Query<GetDepartmentByIdQuery, GetDepartmentByIdQueryResult?>(getDepartmentByIdQuery);

    [PadinPermissionAction("get-department-select-list", Title = "Get Department select list", Description = "Get Department select list")]
    [HttpGet("GetDepartmentSelectList")]
    public async Task<IActionResult> GetDepartmentSelectList([FromQuery] GetDepartmentSelectListQuery getDepartmentSelectListQuery)
        => await Query<GetDepartmentSelectListQuery, List<GetDepartmentSelectListQueryResult>>(getDepartmentSelectListQuery);

    [PadinPermissionAction("get-department-paged-filter", Title = "Get Department paged filter", Description = "Get Department paged filter")]
    [HttpGet("GetDepartmentPagedFilter")]
    public async Task<IActionResult> GetDepartmentPagedFilter([FromQuery] GetDepartmentPagedFilterQuery getDepartmentPagedFilterQuery)
        => await Query<GetDepartmentPagedFilterQuery, PagedData<GetDepartmentPagedFilterQueryResult>>(getDepartmentPagedFilterQuery);
    #endregion
}
