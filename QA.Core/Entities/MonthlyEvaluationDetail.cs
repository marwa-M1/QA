namespace QA.Core.Entities;

/// <summary>
/// Represents a single KPI score entry inside an employee's monthly evaluation.
/// </summary>
public class MonthlyEvaluationDetail
{
    public int Id { get; set; }
    public int MonthlyEvaluationId { get; set; }
    public int KpiDefinitionId { get; set; }
    public decimal AppliedWeight { get; set; }
    public decimal AppliedTargetValue { get; set; }
    public decimal CompliancePercentage { get; set; }
    public decimal Gap { get; set; }
    public decimal Score { get; set; }
    public bool IsCompliant { get; set; }

    public MonthlyEvaluation MonthlyEvaluation { get; set; } = null!;
    public KpiDefinition KpiDefinition { get; set; } = null!;
}
