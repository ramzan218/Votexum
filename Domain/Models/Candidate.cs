using System.ComponentModel.DataAnnotations;
namespace OnlineVotingSystemByCleanArchitecture.Domain.Models
{

    public class Candidate
    {
        //public int CandidateID { get; set; }
        public string? Name { get; set; }
        public string? ImageUrl { get; set; }
        public string? Party { get; set; }
    }
}
