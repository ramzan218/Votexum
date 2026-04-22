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
    public class CastVoteUseCase
    {
        private readonly ICastVoteRepository _castVoteRepository;

        public CastVoteUseCase(ICastVoteRepository castVoteRepository)
        {
            _castVoteRepository = castVoteRepository;
        }

        public List<Election> Execute()
        {
            return _castVoteRepository.GetActiveElections();
        }
    }
}
