using MutualFund.Application.ViewModels.SchemeViewModels;

namespace MutualFund.Application.Commands.SchemeCommands.CreateScheme;


public record CreateSchemeCommand(
                      string schemeNameEng,
                      string addressEng1,
                      string addressEng2,
                      string phoneNumberEng,
                      string schemeNameNp,
                      string addressNp1,
                      string addressNp2,
                      string phoneNumberNp,
                      string Pan,
                      string email,
                      string image
) : IRequest<Response<SchemeViewModel>>;
