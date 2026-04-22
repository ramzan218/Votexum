using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using OnlineVotingSystemByCleanArchitecture.Application.UseCases;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class ContactController : Controller
    {
        private readonly ContactUseCase _contactUseCase;

        public ContactController(ContactUseCase contactUseCase)
        {
            _contactUseCase = contactUseCase;
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(string name, string email, string subject, string message)
        {
            try
            {
                _contactUseCase.Execute(name, email, subject, message);
                TempData["ContactSuccessMessage"] = "Message sent successfully!";
                return View();
            }
            catch (Exception ex)
            {
                TempData["ContactErrorMessage"] = "Error: " + ex.Message;
                return View();
            }
        }
    }
}



