using Spectre.Console;  
/* NOTE: a products Sku identifies it, so this version makes Sku init-only. The other values may change when a user
 updates a product. The required modifier makes callers provide the essential string values when creating an object*/
public sealed class Product
{
    public required string Name { get; set; }
    public required string Sku { get; init; }
    public decimal Price { get; set; }
    public required string Department { get; set; }
    public int StockQuantity { get; set; }


    // the getter exposes the set so the application can call Add and Remocve omitting a setter
    // prevents code from replacing it with a differently configured set. 
    /* Optionally seed tags inside the existing Product object initailizers. Because Tags is a get
     only collection, this nested collcetion initilailizer adds values to the HashSet rather than replacing it.
    new Product
    {
        Name = "Wireless Mouse",
        Sku = "ELE-001",
        Price = 29.99m,
        Department = "Electronics",
        StockQuantity = 12,
        Tags = { "wireless", "computer", "accessory" }
    }*/
    public HashSet<string> Tags { get; } = new(StringComparer.OrdinalIgnoreCase); 
}