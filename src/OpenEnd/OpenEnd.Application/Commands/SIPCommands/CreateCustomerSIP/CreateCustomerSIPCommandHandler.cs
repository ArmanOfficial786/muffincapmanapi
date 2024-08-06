using AutoMapper;
using MutualFund.Domain.Entities.SchemeEntities;
using OpenEnd.Domain.Entities.CustomerEntites;
using OpenEnd.Domain.Entities.SIPEntities;
using Shared.Application.Interfaces;

namespace OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;
public class CreateCustomerSIPCommandHandler : IRequestHandler<CreateCustomerSIPCommand, Response<CustomerSIPViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateCustomerSIPCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<CustomerSIPViewModel>> Handle(CreateCustomerSIPCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var schemeRepo = _unitOfWork.Repository<Scheme>();
            var scheme = await schemeRepo.GetByIdAsync(request.SchemeId);
            if (scheme == null)
            {
                return Response<CustomerSIPViewModel>.FailureResponse(Errors.NotFound);
            }

            var customerId = _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();
            var customer = _unitOfWork.Repository<Customer>()
                .GetAll(x => x.Id == customerId, null, x => x.Schemes).FirstOrDefault()
                ?? throw new UnauthorizedAccessException();

            SchemeCustomer? schemeCustomer = customer.Schemes.FirstOrDefault(x => x.Scheme == scheme);

            if (schemeCustomer == null)
            {
                schemeCustomer = new(scheme);
                customer.AddScheme(schemeCustomer);
            }

            var sip = new CustomerSIP(request.StartDate, request.EndDate);
            foreach (CustomerSIPParameterDTO param in request.Parameters)
            {
                sip.AddParameter(new(param.SIPParameter, param.Value));
            }
            schemeCustomer.AddCustomerSIP(sip);

            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<CustomerSIPViewModel>(sip);
            return Response<CustomerSIPViewModel>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}










