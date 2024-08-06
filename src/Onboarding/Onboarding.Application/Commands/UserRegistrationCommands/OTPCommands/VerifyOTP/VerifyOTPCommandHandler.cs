namespace Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.VerifyOTP;
public class VerifyOTPCommandHandler : IRequestHandler<VerifyOTPCommand, Response<UserRegistrationQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public VerifyOTPCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<UserRegistrationQueryViewModel>> Handle(VerifyOTPCommand request, CancellationToken cancellationToken)
    {
        try
        {
            bool isOtpValid = true;
            bool forceResend = false;
            var otpRepo = _unitOfWork.Repository<OTP>();
            OTP? CheckOtp = otpRepo
                .GetAll(x => x.UserRegistration.Id == request.regId && x.Status == OTPStatus.Issued, null, x => x.UserRegistration, x => x.UserRegistration.Person, x => x.UserRegistration.Institution).FirstOrDefault();
            if (CheckOtp == null)
            {
                return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.OTPNotAvailable);
            }
            if (CheckOtp.Status != OTPStatus.Issued || CheckOtp.AttemptCount >= 5 || CheckOtp.ExpiresOn < DateTime.UtcNow)
            {
                isOtpValid = false;
                forceResend = true;
            }
            else if (CheckOtp.Otp != request.otp)
            {
                CheckOtp.AttemptCount++;
                if (CheckOtp.AttemptCount >= 5)
                {
                    CheckOtp.UpdateStatus(OTPStatus.Invalid);
                }
                isOtpValid = false;
            }
            else
            {
                CheckOtp.UpdateStatus(OTPStatus.Claimed);
            }
            _ = await _unitOfWork.SaveChangesAsync();
            if (isOtpValid)
            {
                var userVM = _mapper.Map<UserRegistrationQueryViewModel>(CheckOtp.UserRegistration);
                return Response<UserRegistrationQueryViewModel>.SuccessResponse(userVM, "Verified");
            }
            return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.Custom(forceResend ? "Invalid OTP. Please Resend" : "Invalid OTP"));
        }
        catch (Exception ex)
        {
            return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
