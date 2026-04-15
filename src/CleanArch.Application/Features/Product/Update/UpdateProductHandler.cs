using MediatR;
using Microsoft.Extensions.Caching.Distributed;

public record UpdateProductCommand(Guid Id, string Name, decimal Price, int Stock) : IRequest;

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand>
{
    private readonly IProductRepository _repo;
    private readonly IDistributedCache _cache;

    public UpdateProductHandler(IProductRepository repo, IDistributedCache cache)
    {
        _repo = repo;
        _cache = cache;
    }

    public async Task Handle(UpdateProductCommand request, CancellationToken ct)
    {
        var product = await _repo.GetByIdAsync(request.Id);

        product!.Name = request.Name;
        product.Price = request.Price;
        product.Stock = request.Stock;

        await _repo.UpdateAsync(product);
        await _cache.RemoveAsync($"product:{request.Id}");
    }
}
