using Microsoft.AspNetCore.Mvc;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult dashboard()
        {
            return View();
        }
    }
}
