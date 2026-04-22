using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineVotingSystemByCleanArchitecture.Domain.Interfaces;

namespace OnlineVotingSystemByCleanArchitecture.Application.UseCases
{
    public class UpcomingRegisterUseCase
    {
        private readonly IUpcomingRegisterRepository _repository;

        public UpcomingRegisterUseCase(IUpcomingRegisterRepository repository)
        {
            _repository = repository;
        }

        public bool RegisterCNIC(string cnic)
        {
            if (_repository.CheckCNICExists(cnic))
                return false;

            _repository.InsertCNIC(cnic);
            return true;
        }
    }
}
