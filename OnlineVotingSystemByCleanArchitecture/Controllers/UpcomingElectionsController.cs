using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using OnlineVotingSystemByCleanArchitecture.Application.UseCases;
using OnlineVotingSystemByCleanArchitecture.Domain.Models;
using System.Collections.Generic;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class UpcomingElectionsController : Controller
    {
        private readonly UpcomingElectionsUseCase _upcomingElectionsUseCase;

        public UpcomingElectionsController(UpcomingElectionsUseCase upcomingElectionsUseCase)
        {
            _upcomingElectionsUseCase = upcomingElectionsUseCase;
        }

        public IActionResult UpcomingElection()
        {
            var elections = _upcomingElectionsUseCase.Execute();
            return View(elections);
        }
    }
}
