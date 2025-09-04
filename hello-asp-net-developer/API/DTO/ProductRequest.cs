namespace API.DTO;

/*public record Product
{
    public Product()
    {
        Name = string.Empty;
        Price = 0;
    }
    public Product(string name, string price)
    {
        Name = string.Empty;
        Price = 0;
    }
    public String Name { get; init; }
    public Decimal Price { get; init; }
};*/

public record ProductRequest(String Name, Int32 Price, Int32 Stock);