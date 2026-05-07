using BookCircle.API.Data;
using BookCircle.API.DTOs;
using BookCircle.API.Middleware;
using BookCircle.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookCircle.API.Controllers;

[ApiController]
[Route("api/lists")]
[Authorize]
public class ReadingListsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ReadingListsController(AppDbContext db) => _db = db;

    // GET /api/lists
    [HttpGet]
    public async Task<IActionResult> GetMine()
    {
        var lists = await _db.ReadingLists
            .Where(l => l.UserId == User.GetUserId())
            .Select(l => new ReadingListDto(
                l.Id, l.Name,
                l.ReadingListBooks.Count,
                l.CreatedAt))
            .ToListAsync();
        return Ok(lists);
    }

    // GET /api/lists/{id}/books
    [HttpGet("{id:guid}/books")]
    public async Task<IActionResult> GetBooks(Guid id)
    {
        var list = await _db.ReadingLists
            .Include(l => l.ReadingListBooks)
                .ThenInclude(rlb => rlb.BookPost).ThenInclude(b => b.Owner)
            .FirstOrDefaultAsync(l => l.Id == id && l.UserId == User.GetUserId());

        if (list is null) return NotFound();

        var books = list.ReadingListBooks.Select(rlb => rlb.BookPost);
        return Ok(books.Select(b => new BookResponseDto(
            b.Id, b.Title, b.Genre, b.Isbn, b.Language,
            b.PublicationDate?.ToString(), b.BorrowPrice,
            b.Status.ToString(),
            b.AvailabilityStart?.ToString(), b.AvailabilityEnd?.ToString(),
            b.CoverImageUrl, b.IsApproved,
            b.Owner?.Name ?? "", b.OwnerId, b.CreatedAt)));
    }

    // POST /api/lists
    [HttpPost]
    public async Task<IActionResult> Create(CreateReadingListDto dto)
    {
        var list = new ReadingList { UserId = User.GetUserId(), Name = dto.Name };
        _db.ReadingLists.Add(list);
        await _db.SaveChangesAsync();
        return Created("", new { id = list.Id, list.Name });
    }

    // POST /api/lists/{id}/books
    [HttpPost("{id:guid}/books")]
    public async Task<IActionResult> AddBook(Guid id, AddBookToListDto dto)
    {
        var list = await _db.ReadingLists
            .FirstOrDefaultAsync(l => l.Id == id && l.UserId == User.GetUserId());
        if (list is null) return NotFound();

        var already = await _db.ReadingListBooks
            .AnyAsync(r => r.ReadingListId == id && r.BookPostId == dto.BookPostId);
        if (already) return Conflict(new { message = "Book already in this list" });

        _db.ReadingListBooks.Add(new ReadingListBook
        {
            ReadingListId = id,
            BookPostId = dto.BookPostId
        });
        await _db.SaveChangesAsync();
        return Ok(new { message = "Book added to list" });
    }

    // DELETE /api/lists/{id}/books/{bookId}
    [HttpDelete("{id:guid}/books/{bookId:guid}")]
    public async Task<IActionResult> RemoveBook(Guid id, Guid bookId)
    {
        var entry = await _db.ReadingListBooks
            .FirstOrDefaultAsync(r => r.ReadingListId == id && r.BookPostId == bookId);
        if (entry is null) return NotFound();

        _db.ReadingListBooks.Remove(entry);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/lists/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var list = await _db.ReadingLists
            .FirstOrDefaultAsync(l => l.Id == id && l.UserId == User.GetUserId());
        if (list is null) return NotFound();
        _db.ReadingLists.Remove(list);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}