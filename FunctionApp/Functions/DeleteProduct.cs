using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using System.Net;
using FunctionApp.Services.Abstraction;
using Microsoft.OpenApi.Models;

namespace FunctionApp.Functions;

public class DeleteProduct(IProductService productService)
{
    [Function(nameof(DeleteProduct))]
    [OpenApiOperation(operationId: nameof(DeleteProduct), tags: ["Products"])]
    [OpenApiParameter(name: "id", In = ParameterLocation.Path, Required = true, Type = typeof(Guid))]
    [OpenApiResponseWithoutBody(statusCode: HttpStatusCode.NoContent)]
    [OpenApiResponseWithoutBody(statusCode: HttpStatusCode.NotFound)]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "products/{id}")] HttpRequest httpRequest,
        Guid id)
    {
        var response = await productService.Delete(id);

        return response.IsSuccess
            ? new NoContentResult()
            : new NotFoundResult();
    }
}