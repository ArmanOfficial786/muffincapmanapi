using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Configuration;

namespace Payment.Application;

public static class DependencyInjection
{
    public static void AddPaymentApplication(this IServiceCollection services, IConfiguration configuration)
    {
        _ = services.Configure<PaymentConfig>(configuration.GetSection("PaymentConfig"));
    }
}
