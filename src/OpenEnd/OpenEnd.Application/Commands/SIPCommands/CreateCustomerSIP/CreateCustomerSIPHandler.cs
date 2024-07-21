using System.Threading;
using AutoMapper;
using Common.Domain.Entities.InstitutionEntities;
using Common.Domain.Entities.PersonEntities;
using MediatR;
using MutualFund.Domain.Entities.SchemeEntities;
using Onboarding.Domain.Entities.PersonEntities;
using OpenEnd.Domain.Entities.CustomerEntites;
using OpenEnd.Domain.Entities.SIPEntities;
using OpenEnd.Domain.Enums.SIP;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Domain.Constants;
using Shared.Domain.DTOs;
using Shared.Domain.Entities.CommonEntities;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
        var schemeRepo = _unitOfWork.Repository<Scheme>();
        var scheme = await schemeRepo.GetByIdAsync(request.SchemeId);
        if (scheme == null)
        {
            return Response<CustomerSIPViewModal>.FailureResponse(Errors.NotFound);
        }

        var schemeCustomerRepo = _unitOfWork.Repository<SchemeCustomer>();
        var existingSchemeCustomer = await schemeCustomerRepo
            .GetSingleOrDefaultAsync(sc => sc.Scheme.Id == request.SchemeId && sc.CustomerId == request.CustomerId);

        if (existingSchemeCustomer == null)
        {
            var schemeCustomer = new SchemeCustomer(
                scheme,
                request.TotalUnits,
                request.IsDREP,
                request.CustomerId);

            await schemeCustomerRepo.InsertAsync(schemeCustomer);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            existingSchemeCustomer = schemeCustomer;
        }

        var schemeCustomerId = existingSchemeCustomer.Id;

        var customerSipRepo = _unitOfWork.Repository<CustomerSIP>();
        var customerSIPParametersRepo = _unitOfWork.Repository<CustomerSIPParameters>();

        foreach (var sipDto in request.CustomerSIPs)
        {
            var existingCustomerSIP = await customerSipRepo
                .GetSingleOrDefaultAsync(csip => csip.SchemeCustomerId == schemeCustomerId &&
                                                  csip.StartDate == sipDto.StartDate &&
                                                  csip.SIPType == sipDto.SIPType);

            if (existingCustomerSIP == null)
            {
                var customerSIP = _mapper.Map<CustomerSIP>(sipDto);
                customerSIP.SchemeCustomerId = schemeCustomerId;
                await customerSipRepo.InsertAsync(customerSIP);
                existingCustomerSIP = customerSIP;
            }

            foreach (var paramDto in sipDto.Parameters)
            {
                var existingParam = await customerSIPParametersRepo
                    .GetSingleOrDefaultAsync(param => param.CustomerSIPId == existingCustomerSIP.Id &&
                                                      param.SIPParameter == paramDto.SIPParameter);

                if (existingParam == null)
                {
                    var customerSIPParameter = _mapper.Map<CustomerSIPParameters>(paramDto);
                    customerSIPParameter.CustomerSIPId = existingCustomerSIP.Id;
                    await customerSIPParametersRepo.InsertAsync(customerSIPParameter);
                }
            }
        }
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        var result = await schemeCustomerRepo
            .GetSingleOrDefaultAsync(sc => sc.Id == schemeCustomerId);

        var response = _mapper.Map<CustomerSIPViewModal>(result);
        return Response<CustomerSIPViewModal>.SuccessResponse(response);
    }

}










