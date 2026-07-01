using Golabgiri.Api.Dto;
using Golabgiri.Api.Dto.UserDto;
using Golabgiri.Api.IServices;
using Golabgiri.Api.Middlewares;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("Register")]
    public IActionResult Register([FromBody]RegisterDto dto)
    {
        var result = authService.Register(dto);
        if (!result) return BadRequest("این نام کاربری قبلا استفاده شده است.");
        return Ok("ثبت نام با موفقیت انجام شد.");
    }

    [HttpPost("Login")]
    public IActionResult Login([FromBody]LoginDto dto)
    {
        var result = authService.Login(dto);
        if (result == null) return Unauthorized("نام کاربری یا رمز عبور اشتباه است.");
        return Ok(result);
    }
}