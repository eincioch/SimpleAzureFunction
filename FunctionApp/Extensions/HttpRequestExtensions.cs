using Microsoft.AspNetCore.Http;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Newtonsoft.Json;

namespace FunctionApp.Extensions;

public static class HttpRequestExtensions
{
    public static async Task<T> GetBody<T>(this HttpRequest request) where T : class
    {
        var body = await request.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<T>(body);
    }
}