using server_sent_event.Shared.Results;

namespace server_sent_event.Domain.Products;

public interface IProductService
{
    Task<Result<GetProductsResponse>> GetAllAsync(
        GetProductsRequest request,
        CancellationToken cancellationToken);

    Task<Result<GetProductResponse>> GetByIdAsync(
        GetProductRequest request,
        CancellationToken cancellationToken);

    Task<Result<CreateProductResponse>> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken);

    Task<Result<UpdateProductResponse>> UpdateAsync(
        UpdateProductRequest request,
        CancellationToken cancellationToken);

    Task<Result<DeleteProductResponse>> DeleteAsync(
        DeleteProductRequest request,
        CancellationToken cancellationToken);
}
