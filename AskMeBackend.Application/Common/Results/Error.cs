namespace AskMeBackend.Application.Common.Results
{
    public record Error(string Code, string Message, int StatusCode)
    {
        public static Error None = new(string.Empty, string.Empty, 200);
        public static Error Validation(string message) => new("VALIDATION_ERROR", message, 400);
        public static Error NotFound(string message) => new("NOT_FOUND", message, 404);
        public static Error Conflict(string message) => new("CONFLICT", message, 409);
        public static Error Business(string message) => new("BUSINESS_RULE", message, 422);
        public static Error Unauthorized(string message = "Unauthorized") => new("UNAUTHORIZED", message, 401);
        public static Error Forbidden(string message = "Forbidden") => new("FORBIDDEN", message, 403);
        public static Error Internal(string message = "Internal server error") => new("INTERNAL_ERROR", message, 500);
        public static Error BadRequest(string message) => new("BAD_REQUEST", message, 400);
    }
}