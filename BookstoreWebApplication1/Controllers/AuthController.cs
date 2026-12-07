
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BookstoreWebApplication1.Models;
using BookstoreWebApplication1.Services;
using BookstoreWebApplication1.Data;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using BookstoreWebApplication1.DTOs;
using BookstoreWebApplication1.Enums;

namespace BookstoreWebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    // private readonly AppDbContext _context;
    private readonly IAuthService _authService;
    private readonly IUserService _userService;

    public AuthController( IAuthService authService, IUserService userService)
    {
        _authService = authService;
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDTO request)
    {
        var user = new User { Name = request.Name, Email = request.Email, Password = request.Password }; // role is always Customer
        var result = await _userService.CreateUser(user);
        if (result == ServiceError.EmailTaken) return Conflict("Email already in use");
        return Created();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO request)
    {
        string? token = await _authService.login(request);
        if (token == null) return Unauthorized("Invalid email or password");
        return Ok(new { token });

    }

    [HttpGet("test-auth")]
    [Authorize]
    public IActionResult TestAuth()
    {
        return Ok(new
        {
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Role = User.FindFirstValue(ClaimTypes.Role)
        });
    }
}
