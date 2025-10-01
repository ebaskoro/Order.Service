using Order.Service.Application.Reports.DTOs;

namespace Order.Service.Application.Reports.Queries.DailySummary;

public record GetDailySummaryReportQuery : IRequest<DailySummaryReportDto>;