using Microsoft.AspNetCore.Mvc;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class BlochistanCandidates : Controller
    {
        public IActionResult blochistan()
        {
            return View();
        }
    }
}
