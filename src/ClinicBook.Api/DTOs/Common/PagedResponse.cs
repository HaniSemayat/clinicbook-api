namespace ClinicBook.Api.DTOs.Common;

public class PagedResponse<T>
{
    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public int TotalPages { get; set; }

    public IReadOnlyList<T> Data { get; set; } = [];
}
