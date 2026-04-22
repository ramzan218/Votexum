using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OnlineVotingSystemByCleanArchitecture.Domain.Interfaces
{
    public interface IContactRepository
    {
        void SaveContactMessage(string name, string email, string subject, string message);
    }
}

