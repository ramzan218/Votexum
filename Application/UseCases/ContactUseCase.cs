using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OnlineVotingSystemByCleanArchitecture.Domain.Interfaces;

namespace OnlineVotingSystemByCleanArchitecture.Application.UseCases
{
    public class ContactUseCase
    {
        private readonly IContactRepository _contactRepository;

        public ContactUseCase(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        public void Execute(string name, string email, string subject, string message)
        {
            _contactRepository.SaveContactMessage(name, email, subject, message);
        }
    }
}

