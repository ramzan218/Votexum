using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OnlineVotingSystemByCleanArchitecture.Domain.Interfaces;
using OnlineVotingSystemByCleanArchitecture.Domain.Models;

namespace OnlineVotingSystemByCleanArchitecture.Application.UseCases
{
    public class UserDetailUseCase
    {
        private readonly IUserDetailRepository _userDetailRepository;

        public UserDetailUseCase(IUserDetailRepository userDetailRepository)
        {
            _userDetailRepository = userDetailRepository;
        }

        public User Execute(string cnic)
        {
            return _userDetailRepository.GetUserByCNIC(cnic);
        }
    }
}
