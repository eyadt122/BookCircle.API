using BookCircle.API.Data;
using BookCircle.API.DTOs;
using BookCircle.API.Middleware;
using BookCircle.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookCircle.API.Controllers;

[ApiController]
[Route("api/likes")]
public class LikesController : ControllerBase
{
    private readonly AppDbContext _db;
    public LikesController(AppDbContext db) => _db = db;

    // GET /api/likes/{bookId} — public
    [HttpGet("{bookId:guid}")]
    public async Task<IActionResult> GetCounts(Guid bookId)
    {
        var likes = await _db.Likes.CountAsync(l => l.BookId == bookId && l.IsLike);
        var dislikes = await _db.Likes.CountAsync(l => l.BookId == bookId && !l.IsLike);

        bool? userVote = null;
        if (User.Identity?.IsAuthenticated == true)
        {
            var existing = await _db.Likes.FirstOrDefaultAsync(
                l => l.BookId == bookId && l.UserId == User.GetUserId());
            if (existing is not null) userVote = existing.IsLike;
        }

        return Ok(new LikeCountDto(likes, dislikes, userVote));
    }

    // POST /api/likes — toggle like/dislike
    [HttpPost, Authorize]
    public async Task<IActionResult> Toggle(LikeDto dto)
    {
        var existing = await _db.Likes.FirstOrDefaultAsync(
            l => l.BookId == dto.BookId && l.UserId == User.GetUserId());

        if (existing is not null)
        {
            if (existing.IsLike == dto.IsLike)
                _db.Likes.Remove(existing);
            else
                existing.IsLike = dto.IsLike;
        }
        else
        {
            _db.Likes.Add(new Like
            {
                BookId = dto.BookId,
                UserId = User.GetUserId(),
                IsLike = dto.IsLike
            });
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = "Vote recorded" });
    }
}