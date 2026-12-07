
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Dtos;
using TeamFlow.Api.Services;

namespace TeamFlow.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private static readonly EmailAddressAttribute EmailValidator = new();

    private static readonly string DummyPasswordHash =
        new PasswordHasher<ApplicationUser>().HashPassword(new ApplicationUser(), "dummy-password");

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtTokenService _tokenService;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        JwtTokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request)
    {
        // if(string.IsNullOrWhiteSpace(request.Name) ||
        //     string.IsNullOrWhiteSpace(request.Email) ||
        //     string.IsNullOrWhiteSpace(request.Password))
        // {
        //     return BadRequest(new
        //     {
        //         code = "VALIDATION_ERROR",
        //         message = "Name, email and password is must."
        //     });
        //}
        var errors = new Dictionary<string, string[]>();
        if(string.IsNullOrWhiteSpace(request.Name))
        {
            errors["name"] = new[] { "REQUIRED" };
        }
        else if (request.Name.Trim().Length > 100)
        {
            errors["name"] = new[] { "MAX_LENGTH_100" };
        }
        if (string.IsNullOrWhiteSpace(request.Email))
            errors["email"] = new[] { "REQUIRED" };
        else if (!EmailValidator.IsValid(request.Email.Trim()))
            errors["email"] = new[] { "INVALID_EMAIL" };

        if(string.IsNullOrWhiteSpace(request.Password))
        {
            errors["password"] = new[] { "REQUIRED" };
        }

        if(errors.Count > 0)
        {
            return BadRequest(new
            {
                status = 400,
                code = "VALIDATION_ERROR",
                errors
            });
        }
        var name = request.Name?.Trim() ?? string.Empty;
        var email = request.Email?.Trim() ?? string.Empty;
        var password = request.Password ?? string.Empty;
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Name = name,
            UserName = email,
            Email = email
        };

        IdentityResult result;
        try
        {
            result = await _userManager.CreateAsync(user, password);
        }
        catch (DbUpdateException)
        {
            // Aynı e-postayla eşzamanlı iki kayıt: unique index'e takıldı.
            // Normal duplicate ile aynı cevap, frontend tek şekil görsün.
            return BadRequest(new
            {
                status = 400,
                code = "VALIDATION_ERROR",
                errors = new { email = new[] { "EMAIL_ALREADY_USED" } }
            });
        }
        if (!result.Succeeded)
        {
            var identityErrors = new Dictionary<string, List<string>>();

            foreach (var error in result.Errors)
            {
                var (field, code) = error.Code switch
                {
                    "DuplicateEmail" or "DuplicateUserName"
                        => ("email", "EMAIL_ALREADY_USED"),

                    "InvalidEmail"
                        => ("email", "INVALID_EMAIL"),

                    "PasswordTooShort"
                        => ("password", "PASSWORD_TOO_SHORT"),

                    "PasswordRequiresDigit"
                        => ("password", "PASSWORD_REQUIRES_DIGIT"),

                    "PasswordRequiresLower"
                        => ("password", "PASSWORD_REQUIRES_LOWERCASE"),

                    "PasswordRequiresUpper"
                        => ("password", "PASSWORD_REQUIRES_UPPERCASE"),

                    "PasswordRequiresNonAlphanumeric"
                        => ("password", "PASSWORD_REQUIRES_SPECIAL_CHARACTER"),

                    _ => ("general", "REGISTRATION_FAILED")
                };

                if (!identityErrors.ContainsKey(field))
                {
                    identityErrors[field] = new List<string>();
                }

                if (!identityErrors[field].Contains(code))
                {
                    identityErrors[field].Add(code);
                }
            }

            return BadRequest(new
            {
                status = 400,
                code = "VALIDATION_ERROR",
                errors = identityErrors
            });
        }
        return StatusCode(StatusCodes.Status201Created, new
        {
            id = user.Id,
            name = user.Name,
            email = user.Email
        });
    }

    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request)
    {
         var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Email))
            errors["email"] = new[] { "REQUIRED" };
        if(string.IsNullOrWhiteSpace(request.Password))
            errors["password"] = new[] { "REQUIRED"};
        if(errors.Count > 0)
        {
            return BadRequest(new
            {
                status = 400,
                code = "VALIDATION_ERROR",
                errors
            });
        }
        var email = request.Email?.Trim() ?? string.Empty;
        var password = request.Password ?? string.Empty;

        var user = await _userManager.FindByEmailAsync(email);

        if(user is null)
        {
            _userManager.PasswordHasher.VerifyHashedPassword(
                new ApplicationUser(), DummyPasswordHash, password);
            return Unauthorized(new
            {
                status = 401,
                code = "INVALID_CREDENTIALS"
            });
        }

        if(await _userManager.IsLockedOutAsync(user))
        {
            return StatusCode(StatusCodes.Status423Locked, new
            {
                status = 423,
                code = "ACCOUNT_LOCKED"
            });
        }

        var passwordIsValid = await _userManager.CheckPasswordAsync(
            user,
            password);
        if(!passwordIsValid)
        {
            await _userManager.AccessFailedAsync(user);
            return Unauthorized(new
            {
                status = 401,
                code = "INVALID_CREDENTIALS"
            });
        }

        await _userManager.ResetAccessFailedCountAsync(user);

        // Token JSON'da dönmez; sadece httpOnly cookie olarak gider.
        Response.Cookies.Append(
            JwtTokenService.CookieName,
            _tokenService.CreateToken(user),
            _tokenService.CreateCookieOptions());

        return Ok(ToUserResponse(user));
    }

    // Sayfa yenilenince frontend "kim giriş yaptı?" diye sorar.
    // Giriş yoksa 401 değil 204: 4xx Chrome console'a hata olarak düşer.
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        if (User.Identity?.IsAuthenticated != true)
            return NoContent();

        // Token'daki ad/rol eskimiş olabilir; güncel bilgiyi DB'den oku.
        var userId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        var user = userId is null ? null : await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            // Token geçerli ama kullanıcı silinmiş: cookie'yi de temizle.
            Response.Cookies.Delete(JwtTokenService.CookieName, _tokenService.CreateCookieOptions());
            return NoContent();
        }

        return Ok(ToUserResponse(user));
    }

    // Cookie'yi siler. Giriş yapmamış olsa da 204 (idempotent, console'da hata yok).
    // Not: JWT stateless; kopyalanmış bir token süresi dolana kadar geçerli kalır.
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        // Tarayıcı cookie'yi ancak aynı Path/Secure/SameSite ile silinirse siler.
        Response.Cookies.Delete(JwtTokenService.CookieName, _tokenService.CreateCookieOptions());
        return NoContent();
    }

    // Login ve me aynı şekli döner. Parola/hash asla burada yok.
    private static object ToUserResponse(ApplicationUser user) => new
    {
        id = user.Id,
        name = user.Name,
        email = user.Email,
        avatarUrl = user.AvatarUrl,
        siteRole = user.SiteRole.ToString()
    };
}
