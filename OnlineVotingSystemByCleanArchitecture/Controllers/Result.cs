using Microsoft.AspNetCore.Mvc;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class Result : Controller
    {
        public IActionResult result()
        {
            return View();
        }
    }
}
