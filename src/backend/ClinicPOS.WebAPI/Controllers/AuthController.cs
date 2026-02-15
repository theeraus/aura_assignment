using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicPOS.Application.DTOs;
using ClinicPOS.Application.Interfaces;
using ClinicPOS.Infrastructure.Persistence;

namespace ClinicPOS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ClinicPosDbContext _db;
    private readonly IJwtTokenService _jwtService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(ClinicPosDbContext db, IJwtTokenService jwtService, ILogger<AuthController> logger)
    {
        _db = db;
        _jwtService = jwtService;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        // Query without tenant filter — login is pre-authentication
        var user = await _db.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            _logger.LogWarning("Failed login attempt for email: {Email}", request.Email);
            return Unauthorized(new ProblemDetails
            {
                Title = "Invalid credentials",
                Detail = "Email or password is incorrect.",
                Status = 401
            });
        }

        var token = _jwtService.GenerateToken(
            user.Id, user.Email, user.FullName,
            user.TenantId, user.BranchId, user.Role.ToString());

        _logger.LogInformation("User logged in: {Email}, Tenant: {TenantId}", user.Email, user.TenantId);

        return Ok(new AuthResponse(
            Token: token,
            Email: user.Email,
            FullName: user.FullName,
            Role: user.Role.ToString(),
            TenantId: user.TenantId,
            BranchId: user.BranchId
        ));
    }
}
