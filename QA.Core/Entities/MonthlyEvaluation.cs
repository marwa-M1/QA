namespace QA.Core.Entities;

/// <summary>
/// Represents an employee's monthly KPI evaluation header and final score.
/// </summary>
public class MonthlyEvaluation
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal FinalScore { get; set; }
    public int? EvaluatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Employee Employee { get; set; } = null!;
    public User? EvaluatedByUser { get; set; }
    public ICollection<MonthlyEvaluationDetail> Details { get; set; } = [];
    public ICollection<EvaluationAuditLog> AuditLogs { get; set; } = [];
}
