namespace Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.VerifyOTP;
public class VerifyOTPCommandHandler : IRequestHandler<VerifyOTPCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    public VerifyOTPCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Response<string>> Handle(VerifyOTPCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var otpRepo = _unitOfWork.Repository<OTP>();
            var CheckOtp = await otpRepo.GetSingleOrDefaultAsync(x => x.Otp == request.otp && x.AttemptCount < 5 && x.Status == OTPStatus.Issued, false, cancellationToken);
            if (CheckOtp == null)
            {
                return Response<string>.FailureResponse(Errors.OTPNotAvailable);
            }
            CheckOtp.AttemptCount++;
            if (CheckOtp.ExpiresOn < DateTime.UtcNow)
            {
                return Response<string>.FailureResponse(Errors.Custom("OTP has expired. Try again!"));
            }
            CheckOtp.UpdateStatus(OTPStatus.Claimed);
            await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Verified");
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }


    }
}
