namespace Common.Application.Filter.PersonFilter;
public record FilterKYCCommand : FilterDTO, IRequest<Response<List<PersonQueryViewModel>>>;
