namespace OpenEnd.Application.Queries.SIPQueries.GetSIPAmendments;

public record GetSIPAmendmentsQuery(Guid Id) : IRequest<Response<List<SIPAmendmentListViewModel>>>;
