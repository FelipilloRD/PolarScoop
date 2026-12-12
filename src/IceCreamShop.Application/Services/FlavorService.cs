using IceCreamShop.Application.Abstractions;
using IceCreamShop.Application.Dtos;
using IceCreamShop.Application.Mapping;
using IceCreamShop.Domain.Entities;
using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Application.Services;

/// <summary>
/// Servicio de sabores: alta, reposicion y consulta.
/// </summary>
public sealed class FlavorService
{
    private readonly IFlavorRepository _flavors;

    public FlavorService(IFlavorRepository flavors)
    {
        _flavors = flavors;
    }

    // Sobrecarga 1: todos los sabores.
    public Task<List<FlavorDto>> GetFlavorsAsync()
    {
        return GetFlavorsAsync(false);
    }

    // Sobrecarga 2: solo los que tienen existencia.
    public async Task<List<FlavorDto>> GetFlavorsAsync(bool onlyAvailable)
    {
        var flavors = await _flavors.GetAllAsync(onlyAvailable);

        return flavors.Select(flavor => flavor.ToDto()).ToList();
    }

    public async Task<FlavorDto> CreateFlavorAsync(CreateFlavorRequest request)
    {
        var flavor = new Flavor(
            request.Name,
            DtoMapper.ParseFlavorCategory(request.Category),
            request.StockInScoops,
            request.ExtraCost);

        await _flavors.AddAsync(flavor);
        await _flavors.SaveAsync();

        return flavor.ToDto();
    }

    public async Task<FlavorDto> RestockAsync(int id, int scoops)
    {
        var flavor = await _flavors.GetByIdAsync(id) ?? throw new NotFoundException("el sabor", id);

        flavor.Restock(scoops);
        await _flavors.UpdateAsync(flavor);
        await _flavors.SaveAsync();

        return flavor.ToDto();
    }

    public async Task<FlavorDto> ToggleAsync(int id, bool available)
    {
        var flavor = await _flavors.GetByIdAsync(id) ?? throw new NotFoundException("el sabor", id);

        flavor.ToggleAvailability(available);
        await _flavors.UpdateAsync(flavor);
        await _flavors.SaveAsync();

        return flavor.ToDto();
    }
}
