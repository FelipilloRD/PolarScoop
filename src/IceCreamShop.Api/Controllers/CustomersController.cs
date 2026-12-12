using IceCreamShop.Application.Dtos;
using IceCreamShop.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace IceCreamShop.Api.Controllers;

/// <summary>
/// Clientes: listado, alta y cambio de nivel de fidelidad.
/// </summary>
[ApiController]
[Route("api/customers")]
public sealed class CustomersController : ControllerBase
{
    private readonly CustomerService _customerService;

    public CustomersController(CustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CustomerDto>>> GetAll([FromQuery] string? term)
    {
        return Ok(await _customerService.GetCustomersAsync(term));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerDto>> GetById(int id)
    {
        return Ok(await _customerService.GetCustomerAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create([FromBody] CreateCustomerRequest request)
    {
        var customer = await _customerService.CreateCustomerAsync(request);

        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    [HttpPatch("{id:int}/level")]
    public async Task<ActionResult<CustomerDto>> Upgrade(int id, [FromQuery] string level)
    {
        return Ok(await _customerService.UpgradeAsync(id, level));
    }
}
