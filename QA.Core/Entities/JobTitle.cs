namespace QA.Core.Entities;

/// <summary>
/// Represents a job title/role within an organization to which KPIs are attached.
/// </summary>
public class JobTitle
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Organization Organization { get; set; } = null!;
    public ICollection<Employee> Employees { get; set; } = [];
    public ICollection<KpiDefinition> KpiDefinitions { get; set; } = [];
}
