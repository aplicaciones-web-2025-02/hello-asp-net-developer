namespace API.DTO;

public class ProductResponse
{
    public int Id { get; init; }
    public String Name { get; init; }
    public Double Price { get; init; }
    public Double Stock { get; init; }

    public ProductResponse(int id, String name, Double price, Double stock)
    {
        Id = id;
        Name = name;
        Price = price;
        Stock = stock;

    }
    
}