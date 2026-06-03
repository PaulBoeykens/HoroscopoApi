using HoroscopoApi.Application.Auth.DTOs;
using HoroscopoApi.Application.Common.Interfaces;
using HoroscopoApi.Domain.Exceptions;
using HoroscopoApi.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace HoroscopoApi.Application.Auth.Services;

public class UserService : IUserService
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ICurrentUserService _currentUser;

    public UserService(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        ICurrentUserService currentUser)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _currentUser = currentUser;
    }

    public async Task<UserProfileResponse> GetProfileAsync(CancellationToken ct = default)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == _currentUser.UserId, ct)
            ?? throw new NotFoundException("User", _currentUser.UserId);

        return MapToResponse(user);
    }

    public async Task<UserProfileResponse> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken ct = default)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == _currentUser.UserId, ct)
            ?? throw new NotFoundException("User", _currentUser.UserId);

        if (request.Email is not null && !request.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase))
        {
            if (await _context.Users.AnyAsync(u => u.Email == request.Email && u.Id != user.Id, ct))
                throw new ConflictException($"El email '{request.Email}' ya está en uso.");

            user.UpdateEmail(request.Email);
        }

        if (request.NewPassword is not null)
        {
            if (!_passwordHasher.VerifyPassword(request.CurrentPassword!, user.PasswordHash))
                throw new UnauthorizedException("La contraseña actual es incorrecta.");

            user.UpdatePassword(_passwordHasher.HashPassword(request.NewPassword));
        }

        if (request.BirthDate.HasValue)
        {
            var newSign = ZodiacCalculator.GetSign(request.BirthDate.Value);
            user.UpdateBirthDate(request.BirthDate.Value, newSign);
        }

        await _context.SaveChangesAsync(ct);
        return MapToResponse(user);
    }

    private static UserProfileResponse MapToResponse(Domain.Entities.User user) => new(
        Id: user.Id,
        Username: user.Username,
        Email: user.Email,
        BirthDate: user.BirthDate,
        ZodiacSign: user.ZodiacSign.ToString(),
        CreatedAt: user.CreatedAt,
        UpdatedAt: user.UpdatedAt
    );
}
