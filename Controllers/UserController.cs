using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Ngulik.Helper;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class userController : Controller
{
    private readonly UserServiceInterface _userService;
    private readonly JwtConfig _jwtConfig;
    public userController(UserServiceInterface userService, JwtConfig jwtConfig)
    {
        _userService = userService;
        _jwtConfig = jwtConfig;
    }

    [HttpGet]
    [Authorize]
    public IActionResult Get()
    {
        return Ok("User Controller is working!");
    }

    [HttpPost]
    [Route("Login")]
    public async Task<IActionResult> Login([FromBody] Ngulik.Helper.LoginRequest loginRequest)
    {
        var token = GenerateJwtToken(loginRequest.username);
        var result = await _userService.Login(loginRequest.username, loginRequest.password);
        var expirationTime = DateTime.UtcNow.AddMinutes(_jwtConfig.expiryInMinutes);


        //Method 1 : token di lempar ke front end kemudian disimpan di local storage
        var response = new
        {
            data = System.Text.Json.JsonSerializer.Deserialize<object>(result),
            token = token,
            expiration = expirationTime
        };

        //Method 2 : token di kirim dalam bentuk cookies
        Response.Cookies.Append("Token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = expirationTime
        });

        return Ok(response);
    }

    [HttpPost]
    [Route("Register")]
    public async Task<IActionResult> Register(string username, string password, string email)
    {
        var result = await _userService.Register(username, password, email);
        return Ok(result);
    }

    private string GenerateJwtToken(string username)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = System.Text.Encoding.ASCII.GetBytes(_jwtConfig.secretKey!);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.Name, username)
            }),
            Expires = DateTime.UtcNow.AddMinutes(_jwtConfig.expiryInMinutes),
            Issuer = _jwtConfig.issuer,
            Audience = _jwtConfig.audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}