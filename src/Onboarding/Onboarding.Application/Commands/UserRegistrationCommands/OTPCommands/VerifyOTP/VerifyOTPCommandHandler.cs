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
            bool isOtpValid = true;
            bool forceResend = false;
            var otpRepo = _unitOfWork.Repository<OTP>();
            OTP? CheckOtp = await otpRepo
                .GetSingleOrDefaultAsync(x => x.UserRegistration.Id == request.regId, false, cancellationToken);
            if (CheckOtp == null)
            {
                return Response<string>.FailureResponse(Errors.OTPNotAvailable);
            }
            if (CheckOtp.Status != OTPStatus.Issued || CheckOtp.AttemptCount >= 5 || CheckOtp.ExpiresOn < DateTime.UtcNow)
            {
                isOtpValid = false;
                forceResend = true;
            }
            else if (CheckOtp.Otp != request.otp)
            {
                CheckOtp.AttemptCount++;
                isOtpValid = false;
            }
            else
            {
                CheckOtp.UpdateStatus(OTPStatus.Claimed);
            }
            await _unitOfWork.SaveChangesAsync();
            if (isOtpValid)
            {
                return Response<string>.SuccessResponse("Verified");
            }
            return Response<string>.FailureResponse(Errors.Custom(forceResend ? "Invalid OTP. Please Resend" : "Invalid OTP"));
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
