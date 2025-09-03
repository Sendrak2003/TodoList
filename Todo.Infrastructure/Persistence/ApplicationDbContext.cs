
using Microsoft.EntityFrameworkCore;
using Todo.Application.Common.Interfaces;
using Todo.Domain.Entities;

namespace Todo.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public DbSet<TodoItem> TodoItems => Set<TodoItem>();
        public DbSet<User> Users => Set<User>();

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => x.Username).IsUnique();
                b.Property(x => x.Username).IsRequired().HasMaxLength(100);
                b.Property(x => x.PasswordHash).IsRequired();
            });

            modelBuilder.Entity<TodoItem>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Title).IsRequired().HasMaxLength(250);
            });
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            await base.SaveChangesAsync(cancellationToken);
    }
}
