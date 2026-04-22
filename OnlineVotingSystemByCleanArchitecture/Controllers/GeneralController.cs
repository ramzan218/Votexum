using Microsoft.AspNetCore.Mvc;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class GeneralController : Controller
    {
        public IActionResult LearnMore()
        {
            return View();
        }
    }
}
