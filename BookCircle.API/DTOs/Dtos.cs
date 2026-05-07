namespace BookCircle.API.DTOs;

// ── Auth ──────────────────────────────────────────────────
public record RegisterDto(string Name, string Email, string Password, string Role);
public record LoginDto(string Email, string Password);
public record AuthResponseDto(string Token, UserDto User);
public record UserDto(Guid Id, string Name, string Email, string Role);

// ── Book ──────────────────────────────────────────────────
public record CreateBookDto(
    string Title,
    string Genre,
    string? Isbn,
    string Language,
    string? PublicationDate,
    decimal BorrowPrice,
    string? AvailabilityStart,
    string? AvailabilityEnd,
    string? CoverImageUrl
);

public record UpdateBookDto(
    string Title,
    string Genre,
    string? Isbn,
    string Language,
    string? PublicationDate,
    decimal BorrowPrice,
    string? AvailabilityStart,
    string? AvailabilityEnd,
    string? CoverImageUrl
);

public record BookResponseDto(
    Guid Id,
    string Title,
    string Genre,
    string? Isbn,
    string Language,
    string? PublicationDate,
    decimal BorrowPrice,
    string Status,
    string? AvailabilityStart,
    string? AvailabilityEnd,
    string? CoverImageUrl,
    bool IsApproved,
    string OwnerName,
    Guid OwnerId,
    DateTime CreatedAt
);

// ── Borrow ────────────────────────────────────────────────
public record CreateBorrowDto(Guid BookId, string? StartDate, string? EndDate);

public record BorrowResponseDto(
    Guid Id,
    Guid BookId,
    string BookTitle,
    Guid ReaderId,
    string ReaderName,
    string ReaderEmail,
    string Status,
    string? StartDate,
    string? EndDate,
    DateTime CreatedAt
);

// ── Comment ───────────────────────────────────────────────
public record CreateCommentDto(Guid BookId, string Content, Guid? ParentId);

public record CommentResponseDto(
    Guid Id,
    Guid BookId,
    Guid UserId,
    string UserName,
    Guid? ParentId,
    string Content,
    DateTime CreatedAt,
    List<CommentResponseDto> Replies
);

// ── Like ──────────────────────────────────────────────────
public record LikeDto(Guid BookId, bool IsLike);
public record LikeCountDto(int Likes, int Dislikes, bool? UserVote);

// ── Reading List ──────────────────────────────────────────
public record CreateReadingListDto(string Name);
public record AddBookToListDto(Guid BookPostId);
public record ReadingListDto(Guid Id, string Name, int BookCount, DateTime CreatedAt);

// ── Notification ──────────────────────────────────────────
public record NotificationDto(
    Guid Id,
    string Type,
    string Message,
    bool IsRead,
    Guid? RefId,
    DateTime CreatedAt
);

// ── Admin ─────────────────────────────────────────────────
public record PendingOwnerDto(Guid Id, string Name, string Email, DateTime CreatedAt);
public record PendingBookDto(Guid Id, string Title, string OwnerName, string Genre, decimal BorrowPrice, DateTime CreatedAt);