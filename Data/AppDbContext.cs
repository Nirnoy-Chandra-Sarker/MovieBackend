using Microsoft.EntityFrameworkCore;
using MovieBackend.Models;

namespace MovieBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSets for all tables
      //   public DbSet<User> Users { get; set; }
         public DbSet<Person> Persons { get; set; }
      //   public DbSet<Profession> Professions { get; set; }
      //   public DbSet<PersonProfession> PersonProfessions { get; set; }
      //   public DbSet<PersonBookmark> PersonBookmarks { get; set; }
      //   public DbSet<PersonNotableTitle> PersonNotableTitles { get; set; }
      //   public DbSet<PersonTitlesRating> PersonTitlesRatings { get; set; }
      //   public DbSet<NameRatings> NameRatings { get; set; }

        public DbSet<Title> Titles { get; set; }
      //   public DbSet<TitleType> TitleTypes { get; set; }
      //   public DbSet<TitleAka> TitleAkas { get; set; }
      //   public DbSet<TitleBookmark> TitleBookmarks { get; set; }
      //   public DbSet<TitleContext> TitleContexts { get; set; }
      //   public DbSet<TitleDirector> TitleDirectors { get; set; }
      //   public DbSet<TitleWriter> TitleWriters { get; set; }
      //   public DbSet<TitleGenre> TitleGenres { get; set; }
      //   public DbSet<TitleRating> TitleRatings { get; set; }

      //   public DbSet<Genre> Genres { get; set; }
      //   public DbSet<Context> Contexts { get; set; }
      //   public DbSet<Episode> Episodes { get; set; }
      //   public DbSet<Casting> Castings { get; set; }
      //   public DbSet<Wi> Wis { get; set; }

      //   public DbSet<RatingHistory> RatingHistories { get; set; }
      //   public DbSet<SearchHistory> SearchHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
                  base.OnModelCreating(modelBuilder);

                  TitleConfig.MakeConfig(modelBuilder);
                  PersonConfig.MakeConfig(modelBuilder);
                  UserConfig.MakeConfig(modelBuilder);

            // User

            // modelBuilder.Entity<User>(entity =>
            // {
            //     entity.ToTable("user", "public");
            //     entity.HasKey(e => e.Username);
            //     entity.Property(e => e.Username).HasMaxLength(255).IsRequired();
            //     entity.Property(e => e.Password).HasMaxLength(255);
            //     entity.Property(e => e.FirstName).HasMaxLength(255);
            //     entity.Property(e => e.LastName).HasMaxLength(255);
            //     entity.Property(e => e.Email).HasMaxLength(255);
            // });

            // Person
            // modelBuilder.Entity<Person>(entity =>
            // {
            //     entity.ToTable("person", "public");
            //     entity.HasKey(e => e.PersonId);
            //     entity.Property(e => e.PersonId).HasColumnType("char(10)").IsRequired();
            //     entity.Property(e => e.Name).HasMaxLength(256).IsRequired();
            //     entity.Property(e => e.BirthYear).HasColumnType("char(4)");
            //     entity.Property(e => e.DeathYear).HasColumnType("char(4)");
            // });

            
            // Profession
            // modelBuilder.Entity<Profession>(entity =>
            // {
            //     entity.ToTable("profession", "public");
            //     entity.HasKey(e => e.ProfessionId);
            //     entity.Property(e => e.ProfessionId).HasMaxLength(256).IsRequired();
            // });

            // PersonProfession (junction)
            // modelBuilder.Entity<PersonProfession>(entity =>
            // {
            //     entity.ToTable("person_profession", "public");
            //     entity.HasKey(e => new { e.PersonId, e.ProfessionId });
            //     entity.HasOne(pp => pp.Person)
            //           .WithMany(p => p.PersonProfessions)
            //           .HasForeignKey(pp => pp.PersonId)
            //           .OnDelete(DeleteBehavior.NoAction);
            //     entity.HasOne(pp => pp.Profession)
            //           .WithMany(pr => pr.PersonProfessions)
            //           .HasForeignKey(pp => pp.ProfessionId)
            //           .OnDelete(DeleteBehavior.NoAction);
            // });

            // PersonBookmark
            // modelBuilder.Entity<PersonBookmark>(entity =>
            // {
            //     entity.ToTable("person_bookmark", "public");
            //     entity.HasKey(e => new { e.Username, e.PersonId });
            //     entity.HasOne(pb => pb.User)
            //           .WithMany(u => u.PersonBookmarks)
            //           .HasForeignKey(pb => pb.Username)
            //           .OnDelete(DeleteBehavior.Cascade);
            //     entity.HasOne(pb => pb.Person)
            //           .WithMany(p => p.PersonBookmarks)
            //           .HasForeignKey(pb => pb.PersonId)
            //           .OnDelete(DeleteBehavior.Cascade);
            // });

            // PersonNotableTitle
            // modelBuilder.Entity<PersonNotableTitle>(entity =>
            // {
            //     entity.ToTable("person_notable_title", "public");
            //     entity.HasKey(e => new { e.PersonId, e.TitleId });
            //     entity.HasOne(pnt => pnt.Person)
            //           .WithMany(p => p.PersonNotableTitles)
            //           .HasForeignKey(pnt => pnt.PersonId)
            //           .OnDelete(DeleteBehavior.NoAction);
            //     entity.HasOne(pnt => pnt.Title)
            //           .WithMany(t => t.PersonNotableTitles)
            //           .HasForeignKey(pnt => pnt.TitleId)
            //           .OnDelete(DeleteBehavior.NoAction);
            // });

            // PersonTitlesRating
            // modelBuilder.Entity<PersonTitlesRating>(entity =>
            // {
            //     entity.ToTable("person_titles_rating", "public");
            //     entity.HasKey(e => e.PersonId);
            //     entity.HasOne(ptr => ptr.Person)
            //           .WithOne(p => p.PersonTitlesRating)
            //           .HasForeignKey<PersonTitlesRating>(ptr => ptr.PersonId)
            //           .OnDelete(DeleteBehavior.NoAction);
            // });

            // NameRatings
            // modelBuilder.Entity<NameRatings>(entity =>
            // {
            //     entity.ToTable("name_ratings", "public");
            //     entity.HasKey(e => e.PersonId);
            //     entity.HasOne(nr => nr.Person)
            //           .WithOne(p => p.NameRatings)
            //           .HasForeignKey<NameRatings>(nr => nr.PersonId)
            //           .OnDelete(DeleteBehavior.NoAction);
            // });

            

            // TitleType
            //  modelBuilder.Entity<TitleType>(entity =>
            //  {
            // //     entity.ToTable("title_type", "public");
            //      entity.HasKey(tt => tt.TitleTypeId);
            // //     entity.Property(tt => tt.TitleTypeId).HasMaxLength(20).IsRequired();
            //  });

            // TitleAka
            // modelBuilder.Entity<TitleAka>(entity =>
            // {
            //     entity.ToTable("title_aka", "public");
            //     entity.HasKey(e => new { e.TitleId, e.Ordering });
            //     entity.HasOne(ta => ta.TitleNavigation)
            //           .WithMany(t => t.TitleAkas)
            //           .HasForeignKey(ta => ta.TitleId)
            //           .OnDelete(DeleteBehavior.NoAction);
            // });

            // TitleBookmark
            // modelBuilder.Entity<TitleBookmark>(entity =>
            // {
            //     entity.ToTable("title_bookmark", "public");
            //     entity.HasKey(e => new { e.Username, e.TitleId });
            //     entity.HasOne(tb => tb.User)
            //           .WithMany(u => u.TitleBookmarks)
            //           .HasForeignKey(tb => tb.Username)
            //           .OnDelete(DeleteBehavior.Cascade);
            //     entity.HasOne(tb => tb.Title)
            //           .WithMany(t => t.TitleBookmarks)
            //           .HasForeignKey(tb => tb.TitleId)
            //           .OnDelete(DeleteBehavior.Cascade);
            // });

            // // TitleContext
            // modelBuilder.Entity<TitleContext>(entity =>
            // {
            //     entity.ToTable("title_context", "public");
            //     entity.HasKey(e => new { e.TitleId, e.ContextId });
            //     entity.HasOne(tc => tc.Title)
            //           .WithMany(t => t.TitleContexts)
            //           .HasForeignKey(tc => tc.TitleId)
            //           .OnDelete(DeleteBehavior.NoAction);
            //     entity.HasOne(tc => tc.Context)
            //           .WithMany(c => c.TitleContexts)
            //           .HasForeignKey(tc => tc.ContextId)
            //           .OnDelete(DeleteBehavior.NoAction);
            // });

            // // TitleDirector
            // modelBuilder.Entity<TitleDirector>(entity =>
            // {
            //     entity.ToTable("title_director", "public");
            //     entity.HasKey(e => new { e.TitleId, e.PersonId });
            //     entity.HasOne(td => td.Title)
            //           .WithMany(t => t.TitleDirectors)
            //           .HasForeignKey(td => td.TitleId)
            //           .OnDelete(DeleteBehavior.NoAction);
            //     entity.HasOne(td => td.Person)
            //           .WithMany(p => p.TitleDirectors)
            //           .HasForeignKey(td => td.PersonId)
            //           .OnDelete(DeleteBehavior.NoAction);
            // });

            // // TitleWriter
            // modelBuilder.Entity<TitleWriter>(entity =>
            // {
            //     entity.ToTable("title_writer", "public");
            //     entity.HasKey(e => new { e.TitleId, e.PersonId });
            //     entity.HasOne(tw => tw.Title)
            //           .WithMany(t => t.TitleWriters)
            //           .HasForeignKey(tw => tw.TitleId)
            //           .OnDelete(DeleteBehavior.NoAction);
            //     entity.HasOne(tw => tw.Person)
            //           .WithMany(p => p.TitleWriters)
            //           .HasForeignKey(tw => tw.PersonId)
            //           .OnDelete(DeleteBehavior.NoAction);
            // });

            // // TitleGenre
            // modelBuilder.Entity<TitleGenre>(entity =>
            // {
            //     entity.ToTable("title_genre", "public");
            //     entity.HasKey(e => new { e.TitleId, e.GenreId });
            //     entity.HasOne(tg => tg.Title)
            //           .WithMany(t => t.TitleGenres)
            //           .HasForeignKey(tg => tg.TitleId)
            //           .OnDelete(DeleteBehavior.NoAction);
            //     entity.HasOne(tg => tg.Genre)
            //           .WithMany(g => g.TitleGenres)
            //           .HasForeignKey(tg => tg.GenreId)
            //           .OnDelete(DeleteBehavior.NoAction);
            // });

            // // TitleRating
            // modelBuilder.Entity<TitleRating>(entity =>
            // {
            //     entity.ToTable("title_rating", "public");
            //     entity.HasKey(e => e.TitleId);
            //     entity.HasOne(tr => tr.Title)
            //           .WithOne(t => t.TitleRating)
            //           .HasForeignKey<TitleRating>(tr => tr.TitleId)
            //           .OnDelete(DeleteBehavior.NoAction);
            // });

            // // Genre
            // modelBuilder.Entity<Genre>(entity =>
            // {
            //     entity.ToTable("genre", "public");
            //     entity.HasKey(g => g.GenreId);
            //     entity.Property(g => g.GenreId).HasMaxLength(256).IsRequired();
            // });

            // // Context
            // modelBuilder.Entity<Context>(entity =>
            // {
            //     entity.ToTable("context", "public");
            //     entity.HasKey(c => c.ContextId);
            //     entity.Property(c => c.ContextId).HasMaxLength(256).IsRequired();
            // });

            // // Episode
            // modelBuilder.Entity<Episode>(entity =>
            // {
            //     entity.ToTable("episode", "public");
            //     entity.HasKey(e => e.TitleIdEpisode);
            //     entity.HasOne(e => e.TitleEpisode)
            //           .WithOne(t => t.Episode)
            //           .HasForeignKey<Episode>(e => e.TitleIdEpisode)
            //           .OnDelete(DeleteBehavior.NoAction);
            //     entity.HasOne(e => e.TitleParent)
            //           .WithMany(t => t.Episodes)
            //           .HasForeignKey(e => e.TitleIdParent)
            //           .OnDelete(DeleteBehavior.NoAction);
            // });

            // // Casting
            // modelBuilder.Entity<Casting>(entity =>
            // {
            //     entity.ToTable("casting", "public");
            //     entity.HasKey(e => new { e.TitleId, e.Ordering, e.PersonId });
            //     entity.HasOne(c => c.Title)
            //           .WithMany(t => t.Castings)
            //           .HasForeignKey(c => c.TitleId)
            //           .OnDelete(DeleteBehavior.NoAction);
            //     entity.HasOne(c => c.Person)
            //           .WithMany(p => p.Castings)
            //           .HasForeignKey(c => c.PersonId)
            //           .OnDelete(DeleteBehavior.NoAction);
            //     entity.HasOne(c => c.Profession)
            //           .WithMany(pr => pr.Castings)
            //           .HasForeignKey(c => c.Category)
            //           .OnDelete(DeleteBehavior.NoAction);
            // });

            // // Wi
            // modelBuilder.Entity<Wi>(entity =>
            // {
            //     entity.ToTable("wi", "public");
            //     entity.HasKey(e => new { e.TitleId, e.Word, e.Field });
            //     entity.HasOne(w => w.Title)
            //           .WithMany(t => t.Words)
            //           .HasForeignKey(w => w.TitleId)
            //           .OnDelete(DeleteBehavior.NoAction);
            // });

            // // RatingHistory
            // modelBuilder.Entity<RatingHistory>(entity =>
            // {
            //     entity.ToTable("rating_history", "public");
            //     entity.HasKey(e => e.RatingId);
            //     entity.HasOne(rh => rh.User)
            //           .WithMany(u => u.RatingHistories)
            //           .HasForeignKey(rh => rh.Username)
            //           .OnDelete(DeleteBehavior.NoAction);
            //     entity.HasOne(rh => rh.Title)
            //           .WithMany(t => t.RatingHistories)
            //           .HasForeignKey(rh => rh.TitleId)
            //           .OnDelete(DeleteBehavior.Cascade);
            // });

            // // SearchHistory
            // modelBuilder.Entity<SearchHistory>(entity =>
            // {
            //     entity.ToTable("search_history", "public");
            //     entity.HasKey(e => e.SearchId);
            //     entity.HasOne(sh => sh.User)
            //           .WithMany(u => u.SearchHistories)
            //           .HasForeignKey(sh => sh.Username)
            //           .OnDelete(DeleteBehavior.Cascade);
            // });
        }
    }
}
