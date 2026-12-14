using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QA.EF.Data;

namespace QA.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly KpiDbContext _dbContext;

    public HealthController(KpiDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Verifies that the API can connect to the SQL Server Express database and read system settings.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
        if (!canConnect)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                status = "Error",
                databaseConnected = false,
                message = "تعذر الاتصال بقاعدة البيانات."
            });
        }

        var defaultTarget = await _dbContext.SystemSettings
            .Where(s => s.SettingKey == "DefaultKpiTargetValue" && s.OrganizationId == null)
            .Select(s => s.SettingValue)
            .FirstOrDefaultAsync(cancellationToken);

        return Ok(new
        {
            status = "Healthy",
            databaseConnected = true,
            databaseName = _dbContext.Database.GetDbConnection().Database,
            dataSource = _dbContext.Database.GetDbConnection().DataSource,
            defaultKpiTargetValue = defaultTarget
        });
    }
}
