using Microsoft.EntityFrameworkCore;
using UdemyEFCore.DataBaseFirstByScaffold.Models;

using (var context = new UdemyEFCoreDatabaseFirstDbContext())
{
    var products = await context.Products.ToListAsync();

    products.ForEach(p =>
    {
        Console.WriteLine($"{p.Id} , {p.Name} , {p.Price} , {p.Stock}");
    });
}