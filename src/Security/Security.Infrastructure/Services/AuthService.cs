using System.Web;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Security.Application.Interfaces;
using Security.Application.ViewModels;
using Security.Domain.Entities;
using Security.Domain.Events;
using Shared.Application;
using Shared.Application.Configuration;
using Shared.Application.Interfaces;
using Shared.Domain.Constants;
using Shared.Domain.DTOs;
using UserVM = Security.Application.ViewModels.AuthUser;

namespace Security.Infrastructure.Services;
public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly ITokenClaimsService _tokenClaimService;
    private readonly IMediator _mediator;
    private readonly MailConfig _mailConfig;

    public AuthService(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        ITokenClaimsService tokenClaimService,
        IMediator mediator,
        IOptions<MailConfig> mailOptions
    )
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenClaimService = tokenClaimService;
        _mediator = mediator;
        _mailConfig = mailOptions.Value;
    }

    public async Task<Response<string>> ForgotPassword(string username)
    {
        try
        {
            User? user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == username);
            user ??= await _userManager.FindByEmailAsync(username);
            if(user != null)
            {
                string token = await _userManager.GeneratePasswordResetTokenAsync(user);
                string encodedToken = HttpUtility.UrlEncode(token);
                string encodedEmail = HttpUtility.UrlEncode(user.Email ?? string.Empty);
                var evt = new PasswordResetEvent(
                    user.FullName!, 
                    user.UserName, 
                    user.Email!, 
                    _mailConfig.OfficeURL + string.Format(_mailConfig.OfficeResetPasswordUrl, encodedToken, encodedEmail)
                );
                await _mediator.Publish(evt);
            }
            return Response<string>.SuccessResponse("Password reset link sent.");
        }
        catch(Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }

    public async Task<AuthResponse> Login(string username, string password, int companyId)
    {
        try
        {
            var result = await _signInManager.PasswordSignInAsync(username, password, false, lockoutOnFailure: false);
            if (!result.Succeeded)
            {
                return AuthResponse.Failure();
            }

            var user = await _userManager.Users
                .Where(user => user.UserStatuses.Any(s => !s.ToDate.HasValue || s.ToDate.Value > DateTime.UtcNow))
                .Include(user => user.Company)
                .Include(user => user.BranchUsers)
                    .ThenInclude(bu => bu.Branch)
                        .ThenInclude(b => b.Agent)
                .SingleOrDefaultAsync(user => user.UserName == username);

            if (user == null)
            {
                return AuthResponse.Failure();
            }

            var roles = await _userManager.GetRolesAsync(user);
            TokenInfo tokenInfo = new(user.Id, user.UserName, user.FullName, user.Email, user.Company.Id,
                    user.BranchUsers.Single(bu => bu.ToDate == null).Branch.Agent.Id.ToString(),
                    user.BranchUsers.Single(bu => bu.ToDate == null).Branch.Id.ToString(), null, roles);

            var token = _tokenClaimService.GetToken(tokenInfo);
            var userVM = new UserVM(user!.FullName, user.Email, user.UserName);
            return AuthResponse.SuccessResponse(userVM, token);
        }
        catch
        {
            return AuthResponse.Failure();
        }
    }

    public async Task<Response<string>> ResetPassword(string token, string password, string? username)
    {
        try
        {
            if (username == null)
            {
                return Response<string>.FailureResponse(Errors.PasswordResetFailed);
            }
            User? user = await _userManager.FindByEmailAsync(username);
            if (user == null)
            {
                return Response<string>.FailureResponse(Errors.PasswordResetFailed);
            }
            SignInResult signInResult = await _signInManager.PasswordSignInAsync(user, password, false, false);
            if(signInResult.Succeeded)
            {
                return Response<string>.FailureResponse(Errors.CannotUsePrevPassword);
            }
            IdentityResult result = await _userManager.ResetPasswordAsync(user, token, password);
            if (!result.Succeeded)
            {
                if(result.Errors.First().Code == "InvalidToken")
                {
                    return Response<string>.FailureResponse(Errors.Custom("Token expired. Please request another."));
                }
                ErrorDTO[] errs = result.Errors.Select(e => Errors.Custom(e.Description)).ToArray();
                return Response<string>.FailureResponse(errs);
            }
            return Response<string>.SuccessResponse(Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }

    public async Task<Response<string>> SetPassword(string token, string password, string? username)
    {
        try
        {
            if(username == null)
            {
                return Response<string>.FailureResponse(Errors.PasswordResetFailed);
            }
            User? user = await _userManager.FindByEmailAsync(username);
            if (user == null || await _userManager.HasPasswordAsync(user))
            {
                return Response<string>.FailureResponse(Errors.PasswordResetFailed);
            }
            IdentityResult result = await _userManager.ResetPasswordAsync(user, token, password);
            if(!result.Succeeded)
            {
                if (result.Errors.First().Code == "InvalidToken")
                {
                    return Response<string>.FailureResponse(Errors.Custom("Token expired. Please request another."));
                }
                ErrorDTO[] errs = result.Errors.Select(e => Errors.Custom(e.Description)).ToArray();
                return Response<string>.FailureResponse(errs);
            }
            return Response<string>.SuccessResponse(Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
