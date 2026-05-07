using BookCircle.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BookCircle.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<BookPost> BookPosts => Set<BookPost>();
    public DbSet<BorrowRequest> BorrowRequests => Set<BorrowRequest>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Like> Likes => Set<Like>();
    public DbSet<ReadingList> ReadingLists => Set<ReadingList>();
    public DbSet<ReadingListBook> ReadingListBooks => Set<ReadingListBook>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        // ── Table names ───────────────────────────────────────
        mb.Entity<User>().ToTable("users");
        mb.Entity<BookPost>().ToTable("bookposts");
        mb.Entity<BorrowRequest>().ToTable("borrowrequests");
        mb.Entity<Comment>().ToTable("comments");
        mb.Entity<Like>().ToTable("likes");
        mb.Entity<ReadingList>().ToTable("readinglists");
        mb.Entity<ReadingListBook>().ToTable("readinglistbooks");
        mb.Entity<Notification>().ToTable("notifications");

        // ── User ──────────────────────────────────────────────
        mb.Entity<User>().HasIndex(u => u.Email).IsUnique();
        mb.Entity<User>().Property(u => u.Role).HasConversion<string>();
        mb.Entity<User>().Property(u => u.Name).HasColumnName("name");
        mb.Entity<User>().Property(u => u.Email).HasColumnName("email");
        mb.Entity<User>().Property(u => u.PasswordHash).HasColumnName("password_hash");
        mb.Entity<User>().Property(u => u.Role).HasColumnName("role");
        mb.Entity<User>().Property(u => u.IsApproved).HasColumnName("is_approved");
        mb.Entity<User>().Property(u => u.CreatedAt).HasColumnName("created_at");

        // ── BookPost ──────────────────────────────────────────
        mb.Entity<BookPost>().Property(b => b.Status).HasConversion<string>();
        mb.Entity<BookPost>()
            .HasOne(b => b.Owner).WithMany(u => u.BookPosts)
            .HasForeignKey(b => b.OwnerId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<BookPost>().Property(b => b.OwnerId).HasColumnName("owner_id");
        mb.Entity<BookPost>().Property(b => b.Title).HasColumnName("title");
        mb.Entity<BookPost>().Property(b => b.Genre).HasColumnName("genre");
        mb.Entity<BookPost>().Property(b => b.Isbn).HasColumnName("isbn");
        mb.Entity<BookPost>().Property(b => b.Language).HasColumnName("language");
        mb.Entity<BookPost>().Property(b => b.PublicationDate).HasColumnName("publication_date");
        mb.Entity<BookPost>().Property(b => b.BorrowPrice).HasColumnName("borrow_price");
        mb.Entity<BookPost>().Property(b => b.Status).HasColumnName("status");
        mb.Entity<BookPost>().Property(b => b.AvailabilityStart).HasColumnName("availability_start");
        mb.Entity<BookPost>().Property(b => b.AvailabilityEnd).HasColumnName("availability_end");
        mb.Entity<BookPost>().Property(b => b.CoverImageUrl).HasColumnName("cover_image_url");
        mb.Entity<BookPost>().Property(b => b.IsApproved).HasColumnName("is_approved");
        mb.Entity<BookPost>().Property(b => b.CreatedAt).HasColumnName("created_at");
        mb.Entity<BookPost>().Property(b => b.UpdatedAt).HasColumnName("updated_at");

        // ── BorrowRequest ─────────────────────────────────────
        mb.Entity<BorrowRequest>().Property(r => r.Status).HasConversion<string>();
        mb.Entity<BorrowRequest>()
            .HasOne(r => r.Book).WithMany(b => b.BorrowRequests)
            .HasForeignKey(r => r.BookId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<BorrowRequest>()
            .HasOne(r => r.Reader).WithMany(u => u.BorrowRequests)
            .HasForeignKey(r => r.ReaderId).OnDelete(DeleteBehavior.NoAction);
        mb.Entity<BorrowRequest>().Property(r => r.BookId).HasColumnName("book_id");
        mb.Entity<BorrowRequest>().Property(r => r.ReaderId).HasColumnName("reader_id");
        mb.Entity<BorrowRequest>().Property(r => r.Status).HasColumnName("status");
        mb.Entity<BorrowRequest>().Property(r => r.StartDate).HasColumnName("start_date");
        mb.Entity<BorrowRequest>().Property(r => r.EndDate).HasColumnName("end_date");
        mb.Entity<BorrowRequest>().Property(r => r.CreatedAt).HasColumnName("created_at");

        // ── Comment ───────────────────────────────────────────
        mb.Entity<Comment>()
            .HasOne(c => c.Parent).WithMany(c => c.Replies)
            .HasForeignKey(c => c.ParentId).OnDelete(DeleteBehavior.NoAction);
        mb.Entity<Comment>()
            .HasOne(c => c.Book).WithMany(b => b.Comments)
            .HasForeignKey(c => c.BookId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<Comment>()
            .HasOne(c => c.User).WithMany(u => u.Comments)
            .HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.NoAction);
        mb.Entity<Comment>().Property(c => c.BookId).HasColumnName("book_id");
        mb.Entity<Comment>().Property(c => c.UserId).HasColumnName("user_id");
        mb.Entity<Comment>().Property(c => c.ParentId).HasColumnName("parent_id");
        mb.Entity<Comment>().Property(c => c.Content).HasColumnName("content");
        mb.Entity<Comment>().Property(c => c.CreatedAt).HasColumnName("created_at");

        // ── Like ──────────────────────────────────────────────
        mb.Entity<Like>().HasIndex(l => new { l.BookId, l.UserId }).IsUnique();
        mb.Entity<Like>()
            .HasOne(l => l.Book).WithMany(b => b.Likes)
            .HasForeignKey(l => l.BookId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<Like>()
            .HasOne(l => l.User).WithMany(u => u.Likes)
            .HasForeignKey(l => l.UserId).OnDelete(DeleteBehavior.NoAction);
        mb.Entity<Like>().Property(l => l.BookId).HasColumnName("book_id");
        mb.Entity<Like>().Property(l => l.UserId).HasColumnName("user_id");
        mb.Entity<Like>().Property(l => l.IsLike).HasColumnName("is_like");
        mb.Entity<Like>().Property(l => l.CreatedAt).HasColumnName("created_at");

        // ── ReadingList ───────────────────────────────────────
        mb.Entity<ReadingList>()
            .HasOne(r => r.User).WithMany(u => u.ReadingLists)
            .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<ReadingList>().Property(r => r.UserId).HasColumnName("user_id");
        mb.Entity<ReadingList>().Property(r => r.Name).HasColumnName("name");
        mb.Entity<ReadingList>().Property(r => r.CreatedAt).HasColumnName("created_at");

        // ── ReadingListBook ───────────────────────────────────
        mb.Entity<ReadingListBook>().HasKey(r => new { r.ReadingListId, r.BookPostId });
        mb.Entity<ReadingListBook>()
            .HasOne(r => r.ReadingList).WithMany(l => l.ReadingListBooks)
            .HasForeignKey(r => r.ReadingListId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<ReadingListBook>()
            .HasOne(r => r.BookPost).WithMany(b => b.ReadingListBooks)
            .HasForeignKey(r => r.BookPostId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<ReadingListBook>().Property(r => r.ReadingListId).HasColumnName("list_id");
        mb.Entity<ReadingListBook>().Property(r => r.BookPostId).HasColumnName("book_id");
        mb.Entity<ReadingListBook>().Property(r => r.AddedAt).HasColumnName("added_at");

        // ── Notification ──────────────────────────────────────
        mb.Entity<Notification>().Property(n => n.Type).HasConversion<string>();
        mb.Entity<Notification>()
            .HasOne(n => n.User).WithMany(u => u.Notifications)
            .HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<Notification>().Property(n => n.UserId).HasColumnName("user_id");
        mb.Entity<Notification>().Property(n => n.Type).HasColumnName("type");
        mb.Entity<Notification>().Property(n => n.RefId).HasColumnName("ref_id");
        mb.Entity<Notification>().Property(n => n.Message).HasColumnName("message");
        mb.Entity<Notification>().Property(n => n.IsRead).HasColumnName("is_read");
        mb.Entity<Notification>().Property(n => n.CreatedAt).HasColumnName("created_at");

        // ── Seed default admin ────────────────────────────────
        mb.Entity<User>().HasData(new User
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Name = "Admin",
            Email = "admin@bookcircle.com",
            PasswordHash = "$2a$10$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy",
            Role = UserRole.Admin,
            IsApproved = true,
            CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}