using BookCircle.API.Data;
using BookCircle.API.DTOs;
using BookCircle.API.Hubs;
using BookCircle.API.Middleware;
using BookCircle.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace BookCircle.API.Controllers;

[ApiController]
[Route("api/borrow")]
[Authorize]
public class BorrowController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IHubContext<NotificationHub> _hub;

    public BorrowController(AppDbContext db, IHubContext<NotificationHub> hub)
    {
        _db = db;
        _hub = hub;
    }

    // POST /api/borrow — reader sends request
    [HttpPost, Authorize(Roles = "Reader")]
    public async Task<IActionResult> Send(CreateBorrowDto dto)
    {
        var book = await _db.BookPosts.FindAsync(dto.BookId);
        if (book is null || !book.IsApproved) return NotFound();
        if (book.Status == BookStatus.Borrowed)
            return BadRequest(new { message = "Book is already borrowed" });

        var alreadyPending = await _db.BorrowRequests.AnyAsync(
            r => r.BookId == dto.BookId && r.ReaderId == User.GetUserId()
              && r.Status == BorrowStatus.Pending);
        if (alreadyPending)
            return Conflict(new { message = "You already have a pending request for this book" });

        var req = new BorrowRequest
        {
            BookId = dto.BookId,
            ReaderId = User.GetUserId(),
            StartDate = dto.StartDate is not null ? DateOnly.Parse(dto.StartDate) : null,
            EndDate = dto.EndDate is not null ? DateOnly.Parse(dto.EndDate) : null
        };
        _db.BorrowRequests.Add(req);

        var notif = new Notification
        {
            UserId = book.OwnerId,
            Type = NotificationType.BorrowRequest,
            RefId = req.Id,
            Message = $"{User.GetUserName()} requested to borrow \"{book.Title}\""
        };
        _db.Notifications.Add(notif);
        await _db.SaveChangesAsync();

        await _hub.Clients.Group(book.OwnerId.ToString())
            .SendAsync("ReceiveNotification", new { notif.Type, notif.Message });

        return Created("", new { message = "Borrow request sent", id = req.Id });
    }

    // GET /api/borrow/incoming — owner sees requests
    [HttpGet("incoming"), Authorize(Roles = "Owner")]
    public async Task<IActionResult> Incoming()
    {
        var rows = await _db.BorrowRequests
            .Include(r => r.Book)
            .Include(r => r.Reader)
            .Where(r => r.Book.OwnerId == User.GetUserId())
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        return Ok(rows.Select(ToDto));
    }

    // GET /api/borrow/my — reader's own requests
    [HttpGet("my"), Authorize(Roles = "Reader")]
    public async Task<IActionResult> Mine()
    {
        var rows = await _db.BorrowRequests
            .Include(r => r.Book)
            .Include(r => r.Reader)
            .Where(r => r.ReaderId == User.GetUserId())
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        return Ok(rows.Select(ToDto));
    }

    // PUT /api/borrow/{id}/accept
    [HttpPut("{id:guid}/accept"), Authorize(Roles = "Owner")]
    public async Task<IActionResult> Accept(Guid id)
    {
        var req = await _db.BorrowRequests.Include(r => r.Book)
            .FirstOrDefaultAsync(r => r.Id == id && r.Book.OwnerId == User.GetUserId());
        if (req is null) return NotFound();

        req.Status = BorrowStatus.Accepted;
        req.Book.Status = BookStatus.Borrowed;

        var notif = new Notification
        {
            UserId = req.ReaderId,
            Type = NotificationType.BorrowAccepted,
            RefId = req.BookId,
            Message = $"Your borrow request for \"{req.Book.Title}\" was accepted!"
        };
        _db.Notifications.Add(notif);
        await _db.SaveChangesAsync();

        await _hub.Clients.Group(req.ReaderId.ToString())
            .SendAsync("ReceiveNotification", new { notif.Type, notif.Message });

        return Ok(new { message = "Request accepted" });
    }

    // PUT /api/borrow/{id}/reject
    [HttpPut("{id:guid}/reject"), Authorize(Roles = "Owner")]
    public async Task<IActionResult> Reject(Guid id)
    {
        var req = await _db.BorrowRequests.Include(r => r.Book)
            .FirstOrDefaultAsync(r => r.Id == id && r.Book.OwnerId == User.GetUserId());
        if (req is null) return NotFound();

        req.Status = BorrowStatus.Rejected;

        var notif = new Notification
        {
            UserId = req.ReaderId,
            Type = NotificationType.BorrowRejected,
            RefId = req.BookId,
            Message = $"Your borrow request for \"{req.Book.Title}\" was rejected."
        };
        _db.Notifications.Add(notif);
        await _db.SaveChangesAsync();

        await _hub.Clients.Group(req.ReaderId.ToString())
            .SendAsync("ReceiveNotification", new { notif.Type, notif.Message });

        return Ok(new { message = "Request rejected" });
    }

    private static BorrowResponseDto ToDto(BorrowRequest r) => new(
        r.Id, r.BookId, r.Book?.Title ?? "",
        r.ReaderId, r.Reader?.Name ?? "", r.Reader?.Email ?? "",
        r.Status.ToString(),
        r.StartDate?.ToString(), r.EndDate?.ToString(), r.CreatedAt
    );
}