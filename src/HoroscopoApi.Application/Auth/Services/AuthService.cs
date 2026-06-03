using HoroscopoApi.Application.Auth.DTOs;
using HoroscopoApi.Application.Common.Interfaces;
using HoroscopoApi.Domain.Entities;
using HoroscopoApi.Domain.Exceptions;
using HoroscopoApi.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace HoroscopoApi.Application.Auth.Services;

public class AuthService : IAuthService
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public AuthService(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        IJwtService jwtService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (await _context.Users.AnyAsync(u => u.Username == request.Username, ct))
            throw new ConflictException($"El nombre de usuario '{request.Username}' ya está en uso.");

        if (await _context.Users.AnyAsync(u => u.Email == request.Email, ct))
            throw new ConflictException($"El email '{request.Email}' ya está registrado.");

        var zodiacSign = ZodiacCalculator.GetSign(request.BirthDate);
        var passwordHash = _passwordHasher.HashPassword(request.Password);

        var user = User.Create(request.Username, request.Email, passwordHash, request.BirthDate, zodiacSign);

        _context.Users.Add(user);
        await _context.SaveChangesAsync(ct);

        return BuildResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == request.Username, ct)
            ?? throw new UnauthorizedException("Credenciales inválidas.");

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Credenciales inválidas.");

        return BuildResponse(user);
    }

    private AuthResponse BuildResponse(User user) => new(
        Token: _jwtService.GenerateToken(user),
        Username: user.Username,
        Email: user.Email,
        ZodiacSign: user.ZodiacSign.ToString(),
        ExpiresAt: _jwtService.GetExpiration()
    );
}
