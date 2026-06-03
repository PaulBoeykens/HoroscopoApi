using System.IdentityModel.Tokens.Jwt;
using HoroscopoApi.Application.Common.Interfaces;
using HoroscopoApi.Domain.Exceptions;
using Microsoft.AspNetCore.Http;

namespace HoroscopoApi.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int UserId
    {
        get
        {
            // MapInboundClaims=false in JWT Bearer options keeps the original "sub" claim name
            var claim = _httpContextAccessor.HttpContext?.User
                .FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (claim is null || !int.TryParse(claim, out var userId))
                throw new UnauthorizedException("El usuario no está autenticado.");

            return userId;
        }
    }

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}
