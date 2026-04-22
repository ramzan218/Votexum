using System.ComponentModel.DataAnnotations;

namespace OnlineVotingSystemByCleanArchitecture.Domain.Models
{
    public class Election
    {
        [Key]

        public int ElectionID { get; set; }
        public string ElectionName { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
    }
}
