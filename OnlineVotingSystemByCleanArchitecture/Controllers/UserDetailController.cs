using Microsoft.AspNetCore.Mvc;
using OnlineVotingSystemByCleanArchitecture.Application.UseCases;
using OnlineVotingSystemByCleanArchitecture.Domain.Models;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class UserDetailController : Controller
    {
        private readonly UserDetailUseCase _userDetailUseCase;

        public UserDetailController(UserDetailUseCase userDetailUseCase)
        {
            _userDetailUseCase = userDetailUseCase;
        }

        [HttpGet]
        public IActionResult UserDetail()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GetUserDetail(string cnic)
        {
            var user = _userDetailUseCase.Execute(cnic);

            if (user == null)
            {
                TempData["Error"] = "No user found with the provided CNIC.";
                return RedirectToAction("UserDetail");
            }

            return View("UserDetail", user);
        }
    }
}
