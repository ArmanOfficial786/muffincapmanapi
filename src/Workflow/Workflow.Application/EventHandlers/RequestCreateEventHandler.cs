using Shared.Application.Common.Exceptions;
using Shared.Domain.Events;
using Workflow.Domain.Entities.Request;

namespace Workflow.Application.EventHandlers;
public class RequestCreateEventHandler : INotificationHandler<RequestCreateEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RequestCreateEventHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task Handle(RequestCreateEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<ModuleRequest>();
            var moduleRepo = _unitOfWork.Repository<Module>();

            var module = await moduleRepo.GetSingleOrDefaultAsync(x => x.Code == notification.Module, false, cancellationToken);
            if (module == null)
            {
                throw new RequestCreationException();
            }

            ModuleRequest? entity = new(module, notification.RefId);
            userRepo.Insert(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            throw new RequestCreationException(ex);
        }
    }
}
