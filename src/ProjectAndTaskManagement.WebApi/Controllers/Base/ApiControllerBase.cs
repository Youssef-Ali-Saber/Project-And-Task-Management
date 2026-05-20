using Microsoft.AspNetCore.Mvc;
using ProjectAndTaskManagement.Application.Common.Models;

namespace ProjectAndTaskManagement.WebApi.Controllers.Base;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult<ApiResponse<T>> HandleResult<T>(Result<T> result, string successMessage)
    {
        if (!result.IsSuccess)
            return BadRequest(ApiResponse.Failure(result.Errors));

        return Ok(ApiResponse.Success(result.Value, successMessage));
    }
    protected ActionResult<ApiResponse> HandleResult(Result result, string successMessage)
    {
        if (!result.IsSuccess)
            return BadRequest(ApiResponse.Failure(result.Errors));

        return Ok(ApiResponse.Success(successMessage));
    }
}