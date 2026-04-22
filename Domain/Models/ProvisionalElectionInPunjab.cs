using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace OnlineVotingSystemByCleanArchitecture.Domain.Models
{
    public class ProvisionalElectionInPunjab
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string CNIC { get; set; }
    }
}

