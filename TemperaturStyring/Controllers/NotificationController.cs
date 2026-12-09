using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TemperaturStyring.Models;

namespace TemperaturStyring.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    private readonly NotificationHistory history;

    public NotificationController(NotificationHistory history)
    {
        this.history = history;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<Notification>> Get()
    {
        return Ok(history.All);
    }

    [HttpPost]
    public ActionResult<IReadOnlyList<Notification>> Add(NotificationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RoomName) || string.IsNullOrWhiteSpace(request.Action))
        {
            return BadRequest("Room name and action are required.");
        }

        history.Add(new Notification(request.RoomName, request.Action, DateTime.UtcNow));
        return Ok(history.All);
    }

    public sealed class NotificationRequest
    {
        public string RoomName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
    }
}
