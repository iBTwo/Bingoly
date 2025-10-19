using Microsoft.EntityFrameworkCore;
using System.IO;

namespace Bingoly.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public ApplicationDbContext()
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Chỉ cấu hình khi chưa được config (cho migration)
            if (!optionsBuilder.IsConfigured)
            {
                string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string folderPath = Path.Combine(appDataPath, "Bingoly");
                string dbPath = Path.Combine(folderPath, "bingoly.db");
                Directory.CreateDirectory(folderPath);
                optionsBuilder.UseSqlite($"Data Source={dbPath};Password=Bingoly_SecureKey_2025!@#");
            }
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Vocabulary> Vocabularies { get; set; }
        public DbSet<DailyStudyRecord> DailyStudyRecords { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vocabulary>()
                .HasOne(v => v.Category)
                .WithMany(c => c.Vocabularies)
                .HasForeignKey(v => v.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        }

    }
}
