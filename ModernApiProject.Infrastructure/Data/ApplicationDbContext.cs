using Microsoft.EntityFrameworkCore;

namespace ModernApiProject.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Card> Cards { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Rent> Rents { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Video> Videos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Map entities to tables
            modelBuilder.Entity<Card>().ToTable("card");
            modelBuilder.Entity<Customer>().ToTable("customer");
            modelBuilder.Entity<Employee>().ToTable("employee");
            modelBuilder.Entity<Branch>().ToTable("branch");
            modelBuilder.Entity<Location>().ToTable("location");
            modelBuilder.Entity<Rent>().ToTable("rent");
            modelBuilder.Entity<Book>().ToTable("book");
            modelBuilder.Entity<Video>().ToTable("video");

            // Relationships
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.Card)
                .WithMany(ca => ca.Customers)
                .HasForeignKey(c => c.CardNumber);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Card)
                .WithMany(ca => ca.Employees)
                .HasForeignKey(e => e.CardNumber);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Branch)
                .WithMany(b => b.Employees)
                .HasForeignKey(e => e.BranchName);

            modelBuilder.Entity<Branch>()
                .HasOne(b => b.Location)
                .WithMany(l => l.Branches)
                .HasForeignKey(b => b.Address);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Location)
                .WithMany(l => l.Books)
                .HasForeignKey(b => b.Address);

            modelBuilder.Entity<Video>()
                .HasOne(v => v.Location)
                .WithMany(l => l.Videos)
                .HasForeignKey(v => v.Address);

            modelBuilder.Entity<Rent>()
                .HasOne(r => r.Card)
                .WithMany(ca => ca.Rents)
                .HasForeignKey(r => r.CardID);
        }
    }
}
