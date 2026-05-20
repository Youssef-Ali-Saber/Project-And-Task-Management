using System.Collections.Generic;

namespace ProjectAndTaskManagement.Application.Common.Models;

public class ApiResponse
{
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
    public List<string>? Errors { get; set; }

    public static ApiResponse Success(string? message = null) => new() 
    { 
        IsSuccess = true, 
        Message = message 
    };

    public static ApiResponse<T> Success<T>(T data, string? message = null) => ApiResponse<T>.Success(data, message);

    public static ApiResponse Failure(IEnumerable<string> errors, string? message = null) => new() 
    { 
        IsSuccess = false, 
        Errors = [.. errors], 
        Message = message 
    };

    public static ApiResponse Failure(string error, string? message = null) => new() 
    { 
        IsSuccess = false, 
        Errors = [error], 
        Message = message 
    };
}

public class ApiResponse<T>
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public List<string>? Errors { get; set; }

    public static ApiResponse<T> Success(T data, string? message = null) => new() 
    { 
        IsSuccess = true, 
        Data = data, 
        Message = message 
    };

    public static ApiResponse<T> Failure(IEnumerable<string> errors, string? message = null) => new() 
    { 
        IsSuccess = false, 
        Errors = [.. errors], 
        Message = message 
    };

    public static ApiResponse<T> Failure(string error, string? message = null) => new() 
    { 
        IsSuccess = false, 
        Errors = [error], 
        Message = message 
    };
}
