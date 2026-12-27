using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UdemyEFCore.CodeFirst.DAL;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Kdv { get; set; }
    public int Stock { get; set; }
    public int Barcode { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public decimal PriceKdv { get; set; }

    #region DatabaseGenerated

    /*
        Computed : EF Core add ve update işlemlerinde bu alanı sorgulara dahil etmez.

        Identity : EF Core sadece update işlemlerinde bu alanı dahil etmez

        None : Veritabanı tarafından otmatik değer üretmeyi kapatır.
     */


    //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    //public DateTime CreatedDate { get; set; } = DateTime.Now;

    //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    //public DateTime LastAccessDate { get; set; }

    #endregion

    //public int CategoryId { get; set; }
    //public Category Category { get; set; }
    //public ProductFeature ProductFeature { get; set; }
}