using Microsoft.EntityFrameworkCore;

namespace Blog
{
    internal class BlogDbContext : DbContext
    {
        public BlogDbContext() { }
        public BlogDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Blogger> Bloggers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySQL("server=localhost;database=blog;user=root;password=");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Blogger>(entity =>
            {
                entity.HasKey(e => e.ID);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(100);
                entity.Property(e => e.RegTime).IsRequired();
            });
        }
    }
}
