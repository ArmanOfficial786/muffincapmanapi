using OpenEnd.Domain.Entities.CancellationEntities;

namespace OpenEnd.Application.ViewModels;
public class SIPCancellationViewModel
{
    public Guid Id { get; set; }

    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<SIPCancellation, SIPCancellationViewModel>()
                 .ForMember(dest => dest.Id, opt => opt.Ignore()); 
                 
        }
    }
}
