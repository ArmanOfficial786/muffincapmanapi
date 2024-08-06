using AutoMapper;
using MutualFund.Domain.Entities.SchemeEntities;
using OpenEnd.Application.ViewModals.UnitTranscation;
using OpenEnd.Domain.Entities.CustomerEntites;
using OpenEnd.Domain.Entities.TransactionEntities;
using Shared.Application.Interfaces;

namespace OpenEnd.Application.Commands.UnitTranscationCommands;
public class CreateUnitTranscationHandler : IRequestHandler<CreateUnitTranscationCommand, Response<UnitTranscationViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public CreateUnitTranscationHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<UnitTranscationViewModel>> Handle(CreateUnitTranscationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var schemeRepo = _unitOfWork.Repository<Scheme>();
            var scheme = await schemeRepo.GetByIdAsync(request.SchemeId);
            if (scheme == null)
            {
                return Response<UnitTranscationViewModel>.FailureResponse(Errors.NotFound);
            }

            var schemeCustomerRepo = _unitOfWork.Repository<SchemeCustomer>();
            var customerRepo = _unitOfWork.Repository<Customer>();
            var customer = await customerRepo.GetByIdAsync(request.CustomerId);
            if (customer == null)
            {
                return Response<UnitTranscationViewModel>.FailureResponse(Errors.NotFound);
            }
            var existingSchemeCustomer = await schemeCustomerRepo.GetSingleOrDefaultAsync(sc => sc.Scheme.Id == request.SchemeId && sc.CustomerId == request.CustomerId, false);

            if (existingSchemeCustomer == null)
            {
                var newSchemeCustomer = new SchemeCustomer(
                    scheme,
                    request.TotalUnits,
                    request.IsDREP,
                    request.CustomerId
                );

                schemeCustomerRepo.Insert(newSchemeCustomer);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                existingSchemeCustomer = newSchemeCustomer;
            }

            var unitTransactionRepo = _unitOfWork.Repository<UnitTransaction>();
            var unitTransaction = new UnitTransaction(existingSchemeCustomer, request.TransactionSource, new List<UnitTransactionDetail>(), request.TransactionDate);

            foreach (var detail in request.UnitTransactionDetails)
            {
                var unitTransactionDetail = new UnitTransactionDetail(unitTransaction, detail.TransactionType, detail.Unit, detail.Amount);
                unitTransaction.UnitTransactionDetails.Add(unitTransactionDetail);
            }

            unitTransactionRepo.Insert(unitTransaction);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<UnitTranscationViewModel>(unitTransaction);
            return Response<UnitTranscationViewModel>.SuccessResponse(response, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<UnitTranscationViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}




