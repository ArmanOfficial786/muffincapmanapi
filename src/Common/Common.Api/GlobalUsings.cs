global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Mvc;  
global using MediatR;
global using Common.Application.Queries.Common;  
global using Shared.Domain.DTOs; 
global using Common.Application.Queries.Common.GetMunicipalityById;
global using Common.Application.Queries.Common.GetProvinceById;
global using Common.Application.Queries.Common.ViewModels;
global using Common.Application.Queries.Lookup.DocumentTypeQueries.GetDocumentType;
global using Common.Application.Queries.Lookup.InstitutionDesignationQueries.GetInstitutionDesignation;
global using Common.Application.Queries.Lookup.InstitutionDesignationQueries.GetInstitutionDesignationById;
global using Common.Application.Queries.Lookup.OccupationTypeQueries.GetOccupationType;
global using Common.Application.Queries.Lookup.OccupationTypeQueries.GetOccupationTypeById;
global using Common.Application.Queries.Lookup.RelationTypesQueries.GetRelationType;
global using Common.Application.Queries.Lookup.RelationTypesQueries.GetRelationTypeById;
global using Common.Application.Commands.LookupCommands.OccupationTypeCommand.CreateOccupationType;
global using Common.Application.Commands.LookupCommands.RelationTypeCommand.CreateRelationType;
global using Common.Application.Commands.LookupCommands.OccupationTypeCommand.DeleteOccupationType;
global using Common.Application.Commands.LookupCommands.OccupationTypeCommand.UpdateOccupationType;
global using Common.Application.Commands.LookupCommands.RelationTypeCommand.DeleteRelationType;
global using Common.Application.Commands.LookupCommands.RelationTypeCommand.UpdateRelationType;
global using Common.Application.Commands.LookupCommands.DocumentTypeCommand.CreateDocumentType;
global using Common.Application.Commands.LookupCommands.DocumentTypeCommand.DeleteDocumentType;
global using Common.Application.Commands.LookupCommands.DocumentTypeCommand.UpdateDocumentType;
global using Common.Application.Queries.Lookup.DocumentTypeQueries.GetDocumentTypesById;
global using Shared.Application.ViewModel.CommonViewModel;
global using Common.Application.ViewModel;
global using MediatR;
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Mvc;
global using Shared.Domain.DTOs;



