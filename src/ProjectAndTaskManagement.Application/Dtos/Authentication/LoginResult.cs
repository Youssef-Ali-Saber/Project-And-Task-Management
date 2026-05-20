namespace ProjectAndTaskManagement.Application.Dtos.Authentication;

public record LoginResult(string Token, string UserName, string Email);