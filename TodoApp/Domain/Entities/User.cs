namespace TodoApp.Domain.Entities;

public class User
{
    public Guid Id { get; set; } // Use Guid for Id
    public string Username { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
}
