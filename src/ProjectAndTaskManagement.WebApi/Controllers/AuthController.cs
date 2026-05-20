using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Application.Dtos.Authentication;
using ProjectAndTaskManagement.Application.Features.Authentication.Commands.Login;
using ProjectAndTaskManagement.Application.Features.Authentication.Commands.Register;
using ProjectAndTaskManagement.Application.Routes;
using ProjectAndTaskManagement.WebApi.Controllers.Base;

namespace ProjectAndTaskManagement.WebApi.Controllers;


public class AuthController(IMediator mediator) : ApiControllerBase
{
    [HttpPost(ApiRoutes.Auth.Register)]
    public async Task<ActionResult<ApiResponse>> Register([FromBody] RegisterCommand command)
    {
        var result = await mediator.Send(command);

        return HandleResult(result, "User registered successfully");
    }
    
    [HttpPost(ApiRoutes.Auth.Login)]
    public async Task<ActionResult<ApiResponse<LoginResult>>> Login([FromBody] LoginCommand command)
    {
        var result = await mediator.Send(command);

        return HandleResult(result, "Login successful");
    }
}