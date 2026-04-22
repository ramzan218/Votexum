using Microsoft.AspNetCore.Mvc;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class SindhCandidates : Controller
    {
        public IActionResult sindh()
        {
            return View();
        }
    }
}
