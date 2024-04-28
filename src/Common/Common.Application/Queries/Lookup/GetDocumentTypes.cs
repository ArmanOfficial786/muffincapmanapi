using AutoMapper;
using AutoMapper.QueryableExtensions;
using Common.Application.ViewModel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared.Application.Interfaces;
using Shared.Domain.Entities.LookupEntities;

namespace Common.Application.Queries.Lookup;

public record GetDocuementTypesQuery : IRequest<List<LookupViewModel>>;

public class GetDocumentTypesQueryHandler : IRequestHandler<GetDocuementTypesQuery, List<LookupViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetDocumentTypesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<LookupViewModel>> Handle(GetDocuementTypesQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<DocumentType>();
        return await repo.GetAll().ProjectTo<LookupViewModel>(_mapper.ConfigurationProvider).ToListAsync();
    }
}
