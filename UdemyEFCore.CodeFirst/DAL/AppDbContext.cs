using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace UdemyEFCore.CodeFirst.DAL;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        Initializer.Build();
        optionsBuilder.UseSqlServer(Initializer.Configuration.GetConnectionString("SqlConnection"));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //modelBuilder.Entity<Product>().ToTable("ProductTb", "productstb");
        modelBuilder.Entity<Product>().HasKey(x => x.Id);
        modelBuilder.Entity<Product>().Property(x => x.Name).IsRequired().HasMaxLength(100).IsFixedLength();
        base.OnModelCreating(modelBuilder);
    }

    //public override int SaveChanges()
    //{
    //     ChangeTracker.Entries().ToList().ForEach(entry =>
    //    {
    //        if (entry is { State: EntityState.Added, Entity: Product product })
    //        {
    //            product.CreatedDate = DateTime.Now;
    //        }
    //    });


    //    return base.SaveChanges();
    //}
}