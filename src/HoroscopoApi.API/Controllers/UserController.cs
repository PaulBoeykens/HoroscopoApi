using FluentValidation;
using HoroscopoApi.Application.Auth.DTOs;
using HoroscopoApi.Application.Auth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HoroscopoApi.API.Controllers;

/// <summary>Gestión del perfil del usuario autenticado.</summary>
[ApiController]
[Route("api/users")]
[Authorize]
[Produces("application/json")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IValidator<UpdateProfileRequest> _validator;

    public UserController(IUserService userService, IValidator<UpdateProfileRequest> validator)
    {
        _userService = userService;
        _validator = validator;
    }

    /// <summary>Retorna el perfil del usuario autenticado.</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserProfileResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProfile(CancellationToken ct)
    {
        var profile = await _userService.GetProfileAsync(ct);
        return Ok(profile);
    }

    /// <summary>Actualiza email, contraseña o fecha de nacimiento. El username no es modificable.</summary>
    [HttpPut("me")]
    [ProducesResponseType(typeof(UserProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request, CancellationToken ct)
    {
        var validation = await _validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            return ValidationProblem();
        }

        var result = await _userService.UpdateProfileAsync(request, ct);
        return Ok(result);
    }
}
