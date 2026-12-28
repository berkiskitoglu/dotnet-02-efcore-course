using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace UdemyEFCore.CodeFirst.DAL;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<ProductFeature> ProductFeatures { get; set; }
    //public DbSet<Student> Students { get; set; }
    //public DbSet<Teacher> Teachers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        Initializer.Build();
        optionsBuilder.LogTo(Console.WriteLine,LogLevel.Information).UseLazyLoadingProxies().UseSqlServer(Initializer.Configuration.GetConnectionString("SqlConnection"));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        #region DecimalValueSettings_FluentApi
        //modelBuilder.Entity<Product>().Property(x => x.Price).HasPrecision(18, 2);
        #endregion
        #region DatabaseGenerated_FluentApi
        //modelBuilder.Entity<Product>().Property(x => x.PriceKdv).HasComputedColumnSql("[Price]*[Kdv]");

        // identity
        //modelBuilder.Entity<Product>().Property(x => x.PriceKdv).ValueGeneratedOnAdd();

        // computed
        //modelBuilder.Entity<Product>().Property(x => x.PriceKdv).ValueGeneratedOnAddOrUpdate();

        // none
        //modelBuilder.Entity<Product>().Property(x => x.Id).ValueGeneratedNever();
        #endregion
        #region DeleteBehaviours_Default_Cascade
        //modelBuilder
        //    .Entity<Category>()
        //    .HasMany(x => x.Products)
        //    .WithOne(x => x.Category)
        //    .HasForeignKey(x => x.CategoryId)
        //    .OnDelete(DeleteBehavior.Cascade);
        #endregion
        #region DeleteBehaviours_Restrict
        // Restrict'te ilişikili bir tabloda bir değer silinirken ilişkili tabloda ilgili değerler var ise silme yapmaya izin vermez.
        //modelBuilder
        //    .Entity<Category>()
        //    .HasMany(x => x.Products)
        //    .WithOne(x => x.Category)
        //    .HasForeignKey(x => x.CategoryId)
        //    .OnDelete(DeleteBehavior.Restrict);
        #endregion
        #region DeleteBehaviours_NoAction

        // NoAction EF Core'a veri tabanındaki silme işlemleriyle sen ilgilenmeyeceksin ben veri tabanından manuel müdahale etmemizi sağlar.

        //modelBuilder
        //    .Entity<Category>()
        //    .HasMany(x => x.Products)
        //    .WithOne(x => x.Category)
        //    .HasForeignKey(x => x.CategoryId)
        //    .OnDelete(DeleteBehavior.NoAction);

        #endregion
        #region DeleteBehaviours_SetNull

        // SetNull ' da dikkat edilecek kısım foreign key'in bulunduğu kısımda ilgili veri tipinin nullable olması gerekir.
        // Bir silme işleminde sergilediği davranış ilgili ilişkili yapının ilişkili sütun ya da sütunlarını null olarak tanımlar hepsini.

        //modelBuilder
        //    .Entity<Category>()
        //    .HasMany(x => x.Products)
        //    .WithOne(x => x.Category)
        //    .HasForeignKey(x => x.CategoryId)
        //    .OnDelete(DeleteBehavior.SetNull);

        #endregion

        #region One_To_One_Fluent_Api
        //modelBuilder
        //    .Entity<Product>()
        //    .HasOne(x => x.ProductFeature)
        //    .WithOne(x => x.Product)
        //    .HasForeignKey<ProductFeature>(x => x.ProductRef_Id);
        #endregion
        #region One_To_One_Best_Practice_Fluent_Api
        //modelBuilder
        //    .Entity<Product>()
        //    .HasOne(x => x.ProductFeature)
        //    .WithOne(x => x.Product)
        //    .HasForeignKey<ProductFeature>(x => x.Id);
        #endregion
        #region One_To_Many_Fluent_Api
        //modelBuilder.Entity<Category>()
        //    .HasMany(x => x.Products)
        //    .WithOne(x => x.Category)
        //    .HasForeignKey(x => x.CategoryId);
        #endregion
        #region Many_To_Many_Fluent_Api
        // many to many
        //modelBuilder.Entity<Student>()
        //    .HasMany(x => x.Teachers)
        //    .WithMany(x => x.Students)
        //    .UsingEntity<Dictionary<string, object>>(
        //    "StudentTeacherManyToMany",
        //    x =>
        //    x.HasOne<Teacher>()
        //    .WithMany()
        //    .HasForeignKey("Teacher_Id")
        //    .HasConstraintName("FK__TeacherId"),
        //    x =>
        //    x.HasOne<Student>()
        //    .WithMany()
        //    .HasForeignKey("Student_Id")
        //    .HasConstraintName("FK__StudentId"));
        #endregion


        base.OnModelCreating(modelBuilder);
    }


}