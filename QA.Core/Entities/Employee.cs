namespace QA.Core.Entities;

/// <summary>
/// Represents an employee with their unique employee number, department, job title, and direct manager.
/// </summary>
public class Employee
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public int JobTitleId { get; set; }
    public int? DirectManagerId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Organization Organization { get; set; } = null!;
    public Department Department { get; set; } = null!;
    public JobTitle JobTitle { get; set; } = null!;
    public Employee? DirectManager { get; set; }
    public ICollection<Employee> Subordinates { get; set; } = [];
    public ICollection<Department> SupervisedDepartments { get; set; } = [];
    public ICollection<MonthlyEvaluation> MonthlyEvaluations { get; set; } = [];
    public User? UserAccount { get; set; }
}
