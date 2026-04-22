using Microsoft.AspNetCore.Mvc;
using OnlineVotingSystemByCleanArchitecture.Application.UseCases;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class VoteCastingController : Controller
    {
        private readonly VoteCastingUseCase _useCase;

        public VoteCastingController(VoteCastingUseCase useCase)
        {
            _useCase = useCase;
        }

        [HttpGet]
        public IActionResult VoteCasting(int id)
        {
            ViewBag.Message = null;
            ViewBag.ElectionId = id;

            return View();
        }

        [HttpPost]
        public IActionResult VoteCasting(string cnic, int electionId)
        {
            try
            {
                bool userExists = _useCase.ValidateCNIC(cnic);

                if (userExists)
                {
                    ViewBag.x = "yes";
                    ViewBag.Message = "Submitted";
                    return RedirectToAction("Vote", "Vote", new { id = electionId });
                }
                else
                {
                    ViewBag.x = "no";
                    ViewBag.Message = "CNIC not found in provisional election.";
                    return View();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error: " + ex.Message;
                return View();
            }
        }
    }
}
