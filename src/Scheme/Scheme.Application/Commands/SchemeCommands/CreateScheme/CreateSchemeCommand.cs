

using MutualFund.Application.ViewModals.SchemeViewModels;
using Security.Domain.Entities;

namespace MutualFund.Application.Commands.SchemeCommands.CreateScheme;

//public class CreateSchemeCommand : IRequest<Response<SchemeViewModal>>
//{

//}


public record CreateSchemeCommand(
                      Company company,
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
