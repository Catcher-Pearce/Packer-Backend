using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Packer.DTOs;
using Packer.Models;

namespace Packer.Controllers;

[ApiController]
[Authorize]
[Route("api/profile")]
public class ProfileController(UserManager<User> userManager) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<UserProfileResponse>> Get()
    {
        var user = await userManager.GetUserAsync(User);
        return user is null ? Unauthorized() : Ok(new UserProfileResponse(user.WeightLbs, user.HeightInches));
    }

    [HttpPatch]
    public async Task<ActionResult<UserProfileResponse>> Edit(EditUserProfileRequest request)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
            return Unauthorized();

        var weight = request.HasWeightLbs ? request.WeightLbs : user.WeightLbs;
        var height = request.HasHeightInches ? request.HeightInches : user.HeightInches;
        if (weight == user.WeightLbs && height == user.HeightInches)
            return Ok(new UserProfileResponse(weight, height));

        user.WeightLbs = weight;
        user.HeightInches = height;
        var result = await userManager.UpdateAsync(user);
        if (result.Succeeded)
            return Ok(new UserProfileResponse(weight, height));

        if (result.Errors.Any(error => error.Code == nameof(IdentityErrorDescriber.ConcurrencyFailure)))
            return Conflict(new { message = "The profile changed while it was being edited. Reload it and retry." });

        return BadRequest(new { errors = result.Errors.Select(error => error.Description).ToList() });
    }
}
