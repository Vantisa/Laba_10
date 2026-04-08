using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace WpfApp1
{
    public class AppDbContext : DbContext
    {
        private static AppDbContext _instance;
        private static readonly object _lock = new object();

        public DbSet<Worker> Workers { get; set; }
        public AppDbContext() : base("name=DefaultConnection")
        {
        }

        public static AppDbContext GetContext()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new AppDbContext();
                        _instance.Database.CreateIfNotExists();
                    }
                }
            }
            return _instance;
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Worker>().ToTable("Workers");
            modelBuilder.Entity<Worker>().HasKey(w => w.Id);
            modelBuilder.Entity<Worker>().Property(w => w.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<Worker>().Property(w => w.FirstName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Worker>().Property(w => w.LastName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Worker>().Property(w => w.Email).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Worker>().Property(w => w.PhoneNumber).IsRequired().HasMaxLength(20);
            modelBuilder.Entity<Worker>().Property(w => w.Position).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Worker>().Property(w => w.Department).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Worker>().Property(w => w.Salary).HasPrecision(18, 2);
        }
    }
}