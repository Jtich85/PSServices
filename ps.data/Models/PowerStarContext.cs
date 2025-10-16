using Microsoft.EntityFrameworkCore;

namespace ps.data.Models
{
    /// <summary>
    /// Class context
    /// This class represents the structure of database
    /// </summary>
    public class PowerStarContext : DbContext
    {
        public PowerStarContext(DbContextOptions<PowerStarContext> options) : base(options) { }    
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Result> Results { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                        .HasIndex(p => p.IsActive)
                        .HasDatabaseName("IX_Products_IsActive");

            DateTime seedDate = new DateTime(2025, 10, 15, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<Result>().HasData(
                new Result { ResultId = 1, Name = "Ana", Score = "80", IsActive = true, CreatedAt = seedDate, UpdatedAt = null },
                new Result { ResultId = 2, Name = "Luis", Score = "70", IsActive = true, CreatedAt = seedDate, UpdatedAt = null },
                new Result { ResultId = 3, Name = "Karla", Score = "50", IsActive = true, CreatedAt = seedDate, UpdatedAt = null },
                new Result { ResultId = 4, Name = "Pedro", Score = "45", IsActive = true, CreatedAt = seedDate, UpdatedAt = null },
                new Result { ResultId = 5, Name = "Martha", Score = "30", IsActive = true, CreatedAt = seedDate, UpdatedAt = null },
                new Result { ResultId = 6, Name = "Leo", Score = "25", IsActive = true, CreatedAt = seedDate, UpdatedAt = null },
                new Result { ResultId = 7, Name = "Laura", Score = "20", IsActive = true, CreatedAt = seedDate, UpdatedAt = null },
                new Result { ResultId = 8, Name = "Sofía", Score = "10", IsActive = true, CreatedAt = seedDate, UpdatedAt = null },
                new Result { ResultId = 9, Name = "Pablo", Score = "100", IsActive = true, CreatedAt = seedDate, UpdatedAt = null },
                new Result { ResultId = 10, Name = "Tania", Score = "95", IsActive = true, CreatedAt = seedDate, UpdatedAt = null }
            );
        }
    }
}
