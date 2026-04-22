using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineVotingSystemByCleanArchitecture.Domain.Interfaces;

namespace OnlineVotingSystemByCleanArchitecture.Application.UseCases
{
    public class LoginUseCase
    {
        private readonly IUserRepository _userRepository;

        public LoginUseCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public bool Execute(string username, string password)
        {
            var userExists = _userRepository.ValidateUser(username, password);
            return userExists == 1;
        }
    }
}

