namespace E_Commerce.Application.Common;

public record Error(string code, string description, Errortype type)
{
    public static Error Failure(string code = "General.Failure", string description = "General Failure Has Occurred")
            => new(code, description, Errortype.Failer);
    public static Error Validation(string code = "General.Validation", string description = "General Validation Error Has Occurred")
            => new(code, description, Errortype.Validation);
    public static Error NotFound(string code = "General.NotFound", string description = "Resource Not Found")
            => new(code, description, Errortype.NotFound);
    public static Error Conflict(string code = "General.Conflict", string description = "General Conflict Error Has Occurred")
            => new(code, description, Errortype.Conflict);
    public static Error Authorization(string code = "General.Unauthorized", string description = "Access Denied")
            => new(code, description, Errortype.Authorization);
    public static Error Forbidden(string code = "General.Forbidden", string description = "This Action Is Forbidden")
            => new(code, description, Errortype.Forbidden);
    public static Error InValidCredentials(string code = "General.InValidCredentials", string description = "Invalid Credentials")
            => new(code, description, Errortype.InValidCredentials);
}
