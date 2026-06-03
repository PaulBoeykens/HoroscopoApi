using HoroscopoApi.Application.Auth.DTOs;

namespace HoroscopoApi.Application.Auth.Services;

public interface IUserService
{
    Task<UserProfileResponse> GetProfileAsync(CancellationToken ct = default);
    Task<UserProfileResponse> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken ct = default);
}
