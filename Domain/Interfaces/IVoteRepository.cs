using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OnlineVotingSystemByCleanArchitecture.Domain.Models;
using System.Collections.Generic;

namespace OnlineVotingSystemByCleanArchitecture.Domain.Interfaces
{
    public interface IVoteRepository
    {
        List<ElectionManagement> GetCandidatesByElectionId(int electionId);
        void IncrementVoteCount(int candidateId, int electionId);
        int GetUpdatedVoteCount(int candidateId, int electionId);
    }
}
