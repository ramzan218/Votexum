using Microsoft.AspNetCore.Mvc;
using OnlineVotingSystemByCleanArchitecture.Application.UseCases;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class UpcomingRegisterController : Controller
    {
        private readonly UpcomingRegisterUseCase _useCase;

        public UpcomingRegisterController(UpcomingRegisterUseCase useCase)
        {
            _useCase = useCase;
        }

        [HttpGet]
        public IActionResult UpcomingRegister(string electionName)
        {
            ViewBag.ElectionName = electionName;
            ViewBag.Message = null;
            return View();
        }

        [HttpPost]
        public IActionResult UpcomingRegister(string cnic, string electionName)
        {
            try
            {
                var username = Request.Cookies[electionName];
                if (username != null)
                {
                    ViewBag.x = "yes";
                    ViewBag.Message = "Submitted";
                    return View();
                }

                var isRegistered = _useCase.RegisterCNIC(cnic);

                if (isRegistered)
                {
                    Response.Cookies.Append(electionName, cnic, new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddDays(10),
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict
                    });

                    ViewBag.x = "no";
                    ViewBag.Message = "Submitted";
                }
                else
                {
                    ViewBag.x = "yes";
                    ViewBag.Message = "Already Submitted";
                }

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error: " + ex.Message;
                return View();
            }
        }
    }
}
