using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using System.Net;
using FunctionApp.Extensions;
using FunctionApp.Services.Abstraction;

namespace FunctionApp.Functions;

public sealed record CreateProductRequest(string Name, string Description, decimal Price);

public class CreateProduct(IProductService productService)
{
    [Function(nameof(CreateProduct))]
    [OpenApiOperation(operationId: nameof(CreateProduct), tags: ["Products"])]
    [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(CreateProductRequest))]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(Guid), Description = "Product identifier")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "products")] HttpRequest httpRequest)
    {
        var request = await httpRequest.GetBody<CreateProductRequest>();

        var response = await productService.Create(
            request.Name,
            request.Description,
            request.Price);

        return new OkObjectResult(response);
    }
}