namespace server_sent_event.Domain.Products;

public interface IProductService
{
    Task<GetProductsResponse> GetAllAsync(
        GetProductsRequest request,
        CancellationToken cancellationToken);

    Task<GetProductResponse> GetByIdAsync(
        GetProductRequest request,
        CancellationToken cancellationToken);

    Task<CreateProductResponse> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken);

    Task<UpdateProductResponse> UpdateAsync(
        UpdateProductRequest request,
        CancellationToken cancellationToken);

    Task<DeleteProductResponse> DeleteAsync(
        DeleteProductRequest request,
        CancellationToken cancellationToken);
}
