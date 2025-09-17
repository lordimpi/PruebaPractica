namespace PruebaSD.WebApi.Models;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public int StatusCode { get; set; }

    public ApiResponse(T? data, bool success = true, string? message = null, int statusCode = 200)
    {
        Data = data;
        Success = success;
        Message = message ?? (success ? "Operación exitosa" : "Ocurrió un error");
        StatusCode = statusCode;
    }
}
