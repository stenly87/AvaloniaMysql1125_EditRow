namespace Avalonia1125_mysql_edit_something.Models;

public class Product : BaseModel
{
    public decimal Price { get; set; }
    public int ProductId { get; set; }
    public int SupplierId { get; set; }
    public int CategoryId { get; set; }
    public int Count { get; set; }
    public byte[] Image { get; set; }
}