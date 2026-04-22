using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineVotingSystemByCleanArchitecture.Domain.Interfaces
{
    public interface IVoteCastingRepository
    {
        bool CheckCNICExists(string cnic);
    }
}
