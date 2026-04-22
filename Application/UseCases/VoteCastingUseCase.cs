using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OnlineVotingSystemByCleanArchitecture.Domain.Interfaces;

namespace OnlineVotingSystemByCleanArchitecture.Application.UseCases
{
    public class VoteCastingUseCase
    {
        private readonly IVoteCastingRepository _repository;

        public VoteCastingUseCase(IVoteCastingRepository repository)
        {
            _repository = repository;
        }

        public bool ValidateCNIC(string cnic)
        {
            return _repository.CheckCNICExists(cnic);
        }
    }
}
