using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Features.PropertyListings.CreateListing;
using RentalPlatform.Application.Features.PropertyListings.GetListingDetails;
using RentalPlatform.Application.Features.PropertyListings.GetListings;
using RentalPlatform.Application.Features.PropertyListings.PermanentWithdrawListing;
using RentalPlatform.Application.Features.PropertyListings.RepublishListing;
using RentalPlatform.Application.Features.PropertyListings.SendForReview;
using RentalPlatform.Application.Features.PropertyListings.TemporaryWithdrawListing;
using RentalPlatform.Application.Features.PropertyListings.UpdateListing;

namespace RentalPlatform.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Landlord")]
public class ListingsController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateListingDto dto, [FromServices] CreateListingUseCase useCase)
    {
        var createdListing = await useCase.CreateListingAsync(dto);

        return CreatedAtAction(nameof(GetDetails), new { id = createdListing.Id }, createdListing);
    }

    [HttpPatch("{id}/permanent-withdrawal")]
    public async Task<IActionResult> PermanentWithdraw(int id, [FromServices] PermanentWithdrawListingUseCase useCase)
    {
        await useCase.WithdrawPermanentlyAsync(id);

        return NoContent();
    }

    [HttpPatch("{id}/temporary-withdrawal")]
    public async Task<IActionResult> TemporaryWithdraw(int id, [FromServices] TemporaryWithdrawListingUseCase useCase)
    {
        await useCase.WithdrawTemporarilyAsync(id);

        return NoContent();
    }

    [HttpPost("{id}/submit")]
    public async Task<IActionResult> SendForReview(int id, [FromServices] SendForReviewUseCase useCase)
    {
        await useCase.SendForReviewAsync(id);

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateListingDto dto, [FromServices] UpdateListingUseCase useCase)
    {
        await useCase.UpdateListingAsync(id, dto);

        return NoContent();
    }

    [HttpPost("{id}/republish")]
    public async Task<IActionResult> Republish(int id, [FromServices] RepublishListingUseCase useCase)
    {
        await useCase.RepublishAsync(id);

        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetails(int id, [FromServices] GetListingDetailsUseCase useCase)
    {
        var listingDetails = await useCase.GetListingDetailsAsync(id);

        return Ok(listingDetails);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromServices] GetListingsUseCase useCase)
    {
        var listings = await useCase.GetListingsAsync();

        return Ok(listings);
    }
}