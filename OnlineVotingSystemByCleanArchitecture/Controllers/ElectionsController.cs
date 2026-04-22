using Microsoft.AspNetCore.Mvc;

namespace OnlineVotingSystemByCleanArchitecture.Application.UseCases
{
    public class ElectionsController : Controller
    {
        public IActionResult elections()
        {
            return View();
        }
    }
}
