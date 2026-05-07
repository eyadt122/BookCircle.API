using BookCircle.API.Data;
using BookCircle.API.DTOs;
using BookCircle.API.Middleware;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookCircle.API.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly AppDbContext _db;
    public NotificationsController(AppDbContext db) => _db = db;

    // GET /api/notifications
    [HttpGet]
    public async Task<IActionResult> GetMine()
    {
        var notifs = await _db.Notifications
            .Where(n => n.UserId == User.GetUserId())
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return Ok(notifs.Select(n => new NotificationDto(
            n.Id, n.Type.ToString(), n.Message, n.IsRead, n.RefId, n.CreatedAt)));
    }

    // PUT /api/notifications/{id}/read
    [HttpPut("{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id)
    {
        var n = await _db.Notifications.FirstOrDefaultAsync(
            n => n.Id == id && n.UserId == User.GetUserId());
        if (n is null) return NotFound();

        n.IsRead = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // PUT /api/notifications/read-all
    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllRead()
    {
        await _db.Notifications
            .Where(n => n.UserId == User.GetUserId() && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        return NoContent();
    }
}