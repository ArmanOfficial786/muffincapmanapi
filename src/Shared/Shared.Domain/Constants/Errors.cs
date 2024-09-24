using Shared.Domain.DTOs;

namespace Shared.Domain.Constants;

public class Errors
{
    #region Common
    public static ErrorDTO GenericError =
        new("9999", "Unexpected Error has Occured. Contact your Admin.");
    public static ErrorDTO NotFound = new("9100", "Not Found");
    public static ErrorDTO InvalidScheme = new("9101", "Please provide Valid SchemeId");
    public static ErrorDTO InvalidCountry = new("9101", "Please provide Valid CountryCode");
    public static ErrorDTO InvalidOccupation = new("9102", "Please provide Valid Occupation Type");
    public static ErrorDTO InvalidDocument = new("9103", "Please provide Valid Document Type");
    public static ErrorDTO InvalidRelationType = new("9104", "Please provide Valid Relation Type");
    public static ErrorDTO InvalidInstitution =
        new("9105", "Please provide Valid Institution Designation");
    public static ErrorDTO PasswordResetFailed = new("9106", "Password Reset Failed");
    #endregion

    #region SIP
    public static ErrorDTO SIPCancellationPending =
        new("8100", "A previous SIP Cancellation Request is still pending");
    #endregion

    public static ErrorDTO InvalidLogin = new("1000", "Invalid Login");
    public static ErrorDTO UserExists = new("1001", "User Already Exists");
    public static ErrorDTO RoleIsRequired = new("1002", "Please Assign Valid Role");
    public static ErrorDTO BranchIsRequired = new("1003", "Please Assign Valid Branch");
    public static ErrorDTO CannotUsePrevPassword =
        new("1004", "Please choose a different password than the one you're currently using.");

    public static ErrorDTO RoleExists = new("2000", "Role Already Exists");

    public static ErrorDTO AgentNotFoundForBranch = new("3000", "Provided Agent Not Found");
    public static ErrorDTO AgentRoleNotFoundForBranch = new("3001", "Provided Role(s) Not Found");
    public static ErrorDTO AgentRoleInvalidForBranch =
        new("3002", "Provided Role(s) Not Available for This Branch");

    public static ErrorDTO ParentCitizenshipRequired =
        new("4000", "Parent Citizenship is required in case of Minor");
    public static ErrorDTO ProvinceAndMunicipalityRequired =
        new("4001", "Province and Municipality is required");
    public static ErrorDTO OTPNotAvailable =
        new("4002", "OTP not available, Please Request for OTP");
    public static ErrorDTO BOIDAlreadyExists =
        new("4003", "This BOID is already a registered user");

    public static ErrorDTO InvalidAction = new("5000", "Invalid Action");

    public static ErrorDTO Exception(Exception ex) =>
        new("9998", ex.InnerException?.Message ?? ex.Message);

    public static ErrorDTO Custom(string message) => new("9995", message);
}
