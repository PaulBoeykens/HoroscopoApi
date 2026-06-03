using HoroscopoApi.Domain.Entities;

namespace HoroscopoApi.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
    DateTime GetExpiration();
}
