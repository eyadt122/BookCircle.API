using BookCircle.API.Data;
using BookCircle.API.DTOs;
using BookCircle.API.Hubs;
using BookCircle.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace BookCircle.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IHubContext<NotificationHub> _hub;

    public AdminController(AppDbContext db, IHubContext<NotificationHub> hub)
    {
        _db = db;
        _hub = hub;
    }

    // GET /api/admin/pending-accounts
    [HttpGet("pending-accounts")]
    public async Task<IActionResult> PendingAccounts()
    {
        var users = await _db.Users
            .Where(u => u.Role == UserRole.Owner && !u.IsApproved)
            .OrderBy(u => u.CreatedAt)
            .ToListAsync();
        return Ok(users.Select(u =>
            new PendingOwnerDto(u.Id, u.Name, u.Email, u.CreatedAt)));
    }

    // PUT /api/admin/accounts/{id}/approve
    [HttpPut("accounts/{id:guid}/approve")]
    public async Task<IActionResult> ApproveAccount(Guid id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return NotFound();

        user.IsApproved = true;
        var notif = new Notification
        {
            UserId = id,
            Type = NotificationType.AccountApproved,
            Message = "Your account has been approved! You can now list books."
        };
        _db.Notifications.Add(notif);
        await _db.SaveChangesAsync();

        await _hub.Clients.Group(id.ToString())
            .SendAsync("ReceiveNotification", new { notif.Type, notif.Message });

        return Ok(new { message = "Account approved" });
    }

    // PUT /api/admin/accounts/{id}/reject
    [HttpPut("accounts/{id:guid}/reject")]
    public async Task<IActionResult> RejectAccount(Guid id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return NotFound();

        var notif = new Notification
        {
            UserId = id,
            Type = NotificationType.AccountRejected,
            Message = "Your account registration was rejected by the admin."
        };
        _db.Notifications.Add(notif);
        await _db.SaveChangesAsync();

        await _hub.Clients.Group(id.ToString())
            .SendAsync("ReceiveNotification", new { notif.Type, notif.Message });

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Account rejected" });
    }

    // GET /api/admin/pending-posts
    [HttpGet("pending-posts")]
    public async Task<IActionResult> PendingPosts()
    {
        var books = await _db.BookPosts
            .Include(b => b.Owner)
            .Where(b => !b.IsApproved)
            .OrderBy(b => b.CreatedAt)
            .ToListAsync();
        return Ok(books.Select(b =>
            new PendingBookDto(b.Id, b.Title, b.Owner.Name, b.Genre, b.BorrowPrice, b.CreatedAt)));
    }

    // PUT /api/admin/posts/{id}/approve
    [HttpPut("posts/{id:guid}/approve")]
    public async Task<IActionResult> ApprovePost(Guid id)
    {
        var book = await _db.BookPosts.FindAsync(id);
        if (book is null) return NotFound();

        book.IsApproved = true;
        var notif = new Notification
        {
            UserId = book.OwnerId,
            Type = NotificationType.PostApproved,
            RefId = id,
            Message = $"Your book \"{book.Title}\" has been approved and is now listed."
        };
        _db.Notifications.Add(notif);
        await _db.SaveChangesAsync();

        await _hub.Clients.Group(book.OwnerId.ToString())
            .SendAsync("ReceiveNotification", new { notif.Type, notif.Message });

        return Ok(new { message = "Post approved" });
    }

    // PUT /api/admin/posts/{id}/reject
    [HttpPut("posts/{id:guid}/reject")]
    public async Task<IActionResult> RejectPost(Guid id)
    {
        var book = await _db.BookPosts.FindAsync(id);
        if (book is null) return NotFound();

        var notif = new Notification
        {
            UserId = book.OwnerId,
            Type = NotificationType.PostRejected,
            RefId = id,
            Message = $"Your book \"{book.Title}\" was rejected by admin."
        };
        _db.Notifications.Add(notif);
        await _db.SaveChangesAsync();

        await _hub.Clients.Group(book.OwnerId.ToString())
            .SendAsync("ReceiveNotification", new { notif.Type, notif.Message });

        _db.BookPosts.Remove(book);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Post rejected" });
    }
}