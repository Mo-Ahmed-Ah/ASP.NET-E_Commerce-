namespace E_Commerce.Application.Common;

public class Result
{
    public bool IsSuccess { get; set; }
    public IReadOnlyList<Error> Errors { get; set; } = default!;
    public Result(bool isSuccess, IReadOnlyList<Error> errors)
    {
        IsSuccess = isSuccess;
        Errors = errors;
    }
    public static Result Ok() => new(true, Array.Empty<Error>());
    public static Result Fail(Error error) => new(false, new List<Error> { error });
    public static Result Fail(IReadOnlyList<Error> errors) => new(false, errors);
}
