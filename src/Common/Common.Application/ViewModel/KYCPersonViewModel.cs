using Shared.Domain.Enums;

namespace Common.Application.ViewModel;
public record KYCPersonViewModel
{
    public Guid Id { get; set; }
    public string FirstName { get; init; }
    public string? MiddleName { get; init; }
    public string LastName { get; init; }
    public Gender Gender { get; init; }
    public DateOnly Dob { get; init; }
    public string? Photo { get; init; }
    public List<KYCContactViewModel>? ContactInfos { get; init; } = [];

    public KYCPersonViewModel(
        Guid id,
        string firstname,
        string middleName,
        string lastName,
        Gender gender,
        DateOnly dob,
        string photo,
        List<KYCContactViewModel> contactInfos
    )
    {
        Id = id;
        FirstName = firstname;
        MiddleName = middleName;
        LastName = lastName;
        Gender = gender;
        Dob = dob;
        Photo = photo;
        ContactInfos = contactInfos;
    }
}
