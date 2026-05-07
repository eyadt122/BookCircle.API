using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookCircle.API.Models;

public enum BookStatus { Available, Borrowed }

public class BookPost
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();

    public Guid OwnerId { get; set; }

    [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(80)] public string Genre { get; set; } = string.Empty;
    [MaxLength(20)] public string? Isbn { get; set; }
    [MaxLength(60)] public string Language { get; set; } = "English";
    public DateOnly? PublicationDate { get; set; }

    [Column(TypeName = "decimal(8,2)")]
    public decimal BorrowPrice { get; set; } = 0;
    public BookStatus Status { get; set; } = BookStatus.Available;
    public DateOnly? AvailabilityStart { get; set; }
    public DateOnly? AvailabilityEnd { get; set; }

    [MaxLength(500)] public string? CoverImageUrl { get; set; }
    public bool IsApproved { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User Owner { get; set; } = null!;
    public ICollection<BorrowRequest> BorrowRequests { get; set; } = new List<BorrowRequest>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Like> Likes { get; set; } = new List<Like>();
    public ICollection<ReadingListBook> ReadingListBooks { get; set; } = new List<ReadingListBook>();
}