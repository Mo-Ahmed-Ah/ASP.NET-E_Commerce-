
using E_Commerce.Application.Common;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ApiBaseController : Controller
{
    public static ActionResult<T> ToActionResult<T>(Result<T> result)
        => result.IsSuccess ? new OkObjectResult(result.data) : ToProblem(result.Errors);
    public static ActionResult ToActionResult(Result result)
    {
        if (result.IsSuccess)
            return new OkObjectResult(result);
        else
            return ToProblem(result.Errors);

    }
    protected static ObjectResult ToProblem(IReadOnlyList<Error> errors)
    {
        var fristError = errors[0];
        var statusCode = fristError.type switch
        {
            Errortype.NotFound => StatusCodes.Status404NotFound,
            Errortype.Validation => StatusCodes.Status400BadRequest,
            Errortype.Conflict => StatusCodes.Status409Conflict,
            Errortype.Unauthorized => StatusCodes.Status401Unauthorized,
            Errortype.Forbidden => StatusCodes.Status403Forbidden,
            Errortype.InValidCredentials => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status500InternalServerError
        };
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = fristError.code,
            Detail = fristError.description,
            Extensions = { ["errors"] = errors }
        };
        return new ObjectResult(problem) { StatusCode = statusCode };
    }
    protected string GetEmailFromToken()
      => User.FindFirstValue(ClaimTypes.Email)!;
}
