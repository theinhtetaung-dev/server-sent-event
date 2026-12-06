namespace server_sent_event.Domain.Products;

public class GetProductsRequest
{
}

public class GetProductsResponse
{
    public IReadOnlyList<ProductResponse> Products { get; set; } = [];
}

public class GetProductRequest
{
    public int ProductId { get; set; }
}

public class GetProductResponse
{
    public ProductResponse? Product { get; set; }
}

public class CreateProductRequest
{
    public string ProductName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }
}

public class CreateProductResponse
{
    public ProductResponse Product { get; set; } = new();
}

public class UpdateProductRequest
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }
}

public class UpdateProductResponse
{
    public ProductResponse? Product { get; set; }
}

public class DeleteProductRequest
{
    public int ProductId { get; set; }
}

public class DeleteProductResponse
{
    public bool Deleted { get; set; }
}

public class StreamProductEventsRequest
{
}

public class StreamProductEventsResponse
{
    public string Action { get; set; } = string.Empty;

    public int ProductId { get; set; }

    public ProductResponse? Product { get; set; }

    public DateTime ChangedAt { get; set; }
}

public class ProductResponse
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
