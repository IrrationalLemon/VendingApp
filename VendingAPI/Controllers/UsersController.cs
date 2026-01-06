using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VendingAPI.Models;
using VendingAPI.Services;

namespace VendingAPI.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController(UserService userService) : Controller
    {
        [HttpGet("test")]
        public IActionResult Index()
        {
            return Ok("test works, congrats");
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] ЗапросРегистрацииПользователя запрос)
        {
            userService.Register(запрос.Имя, запрос.Фамилия, запрос.Отчество, запрос.ЭлектроннаяПочта, запрос.Пароль, запрос.КодРоль);
            return Ok("Пользователь успешно зарегестрирован");
        }

        [HttpPost("login")]
        public IActionResult Login()
        {
            return Ok();
        }
    }
}
