using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OnlineVotingSystemByCleanArchitecture.Domain.Models;
using static System.Collections.Specialized.BitVector32;

namespace OnlineVotingSystemByCleanArchitecture.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<CandidateModel> Candidates { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Election> Elections { get; set; }
        public DbSet<ElectionManagement> ElectionManagements { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<ProvisionalElectionInPunjab> ProvisionalElectionInPunjab { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=UpdatedElectionSystem;Integrated Security=True;",
                b => b.MigrationsAssembly("OnlineVotingSystemByCleanArchitecture"));
        }
    }
}
