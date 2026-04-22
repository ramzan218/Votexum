using Microsoft.AspNetCore.Mvc;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class IslamabadCandidates : Controller
    {
        public IActionResult islamabad()
        {
            return View();
        }
    }
}
