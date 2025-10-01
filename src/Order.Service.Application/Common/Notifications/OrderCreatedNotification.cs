namespace Order.Service.Application.Common.Notifications;

public record OrderCreatedNotification(DateTimeOffset OrderDate) : INotification;