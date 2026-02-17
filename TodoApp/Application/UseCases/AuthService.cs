using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;
using BCrypt.Net;

namespace TodoApp.Application.UseCases;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly IJwtTokenService _jwtService;

    public AuthService(IUserRepository userRepo, IJwtTokenService jwtService)
    {
        _userRepo = userRepo;
        _jwtService = jwtService;
    }

    public async Task Register(string username, string password)
    {
        var hash = BCrypt.Net.BCrypt.HashPassword(password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            PasswordHash = hash
        };

        await _userRepo.AddAsync(user);
    }

    public async Task<string> Login(string username, string password)
    {
        var user = await _userRepo.GetByUsernameAsync(username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            throw new Exception("Invalid credentials");

        return _jwtService.GenerateToken(user.Id, user.Username);
    }
}
