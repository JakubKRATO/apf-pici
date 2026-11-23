using ContactBook.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContactBook
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=Contact.db");
            }
        }

        public DbSet<Contact> Contacts => Set<Contact>();
        public DbSet<Note> ContactNotes => Set<Note>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<ContactTag> ContactTags => Set<ContactTag>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Contact>(entity =>
            {
                entity.Property(c => c.FullName)
                .HasMaxLength(120)
                .IsRequired();

                entity.Property(c => c.Email)
                .HasMaxLength(80)
                .IsRequired();

                entity.HasIndex(c => c.Email).IsUnique();


            });

            modelBuilder.Entity<ContactTag>(entity =>
            {
                entity.HasKey(ct => new { ct.ContactId, ct.TagId });
                entity.HasOne(ct => ct.Contact)
                    .WithMany(c => c.ContactTag)
                    .HasForeignKey(ct => ct.ContactId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ct => ct.Tag)
                    .WithMany(t => t.ContactTags)   
                    .HasForeignKey(ct => ct.TagId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Tag>(entity =>
            {
                entity.Property(t => t.TagName)
                .HasMaxLength(50)
                .IsRequired();
                entity.HasIndex(t => t.TagName).IsUnique();
            });
        }
    } 
}
