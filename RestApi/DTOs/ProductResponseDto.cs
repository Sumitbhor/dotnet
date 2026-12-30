namespace ProductAPI.DTOs;

public class ProductResponseDto
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public decimal Price { get; set; }

    public int Quantity { get; set; }
}