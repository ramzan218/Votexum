using Microsoft.AspNetCore.Mvc;
using OnlineVotingSystemByCleanArchitecture.Application.UseCases;
using OnlineVotingSystemByCleanArchitecture.Domain.Models;
using System;
using System.Collections.Generic;

namespace OnlineVotingSystemByCleanArchitecture.Web.Controllers
{
    public class AddElectionController : Controller
    {
        private readonly AddElectionUseCase _useCase;

        public AddElectionController(AddElectionUseCase useCase)
        {
            _useCase = useCase;
        }

        [HttpGet]
        public IActionResult AddElection(int candidateCount = 0)
        {
            ViewBag.Count = candidateCount;
            return View();
        }

        [HttpPost]
        public IActionResult AddElection(string electionName, string description, DateTime electionDate, int candidateCount)
        {
            var election = new Election
            {
                ElectionName = electionName,
                Description = description,
                Date = electionDate
            };

            _useCase.AddElection(election);
            TempData["Key"] = candidateCount;

            return RedirectToAction("AddCandidates");
        }

        [HttpGet]
        public IActionResult AddCandidates()
        {
            var candidates = _useCase.GetAllCandidates();
            ViewBag.Candidates = candidates;

            return View();
        }

        [HttpPost]
        public IActionResult AddCandidates(List<int> selectedCandidateIds)
        {
            var electionName = Request.Cookies["Electionname"];
            var election = _useCase.GetElectionByName(electionName);

            var selectedCandidates = _useCase.GetAllCandidates().FindAll(c => selectedCandidateIds.Contains(c.CandidateId));
            _useCase.InsertSelectedCandidates(election.ElectionID, selectedCandidates);

            return RedirectToAction("ElectionSuccess");
        }

        public IActionResult ElectionSuccess()
        {
            return View();
        }
    }
}
