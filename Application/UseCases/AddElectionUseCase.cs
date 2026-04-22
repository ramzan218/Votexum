using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineVotingSystemByCleanArchitecture.Domain.Interfaces;
using OnlineVotingSystemByCleanArchitecture.Domain.Models;
using System.Collections.Generic;

namespace OnlineVotingSystemByCleanArchitecture.Application.UseCases
{
    public class AddElectionUseCase
    {
        private readonly IAddElectionRepository _repository;

        public AddElectionUseCase(IAddElectionRepository repository)
        {
            _repository = repository;
        }

        public void AddElection(Election election)
        {
            _repository.AddElection(election);
        }

        public Election GetElectionByName(string electionName)
        {
            return _repository.GetElectionByName(electionName);
        }

        public List<CandidateModel> GetAllCandidates()
        {
            return _repository.GetAllCandidates();
        }

        public void InsertSelectedCandidates(int electionId, List<CandidateModel> candidates)
        {
            _repository.InsertSelectedCandidates(electionId, candidates);
        }
    }
}
