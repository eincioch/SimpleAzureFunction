using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using System.Net;
using FunctionApp.Extensions;
using FunctionApp.Services.Abstraction;
using Microsoft.OpenApi.Models;

namespace FunctionApp.Functions;

public sealed record UpdateProductRequest(string Description, decimal Price);

public class UpdateProduct(IProductService productService)
{
    [Function(nameof(UpdateProduct))]
    [OpenApiOperation(operationId: nameof(UpdateProduct), tags: ["Products"])]
    [OpenApiParameter(name: "id", In = ParameterLocation.Path, Required = true, Type = typeof(Guid))]
    [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(UpdateProductRequest))]
    [OpenApiResponseWithoutBody(statusCode: HttpStatusCode.NoContent)]
    [OpenApiResponseWithoutBody(statusCode: HttpStatusCode.NotFound)]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "products/{id}")] HttpRequest httpRequest,
        Guid id)
    {
        var request = await httpRequest.GetBody<UpdateProductRequest>();

        var response = await productService.Update(
            id,
            request.Description,
            request.Price);

        return response.IsSuccess
            ? new NoContentResult()
            : new NotFoundResult();
    }
}