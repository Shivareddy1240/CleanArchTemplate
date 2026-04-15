using MediatR;
using Microsoft.Extensions.Caching.Distributed;

public record DeleteProductCommand(Guid Id) : IRequest;

public class DeleteProductHandler : IRequestHandler<DeleteProductCommand>
{
    private readonly IProductRepository _repo;
    private readonly IDistributedCache _cache;

    public DeleteProductHandler(IProductRepository repo, IDistributedCache cache)
    {
        _repo = repo;
        _cache = cache;
    }

    public async Task Handle(DeleteProductCommand request, CancellationToken ct)
    {
        var product = await _repo.GetByIdAsync(request.Id);

        await _repo.DeleteAsync(product!);
        await _cache.RemoveAsync($"product:{request.Id}");
    }
}
