using Microsoft.EntityFrameworkCore;
using server_sent_event.DataAccess.AppDbContextModels;

namespace server_sent_event.Domain.Products;

public sealed class ProductService(AppDbContext dbContext) : IProductService
{
    public async Task<GetProductsResponse> GetAllAsync(
        GetProductsRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);

        List<ProductResponse> products = await dbContext.TblProducts
            .AsNoTracking()
            .OrderByDescending(product => product.ProductId)
            .Select(product => new ProductResponse
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return new GetProductsResponse { Products = products };
    }

    public async Task<GetProductResponse> GetByIdAsync(
        GetProductRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);

        TblProduct? product = await dbContext.TblProducts
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.ProductId == request.ProductId, cancellationToken);

        return new GetProductResponse
        {
            Product = product is null ? null : ToResponse(product)
        };
    }

    public async Task<CreateProductResponse> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);

        var product = new TblProduct
        {
            ProductName = request.ProductName,
            Description = request.Description,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            CreatedAt = DateTime.Now
        };

        dbContext.TblProducts.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new CreateProductResponse { Product = ToResponse(product) };
    }

    public async Task<UpdateProductResponse> UpdateAsync(
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);

        TblProduct? product = await dbContext.TblProducts
            .FirstOrDefaultAsync(item => item.ProductId == request.ProductId, cancellationToken);

        if (product is null)
        {
            return new UpdateProductResponse { Product = null };
        }

        product.ProductName = request.ProductName;
        product.Description = request.Description;
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;
        product.UpdatedAt = DateTime.Now;

        await dbContext.SaveChangesAsync(cancellationToken);
        return new UpdateProductResponse { Product = ToResponse(product) };
    }

    public async Task<DeleteProductResponse> DeleteAsync(
        DeleteProductRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);

        TblProduct? product = await dbContext.TblProducts
            .FirstOrDefaultAsync(item => item.ProductId == request.ProductId, cancellationToken);

        if (product is null)
        {
            return new DeleteProductResponse { Deleted = false };
        }

        dbContext.TblProducts.Remove(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new DeleteProductResponse { Deleted = true };
    }

    private static ProductResponse ToResponse(TblProduct product)
    {
        return new ProductResponse
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }

    private static void Validate(GetProductsRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
    }

    private static void Validate(GetProductRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidatePositiveNumber(request.ProductId, "Product ID");
    }

    private static void Validate(CreateProductRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        request.ProductName = ValidateString(request.ProductName, "Product name", 100, true)!;
        request.Description = ValidateString(request.Description, "Description", 500);
        ValidateNonNegativeNumber(request.Price, "Price");
        ValidateNonNegativeNumber(request.StockQuantity, "Stock quantity");
    }

    private static void Validate(UpdateProductRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidatePositiveNumber(request.ProductId, "Product ID");
        request.ProductName = ValidateString(request.ProductName, "Product name", 100, true)!;
        request.Description = ValidateString(request.Description, "Description", 500);
        ValidateNonNegativeNumber(request.Price, "Price");
        ValidateNonNegativeNumber(request.StockQuantity, "Stock quantity");
    }

    private static void Validate(DeleteProductRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidatePositiveNumber(request.ProductId, "Product ID");
    }

    private static string? ValidateString(
        string? value,
        string fieldName,
        int maxLength,
        bool isRequired = false)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            if (isRequired)
            {
                throw new ArgumentException($"{fieldName} is required.");
            }

            return null;
        }

        string normalizedValue = value.Trim();

        if (normalizedValue.Length > maxLength)
        {
            throw new ArgumentException($"{fieldName} cannot be longer than {maxLength} characters.");
        }

        return normalizedValue;
    }

    private static void ValidateNonNegativeNumber(decimal value, string fieldName)
    {
        if (value < 0)
        {
            throw new ArgumentException($"{fieldName} cannot be negative.");
        }
    }

    private static void ValidatePositiveNumber(int value, string fieldName)
    {
        if (value <= 0)
        {
            throw new ArgumentException($"{fieldName} must be greater than zero.");
        }
    }

    private static void ValidateNonNegativeNumber(int value, string fieldName)
    {
        if (value < 0)
        {
            throw new ArgumentException($"{fieldName} cannot be negative.");
        }
    }
}
