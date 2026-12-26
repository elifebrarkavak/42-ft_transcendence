namespace TeamFlow.Api.Dtos;

// Liste endpoint'lerinin query parametreleri: ?page=1&pageSize=20.
// Action'da [FromQuery] PageQuery query ile alınır; kurallar PageQueryValidator'da (page ≥ 1, pageSize 1–100).
// Sayı olmayan değer (?page=abc) model binding'de INVALID_REQUEST olur.
public class PageQuery
{
    public const int MaxPageSize = 100;

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;

    public int Skip => (Page - 1) * PageSize;
}

// Tüm sayfalı listelerin ortak cevabı: { items, page, pageSize, totalCount }.
public record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
