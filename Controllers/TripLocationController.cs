using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Packer.DTOs;
using Packer.Services;

namespace Packer.Controllers;

[ApiController]
[Authorize]
[Route("api/trips/locations")]
public class TripLocationController(LocationSearchService locationSearchService) : ControllerBase
{
    [HttpGet("search")]
    public async Task<ActionResult<List<TripLocationSearchResult>>> Search(
        [FromQuery] TripLocationSearchRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await locationSearchService.SearchAsync(request.address, cancellationToken));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Problem(statusCode: StatusCodes.Status504GatewayTimeout, title: "The location provider timed out.");
        }
        catch (Exception error) when (error is HttpRequestException or JsonException or InvalidDataException)
        {
            return Problem(statusCode: StatusCodes.Status502BadGateway, title: "The location provider could not return results.");
        }
    }
}
