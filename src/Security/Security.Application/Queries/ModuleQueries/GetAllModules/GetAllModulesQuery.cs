namespace Security.Application.Queries.ModuleQueries.GetAllModules;

public record GetAllModulesQuery : IRequest<Response<List<ModuleViewModel>>>;
