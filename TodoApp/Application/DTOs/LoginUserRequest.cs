namespace TodoApp.Application.DTOs;

public class LoginUserRequest
{
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
}
