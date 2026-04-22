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
    public class UpcomingElectionsUseCase
    {
        private readonly IUpcomingElectionsRepository _upcomingElectionsRepository;

        public UpcomingElectionsUseCase(IUpcomingElectionsRepository upcomingElectionsRepository)
        {
            _upcomingElectionsRepository = upcomingElectionsRepository;
        }

        public List<Election> Execute()
        {
            return _upcomingElectionsRepository.GetUpcomingElections();
        }
    }
}
