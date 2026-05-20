using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Application.Dtos.Tasks;
using ProjectAndTaskManagement.Application.Features.Tasks.Commands.CreateTask;
using ProjectAndTaskManagement.Application.Features.Tasks.Commands.DeleteTask;
using ProjectAndTaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;
using ProjectAndTaskManagement.Application.Features.Tasks.Queries.GetTasksByProject;
using ProjectAndTaskManagement.Application.Routes;
using ProjectAndTaskManagement.Domain.Enums;
using ProjectAndTaskManagement.Domain.Enums.Projects;
using ProjectAndTaskManagement.WebApi.Controllers.Base;

namespace ProjectAndTaskManagement.WebApi.Controllers;

[Authorize(Roles = $"{nameof(AppRoles.Admin)},{nameof(AppRoles.User)}")]
[ApiController]
public class TasksController(IMediator mediator) : ApiControllerBase
{
    [HttpPost(ApiRoutes.Tasks.Create)]
    public async Task<ActionResult<ApiResponse<Guid>>> Create([FromBody] CreateTaskCommand command)
    {
        var result = await mediator.Send(command);

        return HandleResult(result, "Task created successfully");
    }

    [HttpPatch(ApiRoutes.Tasks.UpdateStatus)]
    public async Task<ActionResult<ApiResponse>> UpdateStatus([FromRoute] Guid id, [FromQuery] ProjectTaskStatus status)
    {
        var result = await mediator.Send(new UpdateTaskStatusCommand(id, status));

        return HandleResult(result, "Task status updated successfully");
    }

    [Authorize(Roles = nameof(AppRoles.Admin))]
    [HttpDelete(ApiRoutes.Tasks.Delete)]
    public async Task<ActionResult<ApiResponse>> Delete([FromRoute] Guid id)
    {
        var result = await mediator.Send(new DeleteTaskCommand(id));

        return HandleResult(result, "Task deleted successfully");
    }
    

    [HttpGet(ApiRoutes.Tasks.GetByProject)]
    public async Task<ActionResult<ApiResponse<PaginatedList<ProjectTaskResult>>>> GetTasks([FromRoute] Guid projectId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await mediator.Send(new GetTasksByProjectQuery(projectId, pageNumber, pageSize));

        return HandleResult(result, "Tasks retrieved successfully");
    }
}
