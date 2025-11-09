using Microsoft.EntityFrameworkCore;
using MovieBackend.Models;

public class UserConfig
{
    public static void MakeConfig(ModelBuilder modelBuilder)
    {
        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("user", "public");

            // Defining the primary key
            entity.HasKey(e => e.Username);

            // Defining the properties and column names
            entity.Property(e => e.Username).HasMaxLength(255).IsRequired();
            entity.Property(e => e.Password).HasMaxLength(255).IsRequired();
            entity.Property(e => e.FirstName).HasMaxLength(255).IsRequired();
            entity.Property(e => e.LastName).HasMaxLength(255).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(255).IsRequired();

            // Optional: Define relationships (Navigation properties)
            // entity.HasMany(e => e.TitleBookmarks)
            //       .WithOne(t => t.User)
            //       .HasForeignKey(t => t.Username)
            //       .OnDelete(DeleteBehavior.Cascade);

            // entity.HasMany(e => e.PersonBookmarks)
            //       .WithOne(p => p.User)
            //       .HasForeignKey(p => p.Username)
            //       .OnDelete(DeleteBehavior.Cascade);
        });
    }
}