namespace PruebaSD.WebApi.Models;

public class PagedResponse<T> : ApiResponse<T>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalRecords / PageSize);

    public PagedResponse(T data, int pageNumber, int pageSize, int totalRecords,
                         bool success = true, string? message = null, int statusCode = 200)
        : base(data, success, message, statusCode)
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalRecords = totalRecords;
    }
}

