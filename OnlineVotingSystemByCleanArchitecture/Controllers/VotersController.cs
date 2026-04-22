using Microsoft.AspNetCore.Mvc;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class VotersController : Controller
    {
        public IActionResult voters()
        {
            return View();
        }
    }
}
