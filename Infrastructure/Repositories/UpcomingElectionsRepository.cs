using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Data.SqlClient;
using OnlineVotingSystemByCleanArchitecture.Domain.Interfaces;
using OnlineVotingSystemByCleanArchitecture.Domain.Models;
using System.Collections.Generic;

namespace OnlineVotingSystemByCleanArchitecture.Infrastructure.Repositories
{
    public class UpcomingElectionsRepository : IUpcomingElectionsRepository
    {
        private readonly string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ElectionSystem;Integrated Security=True;";

        public List<Election> GetUpcomingElections()
        {
            var elections = new List<Election>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var query = "SELECT ElectionID, ElectionName, Description, Date FROM Election WHERE Status = 'inactive'";

                using (var cmd = new SqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            elections.Add(new Election
                            {
                                ElectionID = reader.GetInt32(reader.GetOrdinal("ElectionID")),
                                ElectionName = reader.GetString(reader.GetOrdinal("ElectionName")),
                                Description = reader.GetString(reader.GetOrdinal("Description")),
                                Date = reader.GetDateTime(reader.GetOrdinal("Date"))
                            });
                        }
                    }
                }
            }

            return elections;
        }
    }
}
