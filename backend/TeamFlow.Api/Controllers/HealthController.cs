using Microsoft.AspNetCore.Mvc;
using TeamFlow.Api.Data;

namespace TeamFlow.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ILogger<HealthController> _logger;

    // DbContext ve logger DI ile gelir (Program.cs'te AddDbContext zaten kayıtlı).
    public HealthController(AppDbContext db, ILogger<HealthController> logger)
    {
        _db = db;
        _logger = logger;
    }

    // GET api/health
    // cancellationToken: istemci bağlantıyı kapatırsa DB denemesi de iptal edilir
    // (ASP.NET bunu HttpContext.RequestAborted'a otomatik bağlar).
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        bool databaseIsUp;
        try
        {
            // DB'ye bağlanmayı dener; bağlanamazsa false döner.
            databaseIsUp = await _db.Database.CanConnectAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Health check: database connection failed.");
            databaseIsUp = false;
        }

        if (!databaseIsUp)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                status = 503,
                code = "SERVICE_UNAVAILABLE"
            });
        }

        return Ok(new
        {
            status = "ok",
            application = "TeamFlow",
            database = "ok",
            time = DateTime.UtcNow
        });
    }
}
