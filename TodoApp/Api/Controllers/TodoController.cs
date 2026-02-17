using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TodoApp.Api.Controllers
{
    [ApiController]
    [Route("api/todo")]
    public class TodoController : ControllerBase
    {
        [HttpGet("public")]
        public IActionResult Public() => Ok("Anyone can access this route.");

        [Authorize]
        [HttpGet("private")]
        public IActionResult Private()
        {
            var username = User.Identity?.Name ?? "Unknown";
            return Ok($"Hello {username}, you are authenticated!");
        }
    }
}
