using CreditosConstituidos.Application.DTOs;

namespace CreditosConstituidos.Application.Services;

public interface ICreditoService
{
    Task IntegrarCreditosConstituidosAsync(List<DTOs.CreditoDto> creditos, CancellationToken cancellationToken = default);
    Task<CreditoResponse?> ObterPorNumeroCreditoAsync(string numeroCredito, CancellationToken cancellationToken = default);
    Task<IEnumerable<CreditoResponse>> ObterPorNumeroNfseAsync(string numeroNfse, CancellationToken cancellationToken = default);
}

