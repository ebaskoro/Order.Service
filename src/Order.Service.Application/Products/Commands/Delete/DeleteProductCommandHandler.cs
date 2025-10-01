using Order.Service.Application.Common.Exceptions;
using Order.Service.Domain.Interfaces;

namespace Order.Service.Application.Products.Commands.Delete;

public class DeleteProductCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await unitOfWork.ProductRepository.FindFirstIfAnyAsync(request.Id, cancellationToken) ??
                      throw new NotFoundException($"Product {request.Id} does not exist");

        if (product.IsDeleted) return;

        product.IsDeleted = true;

        await unitOfWork.ProductRepository.DeleteAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}