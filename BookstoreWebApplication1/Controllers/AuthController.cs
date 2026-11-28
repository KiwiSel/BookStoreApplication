
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BookstoreWebApplication1.Models;
using BookstoreWebApplication1.Services;
using BookstoreWebApplication1.Data;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using BookstoreWebApplication1.DTOs;

namespace BookstoreWebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    // private readonly AppDbContext _context;
    private readonly IAuthService _authService;

    public AuthController( IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO request)
    {
        string token = await _authService.login(request);
        if (token == null)
        {
            
            return BadRequest();
        }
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
