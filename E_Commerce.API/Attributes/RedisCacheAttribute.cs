using E_Commerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace E_Commerce.API.Attributes;

public class RedisCacheAttribute : ActionFilterAttribute
{
    private readonly int _durationSeconed;

    public RedisCacheAttribute(int durationSeconed)
    {
        _durationSeconed = durationSeconed;
    }
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheServices>();
        var cacheKey = CacheKeyGeneration(context.HttpContext.Request);

        var data = await cacheService.GetDataAsync(cacheKey);

        if (!string.IsNullOrEmpty(data))
        {
            context.Result = new ContentResult()
            {
                Content = data,
                ContentType = "application/json",
                StatusCode = StatusCodes.Status200OK
            };
            return;
        }
        var executedContext = await next.Invoke();

        if (executedContext.Result is OkObjectResult { Value: not null } ok)
        {
            await cacheService.SetDataAsync(cacheKey, ok.Value, TimeSpan.FromSeconds(_durationSeconed));
        }
    }

    private static string CacheKeyGeneration(HttpRequest httpRequest)
    {
        var key = new StringBuilder();
        key.Append(httpRequest.Path);
        if (httpRequest.Query.Any())
        {
            key.Append("?");
            foreach (var (k, v) in httpRequest.Query.OrderBy(x => x.Key))
            {
                key.Append(k).Append("=").Append(v).Append("&");
            }
        }
        return key.ToString();
    }
}
