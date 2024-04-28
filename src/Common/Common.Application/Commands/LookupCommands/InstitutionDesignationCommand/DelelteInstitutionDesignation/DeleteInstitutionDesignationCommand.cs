namespace Common.Application.Commands.LookupCommands.InstitutionDesignationCommand.DelelteInstitutionDesignation;
public record DeleteInstitutionDesignationCommand(Guid id) : IRequest<Response<String>>; 
