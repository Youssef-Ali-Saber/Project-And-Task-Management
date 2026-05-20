using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Application.Dtos.Projects;
using ProjectAndTaskManagement.Application.Features.Projects.Commands.CreateProject;
using ProjectAndTaskManagement.Application.Features.Projects.Commands.DeleteProject;
using ProjectAndTaskManagement.Application.Features.Projects.Commands.UpdateProject;
using ProjectAndTaskManagement.Application.Features.Projects.Queries.GetAllProjects;
using ProjectAndTaskManagement.Application.Features.Projects.Queries.GetProjectById;
using ProjectAndTaskManagement.Application.Routes;
using ProjectAndTaskManagement.Domain.Enums;
using ProjectAndTaskManagement.WebApi.Controllers.Base;

namespace ProjectAndTaskManagement.WebApi.Controllers;

[Authorize(Roles = $"{nameof(AppRoles.Admin)},{nameof(AppRoles.User)}")]
[ApiController]
public class ProjectsController(IMediator mediator) : ApiControllerBase
{
    [HttpGet(ApiRoutes.Projects.GetAll)]
    public async Task<ActionResult<ApiResponse<PaginatedList<ProjectResult>>>> GetAll([FromQuery] GetAllProjectsQuery query)
    {
        var result = await mediator.Send(query);

        return HandleResult(result, "Projects retrieved successfully");
    }

    [HttpGet(ApiRoutes.Projects.GetById)]
    public async Task<ActionResult<ApiResponse<ProjectResult>>> GetById([FromRoute] Guid id)
    {
        var result = await mediator.Send(new GetProjectByIdQuery(id));

        return HandleResult(result, "Project retrieved successfully");
    }
    
    [HttpPost(ApiRoutes.Projects.Create)]
    public async Task<ActionResult<ApiResponse<Guid>>> Create([FromBody] CreateProjectCommand command)
    {
        var result = await mediator.Send(command);

        return HandleResult(result, "Project created successfully");
    }

    [HttpPut(ApiRoutes.Projects.Update)]
    public async Task<ActionResult<ApiResponse>> Update([FromBody] UpdateProjectCommand command)
    {
        var result = await mediator.Send(command);

        return HandleResult(result, "Project updated successfully");
    }

    [Authorize(Roles = nameof(AppRoles.Admin))]
    [HttpDelete(ApiRoutes.Projects.Delete)]
    public async Task<ActionResult<ApiResponse>> Delete([FromRoute] Guid id)
    {
        var result = await mediator.Send(new DeleteProjectCommand(id));

        return HandleResult(result, "Project deleted successfully");
    }
}
