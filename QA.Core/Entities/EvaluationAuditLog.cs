namespace QA.Core.Entities;

/// <summary>
/// Records a simple audit trail when monthly evaluations are created or modified.
/// </summary>
public class EvaluationAuditLog
{
    public int Id { get; set; }
    public int MonthlyEvaluationId { get; set; }
    public int? KpiDefinitionId { get; set; }
    public string Action { get; set; } = string.Empty;
    public decimal? OldCompliancePercentage { get; set; }
    public decimal? NewCompliancePercentage { get; set; }
    public decimal? OldFinalScore { get; set; }
    public decimal? NewFinalScore { get; set; }
    public int? ChangedByUserId { get; set; }
    public string? Notes { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    public MonthlyEvaluation MonthlyEvaluation { get; set; } = null!;
    public KpiDefinition? KpiDefinition { get; set; }
    public User? ChangedByUser { get; set; }
}
