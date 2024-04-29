using System.Linq.Expressions;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Security.Application.Commands.UserCommands.CreateUser;
using Security.Application.ViewModels;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Domain.Constants;
using Shared.Domain.DTOs;

namespace Common.Application.Commands.Lookup;
public class CreateDocumentTypeCommandHandler : IRequestHandler<CreateUserCommand, Response<UserViewModel>>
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

    public async Task<Response<UserViewModel>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<User>();
            var companyRepo = _unitOfWork.Repository<Company>();
            var branchRepo = _unitOfWork.Repository<Branch>();

            User? entryBy = null;
            int companyId = _currentUserService.CompanyId ?? 1;
            Company company = companyRepo.GetById(companyId)!;

            Branch branch = branchRepo.GetById(request.Branch)!;

            if (_currentUserService.UserInfo != null)
            {
                entryBy = userRepo.GetById(_currentUserService.UserInfo.Id);
            }

            User user = new(company, request.UserName, request.FirstName, request.MiddleName, request.LastName, request.Email, request.Contact, entryBy);
            user.AddToBranch(branch);
            var result = await _userManager.CreateAsync(user, "Test@123");
            if (!result.Succeeded)
            {
                return Response<UserViewModel>.FailureResponse(result.Errors.Select(err => Errors.Custom(err.Code + ": " + err.Description)).ToArray());
            }

            var userVM = _mapper.Map<UserViewModel>(user);
            await _unitOfWork.SaveChangesAsync();
            return Response<UserViewModel>.SuccessResponse(userVM);
        }
        catch (Exception ex)
        {
            return Response<UserViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
