using Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class TaxContext : DbContext
    {
        public virtual DbSet<TaxBand> TaxBands { get; set; }

        public string DbPath { get; }

        public TaxContext()
        {
            var folder = Environment.SpecialFolder.LocalApplicationData;
            var path = Environment.GetFolderPath(folder);
            DbPath = System.IO.Path.Join(path, "tax.db");
        }

        // The following configures EF to create a Sqlite database file in the
        // special "local" folder for your platform.
        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite($"Data Source={DbPath}");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaxBand>().ToTable("TaxBands");
        }
    }
}
