using Microsoft.EntityFrameworkCore;
using QA.Core.Entities;

namespace QA.EF.Data;

/// <summary>
/// Entity Framework Core database context for the KPI performance evaluation system.
/// </summary>
public class KpiDbContext : DbContext
{
    public KpiDbContext(DbContextOptions<KpiDbContext> options) : base(options)
    {
    }

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<JobTitle> JobTitles => Set<JobTitle>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<KpiDefinition> KpiDefinitions => Set<KpiDefinition>();
    public DbSet<MonthlyEvaluation> MonthlyEvaluations => Set<MonthlyEvaluation>();
    public DbSet<MonthlyEvaluationDetail> MonthlyEvaluationDetails => Set<MonthlyEvaluationDetail>();
    public DbSet<EvaluationAuditLog> EvaluationAuditLogs => Set<EvaluationAuditLog>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.Property(e => e.SettingKey).HasMaxLength(100).IsRequired();
            entity.Property(e => e.SettingValue).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);

            entity.HasIndex(e => new { e.OrganizationId, e.SettingKey }).IsUnique();

            entity.HasOne(e => e.Organization)
                .WithMany(o => o.SystemSettings)
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasData(new SystemSetting
            {
                Id = 1,
                OrganizationId = null,
                SettingKey = "DefaultKpiTargetValue",
                SettingValue = "95",
                Description = "القيمة الافتراضية للمستهدف عند إنشاء مؤشر أداء جديد",
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();

            entity.HasOne(e => e.Organization)
                .WithMany(o => o.Departments)
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Supervisor)
                .WithMany(emp => emp.SupervisedDepartments)
                .HasForeignKey(e => e.SupervisorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<JobTitle>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();

            entity.HasOne(e => e.Organization)
                .WithMany(o => o.JobTitles)
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
            entity.Property(e => e.FullName).HasMaxLength(250).IsRequired();

            entity.HasIndex(e => e.EmployeeNumber).IsUnique();

            entity.HasOne(e => e.Organization)
                .WithMany(o => o.Employees)
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.JobTitle)
                .WithMany(j => j.Employees)
                .HasForeignKey(e => e.JobTitleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.DirectManager)
                .WithMany(m => m.Subordinates)
                .HasForeignKey(e => e.DirectManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<KpiDefinition>(entity =>
        {
            entity.Property(e => e.AxisName).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(300).IsRequired();
            entity.Property(e => e.Weight).HasPrecision(6, 4).IsRequired();
            entity.Property(e => e.TargetValue).HasPrecision(5, 2).IsRequired();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_KpiDefinitions_Weight", "[Weight] > 0 AND [Weight] <= 1");
                t.HasCheckConstraint("CK_KpiDefinitions_TargetValue", "[TargetValue] >= 0 AND [TargetValue] <= 100");
            });

            entity.HasOne(e => e.JobTitle)
                .WithMany(j => j.KpiDefinitions)
                .HasForeignKey(e => e.JobTitleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MonthlyEvaluation>(entity =>
        {
            entity.Property(e => e.FinalScore).HasPrecision(7, 4).IsRequired();

            entity.HasIndex(e => new { e.EmployeeId, e.Year, e.Month }).IsUnique();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_MonthlyEvaluations_Month", "[Month] >= 1 AND [Month] <= 12");
            });

            entity.HasOne(e => e.Employee)
                .WithMany(emp => emp.MonthlyEvaluations)
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.EvaluatedByUser)
                .WithMany(u => u.ConductedEvaluations)
                .HasForeignKey(e => e.EvaluatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MonthlyEvaluationDetail>(entity =>
        {
            entity.Property(e => e.AppliedWeight).HasPrecision(6, 4).IsRequired();
            entity.Property(e => e.AppliedTargetValue).HasPrecision(5, 2).IsRequired();
            entity.Property(e => e.CompliancePercentage).HasPrecision(5, 2).IsRequired();
            entity.Property(e => e.Gap).HasPrecision(5, 2).IsRequired();
            entity.Property(e => e.Score).HasPrecision(7, 4).IsRequired();

            entity.HasIndex(e => new { e.MonthlyEvaluationId, e.KpiDefinitionId }).IsUnique();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_MonthlyEvaluationDetails_Compliance", "[CompliancePercentage] >= 0 AND [CompliancePercentage] <= 100");
            });

            entity.HasOne(e => e.MonthlyEvaluation)
                .WithMany(m => m.Details)
                .HasForeignKey(e => e.MonthlyEvaluationId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.KpiDefinition)
                .WithMany(k => k.EvaluationDetails)
                .HasForeignKey(e => e.KpiDefinitionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EvaluationAuditLog>(entity =>
        {
            entity.Property(e => e.Action).HasMaxLength(50).IsRequired();
            entity.Property(e => e.OldCompliancePercentage).HasPrecision(5, 2);
            entity.Property(e => e.NewCompliancePercentage).HasPrecision(5, 2);
            entity.Property(e => e.OldFinalScore).HasPrecision(7, 4);
            entity.Property(e => e.NewFinalScore).HasPrecision(7, 4);
            entity.Property(e => e.Notes).HasMaxLength(500);

            entity.HasOne(e => e.MonthlyEvaluation)
                .WithMany(m => m.AuditLogs)
                .HasForeignKey(e => e.MonthlyEvaluationId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.KpiDefinition)
                .WithMany(k => k.AuditLogs)
                .HasForeignKey(e => e.KpiDefinitionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ChangedByUser)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(e => e.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(e => e.Role).HasMaxLength(50).IsRequired();

            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.EmployeeId).IsUnique().HasFilter("[EmployeeId] IS NOT NULL");

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Users_Role", "[Role] IN ('Admin', 'Supervisor')");
            });

            entity.HasOne(e => e.Organization)
                .WithMany(o => o.Users)
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Employee)
                .WithOne(emp => emp.UserAccount)
                .HasForeignKey<User>(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
