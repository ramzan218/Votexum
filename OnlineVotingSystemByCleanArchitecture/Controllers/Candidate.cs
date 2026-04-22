using Microsoft.AspNetCore.Mvc;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class Candidate : Controller
    {
        public IActionResult Candidates()
        {
            return View();
        }
    }
}
