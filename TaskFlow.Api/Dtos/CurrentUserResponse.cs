namespace TaskFlow.Api.Dtos;

public record CurrentUserResponse(string? Name, string? UserId, string[] Roles, string[] Permissions);
