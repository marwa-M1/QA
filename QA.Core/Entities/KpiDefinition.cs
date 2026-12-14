namespace QA.Core.Entities;

/// <summary>
/// Represents a KPI definition for a job title, including its weight and mandatory target value.
/// </summary>
public class KpiDefinition
{
    public int Id { get; set; }
    public int JobTitleId { get; set; }
    public string AxisName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public decimal TargetValue { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public JobTitle JobTitle { get; set; } = null!;
    public ICollection<MonthlyEvaluationDetail> EvaluationDetails { get; set; } = [];
    public ICollection<EvaluationAuditLog> AuditLogs { get; set; } = [];
}
