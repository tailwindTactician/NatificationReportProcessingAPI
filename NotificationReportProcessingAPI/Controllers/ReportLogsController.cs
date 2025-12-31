using Microsoft.AspNetCore.Mvc;
using NotificationReportProcessingAPI.Interfaces;

namespace NotificationReportProcessingAPI.Controllers;

[ApiController]
[Route("api/report-logs")]
public class ReportLogsController : ControllerBase
{
    private readonly IReportLogService _service;

    public ReportLogsController(IReportLogService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());
}