using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Reflection.PortableExecutable;
using OnlineVotingSystemByCleanArchitecture.Application.UseCases;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    [Route("LoginPage")]

    public class LoginPageController : Controller
    {
        private readonly LoginUseCase _loginUseCase;

        public LoginPageController(LoginUseCase loginUseCase)
        {
            _loginUseCase = loginUseCase;
        }

        [HttpGet("Login")]

        public IActionResult Login()
        {
            return View("~/Views/LoginPage/Login.cshtml");
        }

        [HttpPost("Login")]
        public IActionResult Login(string username, string password)
        {
            var isValidUser = _loginUseCase.Execute(username, password);

            if (isValidUser)
            {
                Response.Cookies.Append("Username", username, new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddHours(1),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                });

                return RedirectToAction("Index", "Home");
            }

            TempData["NotExistMessage"] = "User not registered";
            return RedirectToAction("signup", "SignUp");
        }
    }
}

