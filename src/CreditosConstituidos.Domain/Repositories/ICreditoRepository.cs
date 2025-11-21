using CreditosConstituidos.Domain.Entities;

namespace CreditosConstituidos.Domain.Repositories;

public interface ICreditoRepository
{
    Task<Credito?> ObterPorNumeroCreditoAsync(string numeroCredito, CancellationToken cancellationToken = default);
    Task<IEnumerable<Credito>> ObterPorNumeroNfseAsync(string numeroNfse, CancellationToken cancellationToken = default);
    Task<Credito> AdicionarAsync(Credito credito, CancellationToken cancellationToken = default);
    Task<bool> ExistePorNumeroCreditoAsync(string numeroCredito, CancellationToken cancellationToken = default);
}


