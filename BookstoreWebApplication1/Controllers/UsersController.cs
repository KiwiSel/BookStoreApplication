using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookstoreWebApplication1.Models;
using BookstoreWebApplication1.DTOs;
using BookstoreWebApplication1.Services;
using BookstoreWebApplication1.Enums;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BookstoreWebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

         public UsersController(IUserService userService) {
            _userService = userService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
    {
        return Ok(await _userService.GetAllUsers());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetUser(int id) {
        if (!IsSelfOrAdmin(id)) return Forbid();
        var user = await _userService.GetUser(id);
        if (user == null) return BadRequest("User not found");
        return Ok(user);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<User>> DeleteUser(int id)
        {
            if (!IsSelfOrAdmin(id)) return Forbid();
            if (await _userService.DeleteUser(id)) return NoContent();
            return BadRequest("User not found");
        }

    [HttpPut("{id}")]
    public async Task<ActionResult<User>> PutUser(int id, UserDTO inputUser)
    {
        if (!IsSelfOrAdmin(id)) return Forbid();
        var result = await _userService.UpdateUser(id, inputUser);
        if (result == ServiceError.UserNotFound) return BadRequest("User does not exist");
        if (result == ServiceError.EmailTaken) return Conflict("Email already in use");

        return NoContent();
    }

    private bool IsSelfOrAdmin(int id) // users can only manage their own account, admins can manage all
    {
        return User.IsInRole("Admin") || User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString();
    }

    }
}
