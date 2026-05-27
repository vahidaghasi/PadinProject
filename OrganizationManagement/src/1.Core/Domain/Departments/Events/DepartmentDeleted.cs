using Padin.Core.Domain.Events;

namespace OrganizationManagement.Core.Domain.Departments.Events;

public sealed record DepartmentDeleted(Guid BusinessId) : IDomainEvent;