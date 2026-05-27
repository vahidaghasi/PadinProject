using Padin.Core.Domain.Toolkits.ValueObjects;

namespace OrganizationManagement.Core.Domain.Departments.Parameters;

public sealed record class CreateDepartmentParameter(
    Guid BusinessId
    ,Title Title);