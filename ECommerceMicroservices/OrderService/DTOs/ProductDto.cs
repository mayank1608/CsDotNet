namespace OrderService.DTOs;

public class ProductDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Stock { get; set; }
}

// Why do we create this DTO?
// Because OrderService should not directly reference ProductService's entity classes.
// Each service owns its internal implementation.