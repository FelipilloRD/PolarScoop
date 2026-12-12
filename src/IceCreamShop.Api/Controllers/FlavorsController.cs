using IceCreamShop.Api.Security;
using IceCreamShop.Application.Dtos;
using IceCreamShop.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace IceCreamShop.Api.Controllers;

/// <summary>
/// Sabores: listado, alta, reposicion y disponibilidad.
/// </summary>
[ApiController]
[Route("api/flavors")]
public sealed class FlavorsController : ControllerBase
{
    private readonly FlavorService _flavorService;

    public FlavorsController(FlavorService flavorService)
    {
        _flavorService = flavorService;
    }

    [HttpGet]
    public async Task<ActionResult<List<FlavorDto>>> GetAll([FromQuery] bool onlyAvailable = false)
    {
        return Ok(await _flavorService.GetFlavorsAsync(onlyAvailable));
    }

    [ManagerOnly]
    [HttpPost]
    public async Task<ActionResult<FlavorDto>> Create([FromBody] CreateFlavorRequest request)
    {
        var flavor = await _flavorService.CreateFlavorAsync(request);

        return CreatedAtAction(nameof(GetAll), new { id = flavor.Id }, flavor);
    }

    [ManagerOnly]
    [HttpPost("{id:int}/restock")]
    public async Task<ActionResult<FlavorDto>> Restock(int id, [FromBody] RestockFlavorRequest request)
    {
        return Ok(await _flavorService.RestockAsync(id, request.Scoops));
    }

    [ManagerOnly]
    [HttpPatch("{id:int}/availability")]
    public async Task<ActionResult<FlavorDto>> SetAvailability(int id, [FromQuery] bool available)
    {
        return Ok(await _flavorService.ToggleAsync(id, available));
    }
}
