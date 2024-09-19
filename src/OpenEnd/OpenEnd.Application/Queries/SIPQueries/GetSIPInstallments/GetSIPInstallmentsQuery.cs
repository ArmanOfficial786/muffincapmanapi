namespace OpenEnd.Application.Queries.SIPQueries.GetSIPInstallments;

public record GetSIPInstallmentsQuery(Guid Id) : IRequest<Response<List<SIPInstallmentViewModel>>>;
