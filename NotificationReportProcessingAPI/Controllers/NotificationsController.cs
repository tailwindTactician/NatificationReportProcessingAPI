using Microsoft.AspNetCore.Mvc;
using NotificationReportProcessingAPI.DTOs;
using NotificationReportProcessingAPI.Interfaces;

namespace NotificationReportProcessingAPI.Controllers;

[ApiController]
[Route("api/notifications")]
public class UserNotificationsController : ControllerBase
{
    private readonly IUserNotificationService _service;

    public UserNotificationsController(IUserNotificationService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserNotificationDto dto)
    {
        await _service.CreateAsync(dto);
        return Ok();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateUserNotificationDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok();
    }
}