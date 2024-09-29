using Shared.Domain.Enums;

namespace OpenEnd.Application.ViewModels;

public class CustomerSIPViewModel
{
    public Guid Id { get; set; }
    public SchemeMinViewModel? Scheme { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public SIPIntervalType IntervalType { get; set; }
    public decimal Amount { get; set; }
    public SIPPaymentType? PaymentType { get; set; } // null means payment is done manually
    public string? Payload { get; set; }
    public Status Status { get; set; }
    public VerificationStatus VerificationStatus { get; set; }

    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<CustomerSIP, CustomerSIPViewModel>()
                .ForMember(
                    dest => dest.Scheme,
                    opt => opt.MapFrom(src => src.SchemeCustomer.Scheme)
                );
        }
    }
}
