namespace Korp.Faturamento.Responses
{
    public record ApiError(string Code, string Message);

    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public List<ApiError>? Errors { get; set; }

        public static ApiResponse<T> Ok(T data) => new()
        {
            Success = true,
            Data = data,
            Errors = null
        };

        public static ApiResponse<T> Fail(List<ApiError> errors) => new()
        {
            Success = false,
            Data = default,
            Errors = [.. errors]
        };
    }
}