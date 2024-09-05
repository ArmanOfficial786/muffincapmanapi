using MediatR;
using Payment.Domain.Entities;
using Security.Application.Interfaces; // ICryptoService
using Payment.Application.Configuration; // PaymentConfig
using System.Text.Json;
using Microsoft.Extensions.Options;
using Payment.Application.ViewModel;

namespace Payment.Application.Queries;

public class GetPaymentDetailQueryHandler : IRequestHandler<GetPaymentDetailQuery, PaymentDetailViewModel>
{
    private readonly ICryptoService _cryptoService;
    private readonly PaymentConfig _paymentConfig;

    public GetPaymentDetailQueryHandler(
        ICryptoService cryptoService,
        IOptions<PaymentConfig> paymentConfig)
    {
        _cryptoService = cryptoService;
        _paymentConfig = paymentConfig.Value;
    }

    public Task<PaymentDetailViewModel> Handle(GetPaymentDetailQuery request, CancellationToken cancellationToken)
    {
        // Decrypt the encrypted data
        var decryptedJson = _cryptoService.Decrypt(request.Payload, _paymentConfig.Key);
        if (string.IsNullOrEmpty(decryptedJson))
        {
            throw new InvalidOperationException("Failed to decrypt the payload.");
        }

        // Deserialize the decrypted JSON to PaymentDetail
        var paymentDetail = JsonSerializer.Deserialize<PaymentDetailViewModel>(decryptedJson)
            ?? throw new InvalidOperationException("Failed to deserialize PaymentDetail.");

        return Task.FromResult(paymentDetail);
    }
}
