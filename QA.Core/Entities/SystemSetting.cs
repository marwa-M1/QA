namespace QA.Core.Entities;

/// <summary>
/// Stores configurable system-wide or organization-level settings (e.g., default KPI target value).
/// </summary>
public class SystemSetting
{
    public int Id { get; set; }
    public int? OrganizationId { get; set; }
    public string SettingKey { get; set; } = string.Empty;
    public string SettingValue { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Organization? Organization { get; set; }
}
