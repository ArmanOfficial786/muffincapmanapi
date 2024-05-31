using System.Security.Cryptography;

namespace Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.GenerateOTP;
public record GenerateOTPCommand(Guid userId, OtpType otpType, string otpcontact) : IRequest<Response<string>>;

public class GenerateOTPCommandHandler : IRequestHandler<GenerateOTPCommand, Response<string>>
{
    private readonly RandomNumberGenerator rng = RandomNumberGenerator.Create();
    private readonly IUnitOfWork _unitOfWork;
    public GenerateOTPCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Response<string>> Handle(GenerateOTPCommand request, CancellationToken cancellationToken)
    {
        try
        {

        var bytes = new byte[4];
        rng.GetBytes(bytes);
        var generatedOTP = BitConverter.ToUInt16(bytes, 0).ToString().Substring(0, 4);
        await Task.Delay(0);
        var otpRepo = _unitOfWork.Repository<OTP>();
        var userRepo = _unitOfWork.Repository<UserRegistration>();
        var user = userRepo.GetById(request.userId);
        if(user == null)
        {
            return Response<string>.FailureResponse(Errors.NotFound);
        }
        OTP? entity = new(generatedOTP, 0, 0, DateTime.UtcNow, DateTime.UtcNow.AddMinutes(30), user);
        otpRepo.Insert(entity);
        _unitOfWork.SaveChanges();
        return Response<string>.SuccessResponse(generatedOTP);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
