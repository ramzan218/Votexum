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
    public class VoteUseCase
    {
        private readonly IVoteRepository _voteRepository;

        public VoteUseCase(IVoteRepository voteRepository)
        {
            _voteRepository = voteRepository;
        }

        public List<ElectionManagement> GetCandidates(int electionId)
        {
            return _voteRepository.GetCandidatesByElectionId(electionId);
        }

        public int CastVote(int candidateId, int electionId)
        {
            _voteRepository.IncrementVoteCount(candidateId, electionId);
            return _voteRepository.GetUpdatedVoteCount(candidateId, electionId);
        }
    }
}
