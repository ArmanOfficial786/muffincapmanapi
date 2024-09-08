using MediatR;
using Security.Application.Interfaces; // ICryptoService
using Payment.Application.Configuration; // PaymentConfig
using Microsoft.Extensions.Options;
using Payment.Application.ViewModel;
using Payment.Domain.Events;

namespace Payment.Application.Queries;

public class GetPaymentDetailQueryHandler : IRequestHandler<GetPaymentDetailQuery, PaymentDetailViewModel>
{
    private readonly ICryptoService _cryptoService;
    private readonly PaymentConfig _paymentConfig;
    private readonly IMediator _mediator;

    public GetPaymentDetailQueryHandler(
        ICryptoService cryptoService,
        IOptions<PaymentConfig> paymentConfig,
        IMediator mediator

    )
    {
        _cryptoService = cryptoService;
        _paymentConfig = paymentConfig.Value;
        _mediator = mediator;   
    }

    public async Task<PaymentDetailViewModel> Handle(GetPaymentDetailQuery request, CancellationToken cancellationToken)
    {
        // Decrypt the encrypted data
        var decryptedJson = _cryptoService.Decrypt(request.Payload, _paymentConfig.Key);
        if (string.IsNullOrEmpty(decryptedJson))
        {
            throw new InvalidOperationException("Failed to decrypt the payload.");
        }

        try
        {
            var paymentDetail = new PaymentDetailViewModel(decryptedJson);
            var evt = new PaymentResponseEvent(
                paymentDetail.TxnId,
                paymentDetail.VendorTXNID,
                null,
                paymentDetail.Amount,
                paymentDetail.Gateway,
                paymentDetail.IsSuccess
            );

            await _mediator.Publish(evt);
            return paymentDetail;

        } catch (Exception ex)
        {
            throw new Exception("Unable to parse Payload.\n" + ex.Message);
        }
    }
}
