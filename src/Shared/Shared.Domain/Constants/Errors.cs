using Shared.Domain.DTOs;

namespace Shared.Domain.Constants;
public class Errors
{
    public static ErrorDTO GenericError = new("9999", "Unexpected Error has Occured. Contact your Admin.");
    public static ErrorDTO NotFound = new("9100", "Not Found");

    public static ErrorDTO InvalidLogin = new("1000", "Invalid Login");
    public static ErrorDTO UserExists = new("1001", "User Already Exists");
    public static ErrorDTO RoleIsRequired = new("1002", "Please Assign Valid Role");

    public static ErrorDTO RoleExists = new("2000", "Role Already Exists");

    public static ErrorDTO Exception(Exception ex) => new("9998", ex.InnerException?.Message ?? ex.Message);
    public static ErrorDTO Custom(string message) => new("9995", message);
}
