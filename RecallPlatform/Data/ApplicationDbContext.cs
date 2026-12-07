using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RecallPlatform.Models;

namespace RecallPlatform.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<RecallNotice> RecallNotices => Set<RecallNotice>();
    public DbSet<RiskReview> RiskReviews => Set<RiskReview>();
    public DbSet<ReviewNotice> ReviewNotices => Set<ReviewNotice>();
    public DbSet<ReviewShare> ReviewShares => Set<ReviewShare>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // A recall number identifies one notice, so it must be unique.
        builder.Entity<RecallNotice>()
            .HasIndex(n => new { n.RecallNumber, n.ProductCode })
            .IsUnique();

        // The same notice cannot be added to the same review twice.
        builder.Entity<ReviewNotice>()
            .HasIndex(rn => new { rn.RiskReviewId, rn.RecallNoticeId })
            .IsUnique();

        // The same review cannot be shared with the same customer twice.
        builder.Entity<ReviewShare>()
            .HasIndex(s => new { s.RiskReviewId, s.CustomerUserId })
            .IsUnique();

        // Deleting a review removes everything that belongs to it.
        builder.Entity<ReviewNotice>()
            .HasOne(rn => rn.RiskReview).WithMany(r => r.ReviewNotices)
            .HasForeignKey(rn => rn.RiskReviewId).OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ReviewShare>()
            .HasOne(s => s.RiskReview).WithMany(r => r.Shares)
            .HasForeignKey(s => s.RiskReviewId).OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Comment>()
            .HasOne(c => c.RiskReview).WithMany(r => r.Comments)
            .HasForeignKey(c => c.RiskReviewId).OnDelete(DeleteBehavior.Cascade);

        // Removing a notice from a review keeps its comments, as review-level comments.
        builder.Entity<Comment>()
            .HasOne(c => c.ReviewNotice).WithMany(rn => rn.Comments)
            .HasForeignKey(c => c.ReviewNoticeId).OnDelete(DeleteBehavior.SetNull);

        // Never delete a recall notice that a review depends on.
        builder.Entity<ReviewNotice>()
            .HasOne(rn => rn.RecallNotice).WithMany(n => n.ReviewNotices)
            .HasForeignKey(rn => rn.RecallNoticeId).OnDelete(DeleteBehavior.Restrict);

        // Never delete a user who has authored or shared records.
        builder.Entity<RiskReview>()
            .HasOne(r => r.CreatedBy).WithMany()
            .HasForeignKey(r => r.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ReviewShare>()
            .HasOne(s => s.Customer).WithMany()
            .HasForeignKey(s => s.CustomerUserId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ReviewShare>()
            .HasOne(s => s.SharedBy).WithMany()
            .HasForeignKey(s => s.SharedByUserId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Comment>()
            .HasOne(c => c.Author).WithMany()
            .HasForeignKey(c => c.AuthorUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
