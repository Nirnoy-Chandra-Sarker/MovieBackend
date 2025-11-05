using Microsoft.EntityFrameworkCore;
using MovieBackend.Models;

public class TitleConfig
{
    
    public static void MakeConfig(ModelBuilder modelBuilder)
    {
        // Title
            modelBuilder.Entity<Title>(entity =>
            {
                entity.ToTable("title", "public");
                entity.HasKey(e => e.TitleId);
                  entity.Property(e => e.TitleId).HasColumnName("title_id");
                entity.Property(e => e.PrimaryTitle).HasColumnName("primary_title");
                  entity.Property(e => e.PrimaryTitle).HasColumnName("primary_title");

                //     entity.Property(e => e.PrimaryTitle).IsRequired();
                entity.Property(e => e.OriginalTitle).HasColumnName("original_title");
            //     entity.Property(e => e.TitleTypeId).HasMaxLength(20);
            //     entity.Property(e => e.IsAdult);
            //     entity.Property(e => e.StartYear).HasColumnType("char(4)");
            //     entity.Property(e => e.EndYear).HasColumnType("char(4)");
            //     entity.Property(e => e.RuntimeMinutes);
            //     entity.Property(e => e.Plot);
            //     entity.Property(e => e.Poster);

            //     entity.HasOne(t => t.TitleType)
            //           .WithMany(tt => tt.Titles)
            //           .HasForeignKey(t => t.TitleTypeId)
            //           .OnDelete(DeleteBehavior.NoAction);
            });
    }
} 