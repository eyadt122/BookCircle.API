using BookCircle.API.Data;
using BookCircle.API.DTOs;
using BookCircle.API.Middleware;
using BookCircle.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookCircle.API.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _db;
    public BooksController(AppDbContext db) => _db = db;

    // GET /api/books — public browse
    [HttpGet]
    public async Task<IActionResult> Browse(
        [FromQuery] string? genre,
        [FromQuery] string? language,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string? search)
    {
        var q = _db.BookPosts.Include(b => b.Owner)
                             .Where(b => b.IsApproved);

        if (!string.IsNullOrEmpty(genre)) q = q.Where(b => b.Genre == genre);
        if (!string.IsNullOrEmpty(language)) q = q.Where(b => b.Language == language);
        if (maxPrice.HasValue) q = q.Where(b => b.BorrowPrice <= maxPrice);
        if (!string.IsNullOrEmpty(search))
            q = q.Where(b => b.Title.Contains(search) || b.Owner.Name.Contains(search));

        var books = await q.OrderByDescending(b => b.CreatedAt).ToListAsync();
        return Ok(books.Select(ToDto));
    }

    // GET /api/books/{id} — public
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var b = await _db.BookPosts.Include(b => b.Owner)
                                   .FirstOrDefaultAsync(b => b.Id == id);
        return b is null ? NotFound() : Ok(ToDto(b));
    }

    // GET /api/books/my — owner only
    [HttpGet("my"), Authorize(Roles = "Owner")]
    public async Task<IActionResult> MyBooks()
    {
        var books = await _db.BookPosts
            .Include(b => b.Owner)
            .Where(b => b.OwnerId == User.GetUserId())
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
        return Ok(books.Select(ToDto));
    }

    // POST /api/books — owner creates
    [HttpPost, Authorize(Roles = "Owner")]
    public async Task<IActionResult> Create(CreateBookDto dto)
    {
        var book = new BookPost
        {
            OwnerId = User.GetUserId(),
            Title = dto.Title,
            Genre = dto.Genre,
            Isbn = dto.Isbn,
            Language = dto.Language ?? "English",
            PublicationDate = dto.PublicationDate is not null ? DateOnly.Parse(dto.PublicationDate) : null,
            BorrowPrice = dto.BorrowPrice,
            AvailabilityStart = dto.AvailabilityStart is not null ? DateOnly.Parse(dto.AvailabilityStart) : null,
            AvailabilityEnd = dto.AvailabilityEnd is not null ? DateOnly.Parse(dto.AvailabilityEnd) : null,
            CoverImageUrl = dto.CoverImageUrl
        };

        _db.BookPosts.Add(book);
        await _db.SaveChangesAsync();
        return Created($"/api/books/{book.Id}", new { message = "Book submitted for approval", id = book.Id });
    }

    // PUT /api/books/{id} — owner updates
    [HttpPut("{id:guid}"), Authorize(Roles = "Owner")]
    public async Task<IActionResult> Update(Guid id, UpdateBookDto dto)
    {
        var book = await _db.BookPosts.FirstOrDefaultAsync(
            b => b.Id == id && b.OwnerId == User.GetUserId());
        if (book is null) return NotFound();

        book.Title = dto.Title;
        book.Genre = dto.Genre;
        book.Isbn = dto.Isbn;
        book.Language = dto.Language ?? "English";
        book.PublicationDate = dto.PublicationDate is not null ? DateOnly.Parse(dto.PublicationDate) : null;
        book.BorrowPrice = dto.BorrowPrice;
        book.AvailabilityStart = dto.AvailabilityStart is not null ? DateOnly.Parse(dto.AvailabilityStart) : null;
        book.AvailabilityEnd = dto.AvailabilityEnd is not null ? DateOnly.Parse(dto.AvailabilityEnd) : null;
        book.CoverImageUrl = dto.CoverImageUrl;
        book.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(new { message = "Book updated" });
    }

    // DELETE /api/books/{id} — owner deletes (blocked if borrowed)
    [HttpDelete("{id:guid}"), Authorize(Roles = "Owner")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var book = await _db.BookPosts.FirstOrDefaultAsync(
            b => b.Id == id && b.OwnerId == User.GetUserId());
        if (book is null) return NotFound();
        if (book.Status == BookStatus.Borrowed)
            return BadRequest(new { message = "Cannot delete a currently borrowed book" });

        _db.BookPosts.Remove(book);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Book deleted" });
    }

    private static BookResponseDto ToDto(BookPost b) => new(
        b.Id, b.Title, b.Genre, b.Isbn, b.Language,
        b.PublicationDate?.ToString(),
        b.BorrowPrice, b.Status.ToString(),
        b.AvailabilityStart?.ToString(), b.AvailabilityEnd?.ToString(),
        b.CoverImageUrl, b.IsApproved,
        b.Owner?.Name ?? "", b.OwnerId, b.CreatedAt
    );
}