using System.Threading;
using AutoMapper;
using Common.Domain.Entities.InstitutionEntities;
using Common.Domain.Entities.PersonEntities;
using MediatR;
using MutualFund.Domain.Entities.SchemeEntities;
using Onboarding.Domain.Entities.PersonEntities;
using OpenEnd.Domain.Entities.CustomerEntites;
using OpenEnd.Domain.Entities.SIPEntities;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Domain.Constants;
using Shared.Domain.Entities.CommonEntities;

namespace OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;
public class CreateCustomerSIPHandler : IRequestHandler<CreateCustomerSIPCommand, Response<CustomerSIPViewModal>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateCustomerSIPHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }   
    public async Task<Response<CustomerSIPViewModal>> Handle(CreateCustomerSIPCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var schemeCustomerRepo = _unitOfWork.Repository<SchemeCustomer>();
            var schemeCustomerReg = await schemeCustomerRepo.GetByIdAsync(request.SchemeCustomerId);
            if (schemeCustomerReg == null)
            {
                return Response<CustomerSIPViewModal>.FailureResponse(Errors.NotFound);
            }
            var customerSipRepo = _unitOfWork.Repository<CustomerSIP>();
            CustomerSIP customerSIP = new CustomerSIP(schemeCustomerReg, request.StartDate, request.EndDate, request.SIPType);
            foreach (var param in request.Parameters)
            {
                CustomerSIPParameters customerSIPParameter = new CustomerSIPParameters(customerSIP, param.SIPParameter, param.Value);
                customerSIP.AddCustomerParameterSIP(customerSIPParameter);
            }
            schemeCustomerReg.AddCustomerSIP(customerSIP);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<CustomerSIPViewModal>(customerSIP);
            return Response<CustomerSIPViewModal>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<CustomerSIPViewModal>.FailureResponse(Errors.Exception(ex));
        }
    }
}
