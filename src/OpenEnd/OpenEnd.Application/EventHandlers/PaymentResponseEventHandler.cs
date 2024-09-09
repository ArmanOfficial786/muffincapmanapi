namespace OpenEnd.Application.EventHandlers;
public class PaymentResponseEventHandler : INotificationHandler<PaymentResponseEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    public PaymentResponseEventHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task Handle(PaymentResponseEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var tranRepo = _unitOfWork.Repository<UnitTransaction>();
            var tran = await tranRepo.GetByIdAsync(notification.TxnId);
            if (tran == null)
                throw new InvalidTransactionException(notification.TxnId);
            tran.AddGatewayPayment(notification);

            _unitOfWork.SaveChanges();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

    }
}
