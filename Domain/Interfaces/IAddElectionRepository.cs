using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineVotingSystemByCleanArchitecture.Domain.Models;
using System.Collections.Generic;

namespace OnlineVotingSystemByCleanArchitecture.Domain.Interfaces
{
    public interface IAddElectionRepository
    {
        void AddElection(Election election);
        Election GetElectionByName(string electionName);
        List<CandidateModel> GetAllCandidates();
        void InsertSelectedCandidates(int electionId, List<CandidateModel> candidates);
    }
}
