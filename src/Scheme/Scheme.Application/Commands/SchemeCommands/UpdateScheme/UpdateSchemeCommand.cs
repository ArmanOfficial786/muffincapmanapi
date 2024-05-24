using MutualFund.Application.ViewModals.SchemeViewModels;
using Security.Domain.Entities;

namespace MutualFund.Application.Commands.SchemeCommands.UpdateScheme;
public record UpdateSchemeCommand(
                      Guid Id,
                      string schemeNameEng,
                      string addressEng1,
                      string addressEng2,
                      string phoneNumberEng,
                      string schemeNameNp,
                      string addressNp1,
                      string addressNp2,
                      string phoneNumberNp,
                      string email,
                      string image
) : IRequest<Response<SchemeViewModal>>;

