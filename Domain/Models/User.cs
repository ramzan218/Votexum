using System.ComponentModel.DataAnnotations;

namespace OnlineVotingSystemByCleanArchitecture.Domain.Models
{
    public class User
    {
        [Key]

        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string IDNumber { get; set; }
        public string PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

