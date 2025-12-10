using InvestorFunding_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace InvestorFunding_Project.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Investor> Investors => Set<Investor>();
    public DbSet<Deal> Deals => Set<Deal>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Pitch> Pitches => Set<Pitch>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<AppUser>().HasIndex(u => u.Email).IsUnique();
    }
}

