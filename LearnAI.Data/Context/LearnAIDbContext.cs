using LearnAI.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearnAI.Data.Context
{
    public class LearnAIDbContext : DbContext
    {
        public LearnAIDbContext(DbContextOptions<LearnAIDbContext> options) : base(options)
        {
        }

        public DbSet<AppUserModel> Users => Set<AppUserModel>();
        public DbSet<CurriculumWeek> CurriculumWeeks => Set<CurriculumWeek>();
        public DbSet<CurriculumDay> CurriculumDays => Set<CurriculumDay>();
        public DbSet<CurriculumSection> CurriculumSections => Set<CurriculumSection>();
        public DbSet<CurriculumItem> CurriculumItems => Set<CurriculumItem>();
        public DbSet<UserItemProgress> UserItemProgress => Set<UserItemProgress>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppUserModel>(e =>
            {
                e.HasIndex(u => u.Email).IsUnique();
                e.HasIndex(u => u.Iid).IsUnique();
                e.HasQueryFilter(u => u.IsActive);
            });

            modelBuilder.Entity<CurriculumWeek>(e =>
            {
                e.HasIndex(w => w.WeekKey).IsUnique();
                e.HasIndex(w => w.Iid).IsUnique();
                e.HasQueryFilter(w => w.IsActive);
            });

            modelBuilder.Entity<CurriculumDay>(e =>
            {
                e.HasIndex(d => d.Iid).IsUnique();
                e.HasQueryFilter(d => d.IsActive);
            });

            modelBuilder.Entity<CurriculumSection>(e =>
            {
                e.HasIndex(s => s.Iid).IsUnique();
                e.HasQueryFilter(s => s.IsActive);
            });

            modelBuilder.Entity<CurriculumItem>(e =>
            {
                e.HasIndex(i => i.Iid).IsUnique();
                e.HasQueryFilter(i => i.IsActive);
            });

            modelBuilder.Entity<UserItemProgress>(e =>
            {
                e.HasIndex(p => new { p.UserKey, p.ItemUid }).IsUnique();
                e.HasIndex(p => p.Iid).IsUnique();
                e.HasQueryFilter(p => p.IsActive);
            });
        }

        public override int SaveChanges()
        {
            ApplyAuditDefaults();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditDefaults();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyAuditDefaults()
        {
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<BaseModel>())
            {
                if (entry.State == EntityState.Added)
                {
                    if (entry.Entity.Uid == Guid.Empty)
                        entry.Entity.Uid = Guid.NewGuid();
                    entry.Entity.CreateDate ??= now;
                    entry.Entity.IsActive = true;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Property(e => e.Iid).IsModified = false;
                    entry.Entity.UpdateDate = now;
                }
                else if (entry.State == EntityState.Deleted)
                {
                    entry.State = EntityState.Modified;
                    entry.Property(e => e.Iid).IsModified = false;
                    entry.Entity.IsActive = false;
                    entry.Entity.DeleteDate = now;
                }
            }
        }
    }
}