using Microsoft.EntityFrameworkCore;
using UdemyEFCore.CodeFirst;
using UdemyEFCore.CodeFirst.DAL;

Initializer.Build();

await using var context = new AppDbContext();

var product = await context.Products.SingleAsync(x => x.Id == 100);

//var product = context.Products.First();
//product.Name = "Kalem 1";
//product.Price = 1000;
//context.Update(product);


//var products = await context.Products.AsNoTracking().ToListAsync();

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


//context.Products.Add(new(){ Name = "Kalem 1", Price = 300, Stock = 150 , Barcode = 111});
//context.Products.Add(new() { Name = "Kalem 1", Price = 300, Stock = 150 , Barcode = 222});
//context.Products.Add(new() { Name = "Kalem 1", Price = 300, Stock = 150 , Barcode = 333});


// Birden fazla context nesnesi olduğunda contextId ile biribrinden ayırt edebiliriz.
// ContextId ile hangi context nesnesi ile işlem yapıldığını anlayabiliriz.

//Console.WriteLine($"Context Id: {context.ContextId}");

context.SaveChanges();