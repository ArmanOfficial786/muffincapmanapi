using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Security.Application.Commands.UserCommands.CreateUser;
using Security.Application.ViewModels;
using Security.Domain.Entities;
using Shared.Application.Interfaces;

namespace Common.Application.Commands.Lookup;
public class CreateDocumentTypeCommandHandler : IRequestHandler<CreateUserCommand, UserViewModel>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly UserManager<User> _userManager;
    public CreateDocumentTypeCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService,
        UserManager<User> userManager
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
        _userManager = userManager;
    }

    public async Task<UserViewModel> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var userRepo = _unitOfWork.Repository<User>();
        var companyRepo = _unitOfWork.Repository<Company>();

        User? entryBy = null;
        int companyId = _currentUserService.CompanyId ?? 1;
        Company company = companyRepo.GetById(companyId)!;

        if (_currentUserService.UserInfo != null)
        {
            entryBy = userRepo.GetById(_currentUserService.UserInfo.Id);
        }

        User user = new(company, request.UserName, request.FirstName, request.MiddleName, request.LastName, request.Email, entryBy);
        var result = await _userManager.CreateAsync(user, "test@123");

        return _mapper.Map<UserViewModel>(user);
    }
}
