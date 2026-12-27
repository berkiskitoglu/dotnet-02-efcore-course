using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.AccessControl;

namespace UdemyEFCore.CodeFirst.DAL;

public class ProductFeature
{
    [ForeignKey("Product")]
    public int Id { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int Barcode { get; set; }
    public Product Product { get; set; }
}