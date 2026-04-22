using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using OnlineVotingSystemByCleanArchitecture.Application.UseCases;
using OnlineVotingSystemByCleanArchitecture.Domain.Models;
using OnlineVotingSystemByCleanArchitecture.Web.Hubs;
using System.Collections.Generic;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class VoteController : Controller
    {
        private readonly VoteUseCase _voteUseCase;
        private readonly IHubContext<VoteHub> _hubContext;

        public VoteController(VoteUseCase voteUseCase, IHubContext<VoteHub> hubContext)
        {
            _voteUseCase = voteUseCase;
            _hubContext = hubContext;
        }

        [HttpGet]
        public IActionResult Vote(int id)
        {
            var candidates = _voteUseCase.GetCandidates(id);
            return View("Vote", candidates);
        }

        [HttpPost]
        public IActionResult Vote(int candidateId, int electionId)
        {
            if (Request.Cookies["HasVoted"] != null)
            {
                TempData["Error"] = "You have already voted!";
                return RedirectToAction("Vote", new { id = electionId });
            }

            var newVoteCount = _voteUseCase.CastVote(candidateId, electionId);

            // Broadcast the updated vote count
            _hubContext.Clients.All.SendAsync("ReceiveVoteUpdate", candidateId, newVoteCount);

            // Set the cookie to prevent double voting
            Response.Cookies.Append("HasVoted", "true", new CookieOptions
            {
                Expires = DateTime.Now.AddDays(1),
                HttpOnly = true
            });

            TempData["Success"] = "Your vote has been recorded!";
            return RedirectToAction("Vote", new { id = electionId });
        }
    }
}
