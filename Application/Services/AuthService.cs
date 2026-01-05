using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordService _passwordService;

    public AuthService(
        IUserRepository userRepository,
        IJwtService jwtService,
        IPasswordService passwordService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _passwordService = passwordService;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        // Check if user already exists
        var existingUser = await _userRepository.GetByEmailAsync(request.Email);
        if (existingUser != null)
        {
            return null;
        }

        // Hash password
        var hashedPassword = _passwordService.HashPassword(request.Password);

        // Create new user
        var user = new User
        {
            Email = request.Email,
            Name = request.Name,
            FavoriteBreed = request.FavoriteBreed,
            Avatar = request.Avatar,
            Password = hashedPassword
        };

        var createdUser = await _userRepository.CreateAsync(user);

        // Generate token
        var token = _jwtService.GenerateToken(createdUser);

        return new AuthResponse
        {
            Token = token,
            User = new UserDto
            {
                Id = createdUser.Id!,
                Email = createdUser.Email,
                Name = createdUser.Name,
                FavoriteBreed = createdUser.FavoriteBreed,
                Avatar = createdUser.Avatar
            }
        };
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null)
        {
            return null;
        }

        // Verify password
        if (!_passwordService.VerifyPassword(request.Password, user.Password))
        {
            return null;
        }

        // Generate token
        var token = _jwtService.GenerateToken(user);

        return new AuthResponse
        {
            Token = token,
            User = new UserDto
            {
                Id = user.Id!,
                Email = user.Email,
                Name = user.Name,
                FavoriteBreed = user.FavoriteBreed,
                Avatar = user.Avatar
            }
        };
    }
}
