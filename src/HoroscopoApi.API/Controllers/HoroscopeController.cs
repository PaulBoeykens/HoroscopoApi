using HoroscopoApi.Application.Horoscope.DTOs;
using HoroscopoApi.Application.Horoscope.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HoroscopoApi.API.Controllers;

/// <summary>Consulta de horóscopo, historial y estadísticas.</summary>
[ApiController]
[Route("api/horoscope")]
[Authorize]
[Produces("application/json")]
public class HoroscopeController : ControllerBase
{
    private readonly IHoroscopeService _horoscopeService;

    public HoroscopeController(IHoroscopeService horoscopeService)
    {
        _horoscopeService = horoscopeService;
    }

    /// <summary>
    /// Retorna el horóscopo del día para el signo del usuario autenticado.
    /// Incluye la cantidad de días hasta el próximo cumpleaños.
    /// Usa caché interno para minimizar llamadas a la API externa.
    /// </summary>
    [HttpGet("today")]
    [ProducesResponseType(typeof(HoroscopeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetTodayHoroscope(CancellationToken ct)
    {
        var result = await _horoscopeService.GetTodayHoroscopeAsync(ct);
        return Ok(result);
    }

    /// <summary>Retorna el historial de consultas del usuario autenticado, ordenado por fecha descendente.</summary>
    [HttpGet("history")]
    [ProducesResponseType(typeof(IReadOnlyList<QueryHistoryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHistory(CancellationToken ct)
    {
        var result = await _horoscopeService.GetQueryHistoryAsync(ct);
        return Ok(result);
    }

    /// <summary>Retorna estadísticas globales de los signos más consultados por todos los usuarios.</summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(ZodiacStatsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats(CancellationToken ct)
    {
        var result = await _horoscopeService.GetZodiacStatsAsync(ct);
        return Ok(result);
    }
}
