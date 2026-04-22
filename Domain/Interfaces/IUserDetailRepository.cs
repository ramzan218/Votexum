using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OnlineVotingSystemByCleanArchitecture.Domain.Models;

namespace OnlineVotingSystemByCleanArchitecture.Domain.Interfaces
{
    public interface IUserDetailRepository
    {
        User GetUserByCNIC(string cnic);
    }
}
