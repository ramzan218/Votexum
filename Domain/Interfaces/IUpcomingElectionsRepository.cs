using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using OnlineVotingSystemByCleanArchitecture.Domain.Models;

namespace OnlineVotingSystemByCleanArchitecture.Domain.Interfaces
{
    public interface IUpcomingElectionsRepository
    {
        List<Election> GetUpcomingElections();
    }
}
