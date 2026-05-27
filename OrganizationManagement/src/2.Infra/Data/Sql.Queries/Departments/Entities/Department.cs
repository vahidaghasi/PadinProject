namespace OrganizationManagement.Infra.Data.Sql.Queries.Departments.Entities;

public sealed class Department
{
    public int Id { get; set; }
    public Guid BusinessId { get; set; }
    public bool Deleted { get; set; }
}
