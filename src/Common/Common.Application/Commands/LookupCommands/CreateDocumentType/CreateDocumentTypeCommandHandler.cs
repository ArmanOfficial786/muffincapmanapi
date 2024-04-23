using AutoMapper;
using Common.Application.ViewModel;
using MediatR;
using Shared.Application.Interfaces;
using Shared.Domain.Entities.LookupEntities;

namespace Common.Application.Commands.LookupCommands.CreateDocumentType;
public class CreateDocumentTypeCommandHandler : IRequestHandler<CreateDocumentTypeCommand, LookupViewModel>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateDocumentTypeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<LookupViewModel> Handle(CreateDocumentTypeCommand request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<DocumentType>();

        DocumentType entity = new(request.NameEng, request.NameAlt);

        await repo.InsertAsync(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<LookupViewModel>(entity);
    }
}
