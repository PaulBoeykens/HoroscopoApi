using FluentValidation;
using HoroscopoApi.Application.Auth.Services;
using HoroscopoApi.Application.Horoscope.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace HoroscopoApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IHoroscopeService, HoroscopeService>();

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        return services;
    }
}
