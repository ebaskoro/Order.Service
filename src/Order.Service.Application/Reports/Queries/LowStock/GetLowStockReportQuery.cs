using Order.Service.Application.Products.DTOs;

namespace Order.Service.Application.Reports.Queries.LowStock;

public record GetLowStockReportQuery : IRequest<ICollection<ProductDto>>;