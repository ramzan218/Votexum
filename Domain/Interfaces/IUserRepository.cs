using OnlineVotingSystemByCleanArchitecture.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OnlineVotingSystemByCleanArchitecture.Domain.Interfaces
{
    public interface IUserRepository
    {
        int ValidateUser(string username, string password);
        bool CheckIDNumberExists(string idNumber);
        void RegisterUser(string fullName, string email, string username, string idNumber, string password);
        
    }
}

