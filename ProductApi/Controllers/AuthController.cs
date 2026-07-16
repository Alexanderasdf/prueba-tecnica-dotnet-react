using Microsoft.AspNetCore.Mvc;
using ProductApi.DTOs;
using ProductApi.Services;

namespace ProductApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly JwtService _jwtService;

    public AuthController(JwtService jwtService)
    {
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        // Usuario de prueba
        if (request.Email == "admin@test.com" &&
            request.Password == "Admin123*")
        {
            var token = _jwtService.GenerateToken(
                request.Email,
                "Admin");

            return Ok(new
            {
                token
            });
        }

        return Unauthorized(new
        {
            message = "Credenciales incorrectas"
        });
    }
}