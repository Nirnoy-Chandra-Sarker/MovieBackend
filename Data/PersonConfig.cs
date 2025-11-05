using Microsoft.EntityFrameworkCore;
using MovieBackend.Models;

public class PersonConfig
{
    
    public static void MakeConfig(ModelBuilder modelBuilder)
    {
        // Person
            modelBuilder.Entity<Person>(entity =>
             {
             entity.ToTable("person", "public");
                entity.HasKey(e => e.PersonId);
               entity.Property(e => e.PersonId).HasColumnName("person_id");
            //     entity.Property(e => e.Name).HasMaxLength(256).IsRequired();
            //     entity.Property(e => e.BirthYear).HasColumnType("char(4)");
            //     entity.Property(e => e.DeathYear).HasColumnType("char(4)");
         });
    }
} 