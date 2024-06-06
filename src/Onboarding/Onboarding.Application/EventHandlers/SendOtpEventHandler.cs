namespace Onboarding.Application.EventHandlers;
public class SendOtpEventHandler : INotificationHandler<SendOtpEvent>
{
    public async Task Handle(SendOtpEvent notification, CancellationToken cancellationToken)
    {
        await Task.Delay(1000);
    }
}
