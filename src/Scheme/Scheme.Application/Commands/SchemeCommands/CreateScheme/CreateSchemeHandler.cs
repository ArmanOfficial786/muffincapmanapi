using MutualFund.Application.ViewModals.SchemeViewModels;
using Shared.Application.ViewModel.CommonViewModels;
using Shared.Domain.Constants;
using Shared.Domain.Entities.LookupEntities;

namespace MutualFund.Application.Commands.SchemeCommands.CreateScheme;

public class CreateSchemeHandler : IRequestHandler<CreateSchemeCommand, Response<SchemeViewModal>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateSchemeHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<SchemeViewModal>> Handle(CreateSchemeCommand request, CancellationToken cancellationToken)
    {
        try
        {

            var repo = _unitOfWork.Repository<Scheme>();
            if (repo==null) {
                return Response<SchemeViewModal>.FailureResponse(Errors.NotFound);
            }
          
            Scheme entity = new(request.schemeNameEng, request.addressEng1, request.addressEng2, request.phoneNumberEng, request.schemeNameNp, request.addressNp1, request.addressNp2, request.phoneNumberNp, request.email, request.image);
            await repo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<SchemeViewModal>(entity);
            return Response<SchemeViewModal>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }

        catch (Exception ex)
        {
            return Response<SchemeViewModal>.FailureResponse(Errors.Exception(ex));
        }
    }
}
