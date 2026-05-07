using System.ComponentModel.DataAnnotations;

namespace BookCircle.API.Models;

// ── Borrow Request ────────────────────────────────────────
public enum BorrowStatus { Pending, Accepted, Rejected }

public class BorrowRequest
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();

    public Guid BookId { get; set; }
    public Guid ReaderId { get; set; }
    public BorrowStatus Status { get; set; } = BorrowStatus.Pending;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public BookPost Book { get; set; } = null!;
    public User Reader { get; set; } = null!;
}

// ── Comment ───────────────────────────────────────────────
public class Comment
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();

    public Guid BookId { get; set; }
    public Guid UserId { get; set; }
    public Guid? ParentId { get; set; }

    [Required] public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public BookPost Book { get; set; } = null!;
    public User User { get; set; } = null!;
    public Comment? Parent { get; set; }
    public ICollection<Comment> Replies { get; set; } = new List<Comment>();
}

// ── Like ──────────────────────────────────────────────────
public class Like
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();

    public Guid BookId { get; set; }
    public Guid UserId { get; set; }
    public bool IsLike { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public BookPost Book { get; set; } = null!;
    public User User { get; set; } = null!;
}

// ── Reading List ──────────────────────────────────────────
public class ReadingList
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "My List";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public ICollection<ReadingListBook> ReadingListBooks { get; set; } = new List<ReadingListBook>();
}

// ── Reading List Book (join table) ────────────────────────
public class ReadingListBook
{
    public Guid ReadingListId { get; set; }
    public Guid BookPostId { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public ReadingList ReadingList { get; set; } = null!;
    public BookPost BookPost { get; set; } = null!;
}

// ── Notification ──────────────────────────────────────────
public enum NotificationType
{
    BorrowRequest, BorrowAccepted, BorrowRejected,
    Comment,
    PostApproved, PostRejected,
    AccountApproved, AccountRejected
}

public class Notification
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    public NotificationType Type { get; set; }
    public Guid? RefId { get; set; }
    [MaxLength(300)] public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}