using Golabgiri.Api.IServices;
using Golabgiri.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Golabgiri.Api.Controller;
[ApiController]
[Route("[controller]")]
public class UserController(IUserService userService):ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        userService.Get();
        return Ok();
    }

    [HttpPost]
    public IActionResult Add([FromBody] User user)
    {
        userService.Add(user);
        return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
    }

    [HttpPut]
    public IActionResult Update([FromBody] User user)
    {
        userService.Update(user);
        return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
    }

    [HttpDelete]
    public IActionResult Delete([FromBody] User user)
    {
        userService.Remove(user);
        return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
    }
}