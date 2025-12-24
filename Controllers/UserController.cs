using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class userController : Controller
{
    private readonly UserServiceInterface _userService;
    public userController(UserServiceInterface userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok("User Controller is working!");
    }

    [HttpPost]
    [Route("Login")]
    public async Task<IActionResult> Login(string username, string password)
    {
        var result = await _userService.Login(username, password);
        return Ok(result);
    }

    [HttpPost]
    [Route("Register")]
    public async Task<IActionResult> Register(string username, string password, string email)
    {
        var result = await _userService.Register(username, password, email);
        return Ok(result);
    }
}