

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public ActionResult<Users> Register([FromBody] UserDto user)
    {
        if (ModelState.IsValid)
        {
            try
            {
                Users obj = _authService.AddUser(user);
                return Ok(obj);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }
        return BadRequest(user);
    }

    [HttpGet("allusers")]
    public ActionResult<List<Users>> GetUsers()
    {
        return Ok(_authService.GetAllUsers());
    }
    
}