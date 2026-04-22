using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

using Microsoft.AspNetCore.Mvc;
using OnlineVotingSystemByCleanArchitecture.Application.UseCases;
using OnlineVotingSystemByCleanArchitecture.Domain.Models;
using System.Collections.Generic;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class CastVoteController : Controller
    {
        private readonly CastVoteUseCase _castVoteUseCase;

        public CastVoteController(CastVoteUseCase castVoteUseCase)
        {
            _castVoteUseCase = castVoteUseCase;
        }

        public IActionResult CastVote()
        {
            var elections = _castVoteUseCase.Execute();
            return View(elections);
        }
    }
}

