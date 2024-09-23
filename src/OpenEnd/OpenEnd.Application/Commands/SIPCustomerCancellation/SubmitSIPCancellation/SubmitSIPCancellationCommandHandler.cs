using Onboarding.Domain.Entities;
using OpenEnd.Domain.Entities.CancellationEntities;

namespace OpenEnd.Application.Commands.SIPCustomerCancellation.SubmitSIPCancellation;
public class SubmitUserRegistrationCommandHandler : IRequestHandler<SubmitSIPCancellationCommand, Response<SIPCancellationViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public SubmitUserRegistrationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<SIPCancellationViewModel>> Handle(SubmitSIPCancellationCommand request, CancellationToken cancellationToken)
    {
        var customerSIPrepo = _unitOfWork.Repository<CustomerSIP>();
        var customersip = customerSIPrepo.GetById(request.Id)?? throw new Exception("invalid");
        customersip.AddCancellation();
        customersip.Submit();
        var evt = new RequestCreateEvent(
            ModuleEnum.SIPCancellation,
            customersip.Id,
           customersip.SchemeCustomer.Customer.Person?.Boid ?? customersip.SchemeCustomer.Customer.Institution?.Boid?? customersip.SchemeCustomer.Customer.Person!.FirstName
            
        );
        customersip.AddDomainEvent(evt);
        
        _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
        var userVM = _mapper.Map<SIPCancellationViewModel>(customersip);
        return Response<SIPCancellationViewModel>.SuccessResponse(userVM, "Successfully Submitted");
    }
}
