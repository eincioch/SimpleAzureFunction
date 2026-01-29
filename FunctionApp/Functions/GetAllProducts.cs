using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using System.Net;
using FunctionApp.Entities;
using FunctionApp.Services.Abstraction;

namespace FunctionApp.Functions;

public class GetAllProducts(IProductService productService)
{
    [Function(nameof(GetAllProducts))]
    [OpenApiOperation(operationId: nameof(GetAllProducts), tags: ["Products"])]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<Product>))] 
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "products/")] HttpRequest httpRequest)
    {
        var response = await productService.GetAll();

        return new OkObjectResult(response);
    }
}