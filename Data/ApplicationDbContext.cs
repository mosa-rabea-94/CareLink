using CareLink.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CareLink.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets
    public DbSet<Gender> Genders { get; set; }
    public DbSet<CustomerType> CustomerTypes { get; set; }
    public DbSet<CategoryType> CategoryTypes { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<CustomerCategoryLink> CustomerCategoryLinks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed data for lookup tables
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Genders
        modelBuilder.Entity<Gender>().HasData(
            new Gender { Id = 1, Name = "Male" },
            new Gender { Id = 2, Name = "Female" },
            new Gender { Id = 3, Name = "Other" }
        );

        // Seed CustomerTypes
        modelBuilder.Entity<CustomerType>().HasData(
            new CustomerType { Id = 1, Name = "Individual" },
            new CustomerType { Id = 2, Name = "Corporate" },
            new CustomerType { Id = 3, Name = "VIP" },
            new CustomerType { Id = 4, Name = "Regular" }
        );

        // Seed CategoryTypes
        modelBuilder.Entity<CategoryType>().HasData(
            new CategoryType { Id = 1, Name = "Healthcare" },
            new CategoryType { Id = 2, Name = "Wellness" },
            new CategoryType { Id = 3, Name = "Emergency" },
            new CategoryType { Id = 4, Name = "Support" }
        );

        // Seed Categories
        modelBuilder.Entity<Category>().HasData(
            // Healthcare categories
            new Category { Id = 1, Name = "Primary Care", CategoryTypeId = 1 },
            new Category { Id = 2, Name = "Specialist Care", CategoryTypeId = 1 },
            new Category { Id = 3, Name = "Mental Health", CategoryTypeId = 1 },

            // Wellness categories
            new Category { Id = 4, Name = "Nutrition", CategoryTypeId = 2 },
            new Category { Id = 5, Name = "Fitness", CategoryTypeId = 2 },
            new Category { Id = 6, Name = "Preventive Care", CategoryTypeId = 2 },

            // Emergency categories
            new Category { Id = 7, Name = "24/7 Hotline", CategoryTypeId = 3 },
            new Category { Id = 8, Name = "Emergency Response", CategoryTypeId = 3 },

            // Support categories
            new Category { Id = 9, Name = "Home Care", CategoryTypeId = 4 },
            new Category { Id = 10, Name = "Transportation", CategoryTypeId = 4 },
            new Category { Id = 11, Name = "Medical Equipment", CategoryTypeId = 4 }
        );
    }
}
