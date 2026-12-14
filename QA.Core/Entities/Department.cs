namespace QA.Core.Entities;

/// <summary>
/// Represents a department within an organization and its assigned supervisor.
/// </summary>
public class Department
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? SupervisorId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Organization Organization { get; set; } = null!;
    public Employee? Supervisor { get; set; }
    public ICollection<Employee> Employees { get; set; } = [];
}
