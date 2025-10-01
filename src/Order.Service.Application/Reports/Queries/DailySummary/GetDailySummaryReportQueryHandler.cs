using Order.Service.Application.Common.Notifications;
using Order.Service.Application.Reports.DTOs;
using Order.Service.Domain.Interfaces;
using Order.Service.Domain.Specifications;

namespace Order.Service.Application.Reports.Queries.DailySummary;

public class GetDailySummaryReportQueryHandler(IUnitOfWork unitOfWork, TimeProvider timeProvider, IMemoryCache memoryCache)
    : IRequestHandler<GetDailySummaryReportQuery, DailySummaryReportDto>, INotificationHandler<OrderCreatedNotification>
{
    public async Task<DailySummaryReportDto> Handle(GetDailySummaryReportQuery request, CancellationToken cancellationToken)
    {
        var date = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var key = $"DailySummaryReport:{date:yyyyMMdd}";

        var dailySummaryReport = await memoryCache.GetOrCreateAsync(key, async entry =>
        {
            entry.AbsoluteExpiration = date.AddDays(1).ToDateTime(TimeOnly.MinValue);
            var orderByDateSpecification = new OrderByDateSpecification(date);
            var orders = await unitOfWork.OrderRepository.FindAllAsync(orderByDateSpecification, cancellationToken);

            return new DailySummaryReportDto
            {
                Date = date,
                TotalOrders = orders.Count,
                TotalRevenue = orders.Sum(order => order.Items.Sum(item => item.Quantity * item.Product.Price)),
            };
        });

        return dailySummaryReport!;
    }

    public Task Handle(OrderCreatedNotification notification, CancellationToken cancellationToken)
    {
        var date = DateOnly.FromDateTime(notification.OrderDate.UtcDateTime);
        var key = $"DailySummaryReport:{date:yyyyMMdd}";
        memoryCache.Remove(key);
        return Task.CompletedTask;
    }
}