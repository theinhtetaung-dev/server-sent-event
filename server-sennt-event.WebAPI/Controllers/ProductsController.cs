using Microsoft.AspNetCore.Mvc;
using server_sent_event.Domain.Products;
using server_sennt_event.WebAPI.Realtime;

namespace server_sennt_event.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(
    IProductService productService,
    ProductEventBroker eventBroker) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GetProductsResponse>> GetAll(CancellationToken cancellationToken)
    {
        var request = new GetProductsRequest();
        return Ok(await productService.GetAllAsync(request, cancellationToken));
    }

    [HttpGet("{productId:int}")]
    public async Task<ActionResult<GetProductResponse>> GetById(
        int productId,
        CancellationToken cancellationToken)
    {
        var request = new GetProductRequest { ProductId = productId };
        GetProductResponse response = await productService.GetByIdAsync(request, cancellationToken);
        return response.Product is null ? NotFound() : Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<CreateProductResponse>> Create(
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            CreateProductResponse response = await productService.CreateAsync(request, cancellationToken);
            ProductResponse product = response.Product;
            Publish("created", product.ProductId, product);

            return CreatedAtAction(nameof(GetById), new { productId = product.ProductId }, response);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPut("{productId:int}")]
    public async Task<ActionResult<UpdateProductResponse>> Update(
        int productId,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            request.ProductId = productId;
            UpdateProductResponse response = await productService.UpdateAsync(request, cancellationToken);
            ProductResponse? product = response.Product;

            if (product is null)
            {
                return NotFound();
            }

            Publish("updated", product.ProductId, product);
            return Ok(response);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpDelete("{productId:int}")]
    public async Task<ActionResult<DeleteProductResponse>> Delete(
        int productId,
        CancellationToken cancellationToken)
    {
        var request = new DeleteProductRequest { ProductId = productId };
        DeleteProductResponse response = await productService.DeleteAsync(request, cancellationToken);

        if (!response.Deleted)
        {
            return NotFound();
        }

        Publish("deleted", productId, null);
        return Ok(response);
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
