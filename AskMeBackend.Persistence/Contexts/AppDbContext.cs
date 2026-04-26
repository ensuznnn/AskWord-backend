using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using AskMeBackend.Domain.Entities;
using AskMeBackend.Application.Common.Interfaces;
using AskMeBackend.Domain.Entities.Common;

namespace AskMeBackend.Persistence.Contexts
{
    public class AppDbContext : IdentityDbContext<AppUser>, IAppDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Word> Words { get; set; } = null!;
        public DbSet<Comment> Comments { get; set; } = null!;
        public DbSet<CommentLike> CommentLikes { get; set; } = null!;
        public DbSet<CommentStats> CommentStats { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;
        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
        public DbSet<RefreshTokenAudit> RefreshTokenAudits { get; set; } = null!;
        public DbSet<UserProfile> UserProfiles { get; set; } = null!;
        public DbSet<UserSettings> UserSettings { get; set; } = null!;
        public DbSet<UserPreferredLanguage> UserPreferredLanguages { get; set; }    

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            builder.Entity<Word>()
                .HasMany(w => w.Comments)
                .WithOne(c => c.Word)
                .HasForeignKey(c => c.WordId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<Word>()
                .HasMany(w => w.Notifications)
                .WithOne(n => n.Word)
                .HasForeignKey(n => n.WordId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<Comment>()
                .HasOne(c => c.CommentStats)
                .WithOne(cs => cs.Comment)
                .HasForeignKey<CommentStats>(cs => cs.CommentId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<Comment>()
                .HasMany(c => c.Replies)
                .WithOne(c => c.ParentComment)
                .HasForeignKey(c => c.ParentCommentId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<CommentLike>()
                .HasOne(cl => cl.Comment)
                .WithMany() 
                .HasForeignKey(cl => cl.CommentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CommentLike>()
                .HasOne(cl => cl.User)
                .WithMany() 
                .HasForeignKey(cl => cl.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Notification>()
                .HasOne(n => n.FromUser)
                .WithMany() 
                .HasForeignKey(n => n.FromUserId)
                .OnDelete(DeleteBehavior.Restrict);

     
            builder.Entity<Notification>()
                .HasOne(n => n.Comment)
                .WithMany()
                .HasForeignKey(n => n.CommentId)
                .OnDelete(DeleteBehavior.SetNull);

   
            builder.Entity<RefreshToken>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Token).IsRequired();
                entity.Property(e => e.Expiration).IsRequired();
                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.IsRevoked).HasDefaultValue(false);
                entity.Property(e => e.DeviceInfo).HasMaxLength(200);
            });


            builder.Entity<RefreshTokenAudit>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.Action).IsRequired().HasMaxLength(50);
                entity.Property(e => e.TokenHash).IsRequired();
                entity.Property(e => e.DeviceInfo).HasMaxLength(200);
                entity.Property(e => e.IpAddress).HasMaxLength(50);
                entity.Property(e => e.Timestamp).IsRequired();
            });

            builder.Entity<UserProfile>()
                .HasOne(up => up.Settings)
                .WithOne(us => us.UserProfile)
                .HasForeignKey<UserSettings>(us => us.UserProfileId) 
                .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<UserSettings>()
                .HasMany(us => us.PreferredLanguages)
                .WithOne(upl => upl.UserSettings)
                .HasForeignKey(upl => upl.UserSettingsId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        public override int SaveChanges()
        {
            var entries = ChangeTracker.Entries<BaseEntity>();
            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                    entry.Entity.CreatedAt = DateTime.UtcNow;

                if (entry.State == EntityState.Modified)
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
            }

            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<BaseEntity>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}