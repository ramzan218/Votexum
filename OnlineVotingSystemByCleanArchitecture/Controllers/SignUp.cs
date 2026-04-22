using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using OnlineVotingSystemByCleanArchitecture.Application.UseCases;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class SignUpController : Controller
    {
        private readonly SignUpUseCase _signUpUseCase;

        public SignUpController(SignUpUseCase signUpUseCase)
        {
            _signUpUseCase = signUpUseCase;
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SignUp(string fullname, string email, string username, string idNumber, string password)
        {
            var isRegistered = _signUpUseCase.Execute(fullname, email, username, idNumber, password);

            if (!isRegistered)
            {
                ViewBag.ErrorMessage = "ID Number already exists. Please choose another one.";
                return View();
            }

            if (username.ToLower() == "admin")
            {
                ViewBag.Message = "Please change your username. 'admin' is not allowed.";
                return View();
            }

            TempData["SignupSuccessMessage"] = "User registered successfully!";
            return RedirectToAction("Login", "LoginPage");
        }
    }
}
