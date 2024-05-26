global using System.Text.Json.Serialization;
global using AutoMapper;
global using FluentValidation;
global using MediatR;
global using Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.CreatePersonAddress;
global using Onboarding.Domain.Entities;
global using Onboarding.Domain.Entities.InstitutionEntities;
global using Onboarding.Domain.Entities.PersonEntities;
global using Security.Domain.Enums;
global using Shared.Application.Interfaces;
global using Shared.Application.ViewModel.CommandViewModels;
global using Shared.Application.ViewModel.CommandViewModels.PersonViewModels;
global using Shared.Application.ViewModel.QueryViewModels;
global using Shared.Application.ViewModel.QueryViewModels.InstitutionViewModels;
global using Shared.Application.ViewModel.QueryViewModels.PersonViewModels;
global using Shared.Domain.Constants;
global using Shared.Domain.DTOs;
global using Shared.Domain.Entities.CommonEntities;
global using Shared.Domain.Entities.LookupEntities;
global using Shared.Domain.Enums;
global using Shared.Application.ViewModel.CommandViewModels.PersonViewModels.Relative;
global using Onboarding.Application.Common.Behaviors;
global using System.Reflection;
global using Microsoft.Extensions.DependencyInjection;


