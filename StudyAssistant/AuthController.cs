using Microsoft.AspNetCore.Mvc;

namespace StudyAssistant;

[ApiController]
[Route("api/[controller]")]

public class AuthController : ControllerBase {
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context) {
        _context = context;
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] User request) {
        var letezoUser = _context.Users.FirstOrDefault(u => u.Username == request.Username);

        if (letezoUser != null) {
            return BadRequest("Ez a felhasználónév már foglalt!");
        }

        var ujUser = new User {
            Username = request.Username,
            Password = request.Password
        };

        _context.Users.Add(ujUser);
        _context.SaveChanges();

        return Ok("Sikeres Regisztráció!");
    }
}