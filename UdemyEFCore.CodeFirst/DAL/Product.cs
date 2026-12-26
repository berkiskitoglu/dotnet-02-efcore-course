using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UdemyEFCore.CodeFirst.DAL;


[Table("ProductTb",Schema="products")]
public class Product
{
    //[Column(Order = 1)]
    //[Key]
    public int Id { get; set; }

    //[Required]
    //[Column("ProductName", TypeName = "nvarchar(100)", Order = 2)]
    //[StringLength(100,MinimumLength = 100)]

    public string? Name { get; set; }

    //[Column("Price2",Order = 3)]
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int Barcode { get; set; }
    public DateTime? CreatedDate { get; set; }

}