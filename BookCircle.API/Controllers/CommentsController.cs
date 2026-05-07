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
[Route("api/comments")]
public class CommentsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IHubContext<NotificationHub> _hub;

    public CommentsController(AppDbContext db, IHubContext<NotificationHub> hub)
    {
        _db = db;
        _hub = hub;
    }

    // GET /api/comments/{bookId} — public
    [HttpGet("{bookId:guid}")]
    public async Task<IActionResult> GetByBook(Guid bookId)
    {
        var comments = await _db.Comments
            .Include(c => c.User)
            .Include(c => c.Replies).ThenInclude(r => r.User)
            .Where(c => c.BookId == bookId && c.ParentId == null)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
        return Ok(comments.Select(ToDto));
    }

    // POST /api/comments
    [HttpPost, Authorize]
    public async Task<IActionResult> Post(CreateCommentDto dto)
    {
        var book = await _db.BookPosts.FindAsync(dto.BookId);
        if (book is null) return NotFound();

        var comment = new Comment
        {
            BookId = dto.BookId,
            UserId = User.GetUserId(),
            ParentId = dto.ParentId,
            Content = dto.Content
        };
        _db.Comments.Add(comment);

        if (book.OwnerId != User.GetUserId())
        {
            var notif = new Notification
            {
                UserId = book.OwnerId,
                Type = NotificationType.Comment,
                RefId = book.Id,
                Message = $"{User.GetUserName()} commented on \"{book.Title}\""
            };
            _db.Notifications.Add(notif);
            await _db.SaveChangesAsync();

            await _hub.Clients.Group(book.OwnerId.ToString())
                .SendAsync("ReceiveNotification", new { notif.Type, notif.Message });
        }
        else
        {
            await _db.SaveChangesAsync();
        }

        return Created("", new { id = comment.Id });
    }

    // DELETE /api/comments/{id}
    [HttpDelete("{id:guid}"), Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        var c = await _db.Comments.FindAsync(id);
        if (c is null || c.UserId != User.GetUserId()) return NotFound();
        _db.Comments.Remove(c);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static CommentResponseDto ToDto(Comment c) => new(
        c.Id, c.BookId, c.UserId, c.User?.Name ?? "",
        c.ParentId, c.Content, c.CreatedAt,
        c.Replies?.Select(ToDto).ToList() ?? new()
    );
}