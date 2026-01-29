using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using System.Net;
using FunctionApp.Entities;
using FunctionApp.Services.Abstraction;
using Microsoft.OpenApi.Models;

namespace FunctionApp.Functions;

public class GetProductById(IProductService productService)
{
    [Function(nameof(GetProductById))]
    [OpenApiOperation(operationId: nameof(GetProductById), tags: ["Products"])]
    [OpenApiParameter(name: "id", In = ParameterLocation.Path, Required = true, Type = typeof(Guid))]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(Product))]
    [OpenApiResponseWithoutBody(statusCode: HttpStatusCode.NotFound)]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "products/{id}")] HttpRequest httpRequest,
        Guid id)
    {
        var response = await productService.GetById(id);

        return response.IsSuccess
            ? new OkObjectResult(response.Value)
            : new NotFoundResult();
    }
}