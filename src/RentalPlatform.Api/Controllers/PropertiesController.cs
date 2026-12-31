using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Features.Properties.CreateProperty;
using RentalPlatform.Application.Features.Properties.DeleteProperty;
using RentalPlatform.Application.Features.Properties.GetAllProperties;
using RentalPlatform.Application.Features.Properties.GetPropertyDetails;
using RentalPlatform.Application.Features.Properties.MarkPropertyAvailable;

namespace RentalPlatform.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Landlord")]
public class PropertiesController() : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreatePropertyDto dto, [FromServices] CreatePropertyUseCase useCase)
    {
        var createdProperty = await useCase.CreatePropertyAsync(dto);

        return CreatedAtAction(nameof(GetDetails), new { id = createdProperty.Id }, createdProperty);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, [FromServices] DeletePropertyUseCase useCase)
    {
        await useCase.DeletePropertyAsync(id);

        return NoContent();
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> MarkAvailable(int id, [FromServices] MarkPropertyAvailableUseCase useCase)
    {
        await useCase.MarkPropertyAvailableAsync(id);

        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetails(int id, [FromServices] GetPropertyDetailsUseCase useCase)
    {
        var propertyDetails = await useCase.GetPropertyDetailsAsync(id);

        return Ok(propertyDetails);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromServices] GetAllPropertiesUseCase useCase)
    {
        var properties = await useCase.GetPropertiesAsync();

        return Ok(properties);
    }
}