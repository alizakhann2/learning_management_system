[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        return Ok("JWT Token Generated");
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterDto dto)
    {
        return Ok("User Registered");
    }
}
