using CleanArch.Domain.Entities;
using MediatR;

public record GetProductByIdQuery(Guid Id)
    : IRequest<Product?>, ICachableRequest
{
    public string CacheKey => $"product:{Id}";
    public int ExpirationMinutes => 5;
}

public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, Product?>
{
    private readonly IProductRepository _repo;

    public GetProductByIdHandler(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<Product?> Handle(GetProductByIdQuery request, CancellationToken ct)
        => await _repo.GetByIdAsync(request.Id);
}
