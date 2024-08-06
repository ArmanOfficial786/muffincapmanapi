using MutualFund.Application.ViewModels.SchemeViewModels;

namespace MutualFund.Application.Commands.SchemeCommands.UpdateScheme;
public class UpdateSchemeCommand : IRequest<Response<SchemeViewModel>>
{
    public Guid Id { get; set; }
    public string? schemeNameEng { get; set; }
    public string? addressEng1 { get; set; }
    public string? addressEng2 { get; set; }
    public string? phoneNumberEng { get; set; }
    public string? schemeNameNp { get; set; }
    public string? addressNp1 { get; set; }
    public string? addressNp2 { get; set; }
    public string? phoneNumberNp { get; set; }
    public string? pan { get; set; }
    public string? email { get; set; }
    public string? image { get; set; }

    public class Mapping : Profile
    {

        public Mapping()
        {
            _ = CreateMap<UpdateSchemeCommand, Scheme>();

        }

    }
}

