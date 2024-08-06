global using MediatR;
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Mvc;
global using Shared.Domain.DTOs;
global using Workflow.Application.Commands.RequestProcessingCommands;
global using Workflow.Application.Commands.StepRoleCommands.CreateStepRole;
global using Workflow.Application.Commands.StepRoleCommands.DeleteStepRole;
global using Workflow.Application.Commands.StepRoleCommands.UpdateStepRole;
global using Workflow.Application.Commands.StepUserCommands.CreateStepUser;
global using Workflow.Application.Commands.StepUserCommands.DeleteStepUser;
global using Workflow.Application.Commands.StepUserCommands.UpdateStepUser;
global using Workflow.Application.Commands.WorkFlowSetupCommands.CreateWorkflowSetup;
global using Workflow.Application.Commands.WorkFlowSetupCommands.DeleteWorkFlowSetup;
global using Workflow.Application.Commands.WorkFlowStepActionCommands.CreateWorkFlowStepAction;
global using Workflow.Application.Commands.WorkFlowStepActionCommands.DeleteStepAction;
global using Workflow.Application.Commands.WorkFlowStepCommands.CreateWorkFlowStep;
global using Workflow.Application.Commands.WorkFlowStepCommands.DeleteWorkflowStep;
global using Workflow.Application.Queries.SetUp.GetSteps.GetStepById;
global using Workflow.Application.Queries.SetUp.GetWorkflowSetup.GetAllSetup;
global using Workflow.Application.Queries.SetUp.GetWorkflowSetup.GetSetUpByModuleId;
global using Workflow.Application.Queries.SetUp.GetWorkflowSetup.GetSetUpBySetupId;
global using Workflow.Application.ViewModels;
global using Workflow.Application.Queries.VerificationQueries.GetVerificationModuleCount;
global using Workflow.Application.Queries.VerificationQueries.GetVerificationList;
global using Workflow.Application.Queries.VerificationQueries.GetVerificationRequest;


