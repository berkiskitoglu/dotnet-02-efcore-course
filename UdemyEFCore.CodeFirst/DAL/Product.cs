using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UdemyEFCore.CodeFirst.DAL;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }

    [Precision(18,2)]
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int Barcode { get; set; }
    public int CategoryId { get; set; }
    public virtual Category Category { get; set; }
    public virtual ProductFeature ProductFeature { get; set; }

    #region DatabaseGenerated

    /*
        Computed : EF Core add ve update işlemlerinde bu alanı sorgulara dahil etmez.

        Identity : EF Core sadece update işlemlerinde bu alanı dahil etmez

        None : Veritabanı tarafından otmatik değer üretmeyi kapatır.

       [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
       public decimal PriceKdv { get; set; }
     */


    //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    //public DateTime CreatedDate { get; set; } = DateTime.Now;

    //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    //public DateTime LastAccessDate { get; set; }

    #endregion


}