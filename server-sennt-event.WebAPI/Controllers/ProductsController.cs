using Microsoft.AspNetCore.Mvc;
using server_sent_event.Domain.Products;
using server_sent_event.Shared.Results;
using server_sennt_event.WebAPI.Realtime;

namespace server_sennt_event.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(
    IProductService productService,
    ProductEventBroker eventBroker) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Result<GetProductsResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var request = new GetProductsRequest();
        Result<GetProductsResponse> result = await productService.GetAllAsync(request, cancellationToken);
        return ToActionResult(result);
    }

    [HttpGet("{productId:int}")]
    public async Task<ActionResult<Result<GetProductResponse>>> GetById(
        int productId,
        CancellationToken cancellationToken)
    {
        var request = new GetProductRequest { ProductId = productId };
        Result<GetProductResponse> result = await productService.GetByIdAsync(request, cancellationToken);
        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<CreateProductResponse>>> Create(
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        Result<CreateProductResponse> result = await productService.CreateAsync(request, cancellationToken);
        ProductResponse? product = result.Data?.Product;

        if (!result.IsSuccess || product is null)
        {
            return ToActionResult(result);
        }

        Publish("created", product.ProductId, product);
        return CreatedAtAction(nameof(GetById), new { productId = product.ProductId }, result);
    }

    [HttpPut("{productId:int}")]
    public async Task<ActionResult<Result<UpdateProductResponse>>> Update(
        int productId,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        request.ProductId = productId;
        Result<UpdateProductResponse> result = await productService.UpdateAsync(request, cancellationToken);
        ProductResponse? product = result.Data?.Product;

        if (result.IsSuccess && product is not null)
        {
            Publish("updated", product.ProductId, product);
        }

        return ToActionResult(result);
    }

    [HttpDelete("{productId:int}")]
    public async Task<ActionResult<Result<DeleteProductResponse>>> Delete(
        int productId,
        CancellationToken cancellationToken)
    {
        var request = new DeleteProductRequest { ProductId = productId };
        Result<DeleteProductResponse> result = await productService.DeleteAsync(request, cancellationToken);

        if (result.IsSuccess)
        {
            Publish("deleted", productId, null);
        }

        return ToActionResult(result);
    }

    private ActionResult<Result<T>> ToActionResult<T>(Result<T> result)
    {
        return result.Status switch
        {
            ResultStatus.Success => Ok(result),
            ResultStatus.NotFound => NotFound(result),
            ResultStatus.ValidationError => BadRequest(result),
            ResultStatus.Failure => BadRequest(result),
            ResultStatus.SystemError => StatusCode(StatusCodes.Status500InternalServerError, result),
            _ => StatusCode(StatusCodes.Status500InternalServerError, result)
        };
    }

    private void Publish(string action, int productId, ProductResponse? product)
    {
        eventBroker.Publish(new StreamProductEventsResponse
        {
            Action = action,
            ProductId = productId,
            Product = product,
            ChangedAt = DateTime.Now
        });
    }
}
