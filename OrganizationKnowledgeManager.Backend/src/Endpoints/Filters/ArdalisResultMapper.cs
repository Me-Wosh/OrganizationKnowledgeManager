using Microsoft.AspNetCore.Http.HttpResults;

namespace OrganizationKnowledgeManager.Backend.Endpoints.Filters;

public class ArdalisResultMapper : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var result = await next(context);

        if (result is Ardalis.Result.IResult ardalisResult)
            return ardalisResult.ToTypedResult();

        return result;
    }
}

public static class ArdalisResultMapperExtensions
{
    extension(Ardalis.Result.IResult ardalisResult)
    {
        public JsonHttpResult<Ardalis.Result.IResult> ToTypedResult()
        {
            return TypedResults.Json(ardalisResult, statusCode: GetStatusCode(ardalisResult.Status));
        }
    }
    
    extension<T>(Result<T> ardalisResult)
    {
        public JsonHttpResult<Result<T>> ToTypedResult()
        {
            return TypedResults.Json(ardalisResult, statusCode: GetStatusCode(ardalisResult.Status));
        }
    }
    
    private static int GetStatusCode(ResultStatus status)
    {
        return status switch
        {
            ResultStatus.Ok => StatusCodes.Status200OK,
            ResultStatus.Created => StatusCodes.Status201Created,
            ResultStatus.Error => StatusCodes.Status400BadRequest,
            ResultStatus.Forbidden => StatusCodes.Status403Forbidden,
            ResultStatus.Unauthorized => StatusCodes.Status401Unauthorized,
            ResultStatus.Invalid => StatusCodes.Status400BadRequest,
            ResultStatus.NotFound => StatusCodes.Status404NotFound,
            ResultStatus.NoContent => StatusCodes.Status204NoContent,
            ResultStatus.Conflict => StatusCodes.Status409Conflict,
            ResultStatus.CriticalError => StatusCodes.Status500InternalServerError,
            ResultStatus.Unavailable => StatusCodes.Status503ServiceUnavailable,
            _ => StatusCodes.Status422UnprocessableEntity,
        };
    }
}
