using MediatR;
using Payment.Application.ViewModel;

namespace Payment.Application.Queries;

public class GetPaymentDetailQuery : IRequest<PaymentDetailViewModel>
{
    public string Payload { get; }

    public GetPaymentDetailQuery(string payload)
    {
        Payload = payload;
    }
}
