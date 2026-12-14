namespace QA.Core.Entities;

/// <summary>
/// Represents an organization in the KPI system.
/// </summary>
public class Organization
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Department> Departments { get; set; } = [];
    public ICollection<JobTitle> JobTitles { get; set; } = [];
    public ICollection<Employee> Employees { get; set; } = [];
    public ICollection<SystemSetting> SystemSettings { get; set; } = [];
    public ICollection<User> Users { get; set; } = [];
}
