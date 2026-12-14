namespace QA.Core.Entities;

/// <summary>
/// Represents an application user account for role-based access (Admin or Supervisor).
/// </summary>
public class User
{
    public int Id { get; set; }
    public int? OrganizationId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Supervisor";
    public int? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Organization? Organization { get; set; }
    public Employee? Employee { get; set; }
    public ICollection<MonthlyEvaluation> ConductedEvaluations { get; set; } = [];
    public ICollection<EvaluationAuditLog> AuditLogs { get; set; } = [];
}
