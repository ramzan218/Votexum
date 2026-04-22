using Microsoft.AspNetCore.Mvc;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class UserManagementController : Controller
    {
        public IActionResult userManagement()
        {
            return View();
        }
    }
}
