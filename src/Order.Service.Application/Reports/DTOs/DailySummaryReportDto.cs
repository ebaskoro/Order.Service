namespace Order.Service.Application.Reports.DTOs;

public record DailySummaryReportDto
{
    public required DateOnly Date { get; set; }

    public required int TotalOrders { get; set; }

    public required decimal TotalRevenue { get; set; }
}