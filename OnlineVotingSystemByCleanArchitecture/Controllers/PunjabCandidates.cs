using Microsoft.AspNetCore.Mvc;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class PunjabCandidates : Controller
    {
        public IActionResult punjab()
        {
            return View();
        }
    }
}
