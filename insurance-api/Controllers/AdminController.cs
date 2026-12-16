using insurance_api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace insurance_api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public sealed class AdminController(
    UserManager<IdentityUser> userManager,
    RoleManager<IdentityRole> roleManager) : ControllerBase
{
    [HttpGet("users")]
    public async Task<ActionResult<IEnumerable<object>>> GetUsers()
    {
        var users = new List<object>();
        foreach (var user in userManager.Users.OrderBy(user => user.Email))
        {
            users.Add(new
            {
                user.Id,
                user.Email,
                Roles = await userManager.GetRolesAsync(user)
            });
        }

        return Ok(users);
    }

    [HttpPost("users")]
    public async Task<ActionResult> CreateUser(CreateUserRequest request)
    {
        var user = new IdentityUser { UserName = request.Email, Email = request.Email };
        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors.Select(error => error.Description) });
        }

        var role = string.IsNullOrWhiteSpace(request.Role) ? "User" : request.Role.Trim();
        if (!await roleManager.RoleExistsAsync(role))
        {
            await userManager.DeleteAsync(user);
            return BadRequest(new { message = $"Role '{role}' does not exist." });
        }

        await userManager.AddToRoleAsync(user, role);
        return CreatedAtAction(nameof(GetUsers), new { id = user.Id }, new { user.Id, user.Email, Role = role });
    }

    [HttpPost("roles")]
    public async Task<ActionResult> CreateRole(CreateRoleRequest request)
    {
        var roleName = request.Name.Trim();
        if (string.IsNullOrWhiteSpace(roleName))
        {
            return BadRequest(new { message = "Role name is required." });
        }

        if (await roleManager.RoleExistsAsync(roleName))
        {
            return Conflict(new { message = "Role already exists." });
        }

        var result = await roleManager.CreateAsync(new IdentityRole(roleName));
        return result.Succeeded
            ? Ok(new { name = roleName })
            : BadRequest(new { errors = result.Errors.Select(error => error.Description) });
    }

    [HttpPost("users/{userId}/roles")]
    public async Task<ActionResult> AssignRole(string userId, AssignRoleRequest request)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return NotFound(new { message = "User not found." });
        }

        if (!await roleManager.RoleExistsAsync(request.Role))
        {
            return BadRequest(new { message = "Role does not exist." });
        }

        var result = await userManager.AddToRoleAsync(user, request.Role);
        return result.Succeeded
            ? NoContent()
            : BadRequest(new { errors = result.Errors.Select(error => error.Description) });
    }
}
