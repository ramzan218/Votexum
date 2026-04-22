using Microsoft.AspNetCore.Mvc;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class KPKCandidates : Controller
    {
        public IActionResult kpk()
        {
            return View();
        }
    }
}
