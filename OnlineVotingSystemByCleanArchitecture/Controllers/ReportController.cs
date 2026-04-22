using Microsoft.AspNetCore.Mvc;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class ReportController : Controller
    {
        public IActionResult report()
        {
            return View();
        }
    }
}
