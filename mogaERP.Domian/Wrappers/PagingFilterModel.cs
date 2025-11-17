namespace mogaERP.Domain.Wrappers;

public class PagingFilterModel
{
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public List<FilterItem>? FilterList { get; set; }
}

public class FilterItem
{
    public string CategoryName { get; set; } = string.Empty;
    public string? ItemValue { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
