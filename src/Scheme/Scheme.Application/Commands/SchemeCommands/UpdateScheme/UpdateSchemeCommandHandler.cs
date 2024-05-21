using System.Data;
using AutoMapper;
using MutualFund.Application.Commands.SchemeCommands.UpdateScheme;
using MutualFund.Application.ViewModals.SchemeViewModels;
using Security.Domain.Entities;
using Shared.Domain.Constants;

namespace MutualFund.Application.Commands.SchemeCommands.UpdateScheme;
public class UpdateSchemeCommandHandler : IRequestHandler<UpdateSchemeCommand, Response<SchemeViewModal>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public UpdateSchemeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<SchemeViewModal>> Handle(UpdateSchemeCommand request, CancellationToken cancellationToken)
    {
        try

        {
            var companyRepo = _unitOfWork.Repository<Company>();
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();

            var company = (await companyRepo.GetSingleOrDefaultAsync(x => x.Id == companyId, false, cancellationToken))!;

            var repo = _unitOfWork.Repository<Scheme>();
            var scheme = await repo.GetSingleOrDefaultAsync(x => x.Id == request.Id && x.Company.Id == _currentUserService.CompanyId, false, cancellationToken);
            if (scheme == null)
            {
                return Response<SchemeViewModal>.FailureResponse(Errors.NotFound);
            }

            var newScheme = _mapper.Map<Scheme>(request);
            scheme.Update(newScheme);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Response<SchemeViewModal>.SuccessResponse(_mapper.Map<SchemeViewModal>(scheme));
        }
        catch (Exception ex)
        {
            return Response<SchemeViewModal>.FailureResponse(Errors.Exception(ex));
        }
    }

     
}
