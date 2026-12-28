using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Xml.Linq;
using UdemyEFCore.CodeFirst;
using UdemyEFCore.CodeFirst.DAL;

Initializer.Build();

await using var context = new AppDbContext();


#region DbContextState

//products.ForEach(p =>
//{
//    var state = context.Entry(p).State;
//    Console.WriteLine($"{p.Id} , {p.Name} , {p.Price} , {p.Stock} ,state : {state}");
//});


//var newProduct = new Product
//{
//    Name = "Kalem 200",
//    Price = 200,
//    Stock = 100,
//    Barcode = 333
//};

//Console.WriteLine($"First State: {context.Entry(newProduct).State}");

//await context.Products.AddAsync(newProduct);

//Console.WriteLine($"Second State: {context.Entry(newProduct).State}");

//await context.SaveChangesAsync();

//Console.WriteLine($"Third State: {context.Entry(newProduct).State}");

//var product = await context.Products.FirstAsync();
//context.Entry(product).State = EntityState.Detached;
//Console.WriteLine($"First State: {context.Entry(product).State}");
//product.Name = "Kalem 2000";
////context.Remove(product);
//context.Entry(product).State = EntityState.Deleted;
//product.Price = 1000;
//Console.WriteLine($"Second State: {context.Entry(product).State}");
//await context.SaveChangesAsync();
//Console.WriteLine($"Third State: {context.Entry(product).State}");

#endregion
#region ContextId
// Birden fazla context nesnesi olduğunda contextId ile biribrinden ayırt edebiliriz.
// ContextId ile hangi context nesnesi ile işlem yapıldığını anlayabiliriz.
//Console.WriteLine($"Context Id: {context.ContextId}");
#endregion
#region One_To_Many_Add_Data
//var category = context.Categories.First(x => x.Name == "Defterler");
//var products = new Product() { Name = "Defter1", Price = 100, Stock = 200, Barcode = 123, CategoryId = category.Id };
//category.Products.Add(new() { Name = "Defter1", Price = 100, Stock = 200, Barcode = 123 });
//category.Products.Add(new() { Name = "Defter2", Price = 100, Stock = 200, Barcode = 123 });
//context.Add(category);
//context.SaveChanges();
#endregion
#region One_To_One_Add_Data
// Product => Parent
// ProductFeature => Child

//var category = context.Categories.First(x => x.Name == "Silgiler");
//var product = 
//    new Product
//    {
//        Name = "Silgi10",
//        Price = 200,
//        Stock = 300,
//        Barcode = 123,
//        Category = category,
//        ProductFeature = new() { Height = 100, Width = 200 }
//    };

//var productFeature = new ProductFeature() { Height = 100, Width = 200, Product = product };
//context.ProductFeatures.Add(productFeature);

/*

public Product Product { get; set; } bu bir navigation property'dir.
DDD(Domain Driven Design) gibi bir senaryomuz varsa bunu kullanmayız.
Bu bizim child => parent'a data eklememizi engeller. Sadece parent üzerinden data ekleyebiliriz.

Bunu kullanmadığımız durumlarda Lazy Loading , Eager Loading kullanamayız örenek ProductFeaturelar üzerinden productlara ulaşamayız.

 */
#endregion
#region Many_To_Many_Add_Data
//var student = new Student() { Name = "Ahmet", Age = 23 };
//student.Teachers.AddRange(new List<Teacher>()
//{ 
//    new() { Name = "Ahmet Öğretmen"},
//    new() { Name = "Mehmet Öğretmen"}
//});
//context.Add(student);

//var teacher = new Teacher()
//{
//    Name = "Hasan Öğretmen",
//    Students = new List<Student>()
//    {
//        new Student(){ Name = "Hasan1",Age=22},
//        new Student(){ Name = "Hasan2",Age=22}
//    }
//};
//context.Add(teacher);

//var teacher = context.Teachers.First(x => x.Name == "Hasan Öğretmen");

//teacher.Students.AddRange(new List<Student> 
//{ 
//    new() { Name = "Hasan100", Age = 20 }, 
//    new() { Name = "Hasan200", Age = 30 }
//});
#endregion
#region DeleteBehaviours
//var category = context.Categories.First();
//context.Remove(category);
//context.SaveChanges();
//Console.WriteLine("İşlem Biti");

//var category = new Category()
//{
//    Name = "Kalemler",
//    Products = new List<Product>()
//    {
//         new(){ Name = "Kalem 1", Price = 100, Barcode = 123},
//         new(){ Name = "Kalem 2", Price = 200, Barcode = 231},
//         new(){ Name = "Kalem 3", Price = 300, Barcode = 311}
//    }
//};
//context.Add(category);
//context.SaveChanges();
//Console.WriteLine("Kaydedildi");
#endregion
#region EagerLoading
//var category = new Category() { Name = "Kalemler" };
//category.Products.Add(
//    new() { 
//        Name = "Kalem 1", 
//        Price = 100, 
//        Stock = 100, 
//        Barcode = 123, 
//        ProductFeature=new() { Color = "Red", Height = 100, Width = 200 } 
//    });

//category.Products.Add(
//    new()
//    {
//        Name = "Kalem 2",
//        Price = 100,
//        Stock = 100,
//        Barcode = 123,
//        ProductFeature = new() { Color = "Blue", Height = 100, Width = 200 }
//    });

//await context.AddAsync(category);
//await context.SaveChangesAsync();

//var categoryWithProducts = context.Categories.Include(x=>x.Products).ThenInclude(x=>x.ProductFeature).First();

//categoryWithProducts.Products.ForEach(product =>
//{
//    Console.WriteLine($"{categoryWithProducts.Name} {product.Name} {product.ProductFeature.Width}");
//});
#endregion
#region ExplicitLoading

/*
    Explicit Loading şimdi ihtiyacımız olmayan ama ileride ihtiyacımız olabilecek verileri yüklemek için kullanılır.

    Örnek :

            var category =  context.Categories.First()
            //
            //
            //
            if(true)
                {
                    ***---  var Products = context.Products.Where(x=>x.CategoryId == category.Id) ----*** YAPMA ***

                    context.Entry(category).Collection(x=>x.Products).Load();

                    category.Products.ForEach(x=>
                                   Console.WriteLine(x.Name)
                            )
                    }



      ** Collection => 1-n n-1 ilişkilerde kullanılır.
      ** References => 1-1 ilişkilerde kullanılır.
 */

#endregion
#region LazyLoading
/*

    Lazy loading'te 2 sorgu atılır bunu debug modda göremiyoruz sanki tek sorguda gelmiş gibi gözükür.
    Foreach döngülerinde diakkat etmek lazım ilgili navigation ppropertyden erişim sağlarken her seferinde veri tabanına sorgu atar
    bu yüzden performans açısından olumsuz etkiler. (N + 1) problemine sebep olur.
 */
var category = await context.Categories.FirstAsync();
Console.WriteLine("Kategori Çekildi");
var products = category.Products;
Console.WriteLine("İşlem Bitti");
#endregion