using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OnlineVotingSystemByCleanArchitecture.Domain.Interfaces;

namespace OnlineVotingSystemByCleanArchitecture.Application.UseCases
{
    public class SignUpUseCase
    {
        private readonly IUserRepository _userRepository;

        public SignUpUseCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public bool Execute(string fullName, string email, string username, string idNumber, string password)
        {
            if (_userRepository.CheckIDNumberExists(idNumber))
            {
                return false; // ID Number already exists
            }

            _userRepository.RegisterUser(fullName, email, username, idNumber, password);
            return true; // User registered successfully
        }
    }
}
