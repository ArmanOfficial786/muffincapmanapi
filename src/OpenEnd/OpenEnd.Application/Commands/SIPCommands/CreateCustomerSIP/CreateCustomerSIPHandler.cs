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
    //public async Task<Response<CustomerSIPViewModal>> Handle(CreateCustomerSIPCommand request, CancellationToken cancellationToken)
    //{
    //    try
    //    {
    //        var schemeCustomerRepo = _unitOfWork.Repository<SchemeCustomer>();
    //        var schemeReg = schemeCustomerRepo.GetById(request.SchemeCustomerId);
    //        if (schemeReg == null)
    //        {
    //            return Response<CustomerSIPViewModal>.FailureResponse(Errors.NotFound);
    //        }

    //        var customerSipRepo = _unitOfWork.Repository<CustomerSIP>();
    //        CustomerSIP entity = new(schemeReg, request.StartDate, request.EndDate, request.SIPType);
    //        await customerSipRepo.InsertAsync(entity);
    //        schemeReg.AddCustomerSIP(entity);
    //        await _unitOfWork.SaveChangesAsync(cancellationToken);           
    //        foreach (var param in request.Parameters)
    //        {

    //            //var CustomerSIPRepo = _unitOfWork.Repository<CustomerSIP>();
    //            //var customerSipReg = CustomerSIPRepo.GetById(param.CustomerSIPId);
    //            //if (customerSipReg == null)
    //            //{
    //            //    return Response<CustomerSIPViewModal>.FailureResponse(Errors.NotFound);
    //            //}

    //            CustomerSIPParameters customerSIPParameter = new(entity.Id, param.SIPParameter, param.Value);
    //            entity.AddCustomerParameterSIP(customerSIPParameter); ;
    //            await _unitOfWork.SaveChangesAsync(cancellationToken);

    //        }
    //        var resp = _mapper.Map<CustomerSIPViewModal>(entity);
    //        return Response<CustomerSIPViewModal>.SuccessResponse(Messages.SavedSuccessfully);
    //    }
    //    catch (Exception ex)
    //    {
    //        return Response<CustomerSIPViewModal>.FailureResponse(Errors.Exception(ex));
    //    }
    //}

    //public async Task<Response<CustomerSIPViewModal>> Handle(CreateCustomerSIPCommand request, CancellationToken cancellationToken)
    //{
    //    try
    //    {
    //        var schemeCustomerRepo = _unitOfWork.Repository<SchemeCustomer>();
    //        var schemeReg = await schemeCustomerRepo.GetByIdAsync(request.SchemeCustomerId); 
    //        if (schemeReg == null)
    //        {
    //            return Response<CustomerSIPViewModal>.FailureResponse(Errors.NotFound);
    //        }

    //        var customerSipRepo = _unitOfWork.Repository<CustomerSIP>();
    //        CustomerSIP entity = new CustomerSIP(schemeReg, request.StartDate, request.EndDate, request.SIPType); 
    //        await customerSipRepo.InsertAsync(entity);
    //       // var schemeCustomerRepo1 = _unitOfWork.Repository<CustomerSIP>();

    //        foreach (var param in request.Parameters)
    //        {
    //            // Guid abc = entity.Id;
    //            //var schemeReg1 = await customerSipRepo.GetByIdAsync(entity.Id);
    //            CustomerSIPParameters customerSIPParameter = new CustomerSIPParameters(entity, param.SIPParameter, param.Value);
    //            entity.AddCustomerParameterSIP(customerSIPParameter);
    //        }

    //        await _unitOfWork.SaveChangesAsync(cancellationToken);


    //        schemeReg.AddCustomerSIP(entity);
    //        await _unitOfWork.SaveChangesAsync(cancellationToken);

    //        var resp = _mapper.Map<CustomerSIPViewModal>(entity);
    //        return Response<CustomerSIPViewModal>.SuccessResponse(resp, Messages.SavedSuccessfully);
    //    }
    //    catch (Exception ex)
    //    {
    //        return Response<CustomerSIPViewModal>.FailureResponse(Errors.Exception(ex));
    //    }
    //}

    public async Task<Response<CustomerSIPViewModal>> Handle(CreateCustomerSIPCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var schemeCustomerRepo = _unitOfWork.Repository<SchemeCustomer>();
            var schemeReg = await schemeCustomerRepo.GetByIdAsync(request.SchemeCustomerId);
            if (schemeReg == null)
            {
                return Response<CustomerSIPViewModal>.FailureResponse(Errors.NotFound);
            }

            var customerSipRepo = _unitOfWork.Repository<CustomerSIP>();
            CustomerSIP entity = new CustomerSIP(schemeReg, request.StartDate, request.EndDate, request.SIPType);
            await customerSipRepo.InsertAsync(entity);

            foreach (var param in request.Parameters)
            {
                CustomerSIPParameters customerSIPParameter = new CustomerSIPParameters(entity, param.SIPParameter, param.Value);
                entity.AddCustomerParameterSIP(customerSIPParameter);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            schemeReg.AddCustomerSIP(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resp = _mapper.Map<CustomerSIPViewModal>(entity);
            return Response<CustomerSIPViewModal>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<CustomerSIPViewModal>.FailureResponse(Errors.Exception(ex));
        }
    }
}
