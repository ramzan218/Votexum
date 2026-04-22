using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Data.SqlClient;
using OnlineVotingSystemByCleanArchitecture.Domain.Interfaces;

namespace OnlineVotingSystemByCleanArchitecture.Infrastructure.Repositories
{
    public class UpcomingRegisterRepository : IUpcomingRegisterRepository
    {
        private readonly string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ElectionSystem;Integrated Security=True";

        public bool CheckCNICExists(string cnic)
        {
            int userExists = 0;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var query = "SELECT COUNT(*) FROM ProvisionalElectionInPunjab WHERE CNIC = @CNIC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CNIC", cnic);
                    userExists = (int)cmd.ExecuteScalar();
                }
            }

            return userExists > 0;
        }

        public void InsertCNIC(string cnic)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var query = "INSERT INTO ProvisionalElectionInPunjab (CNIC) VALUES (@CNIC)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CNIC", cnic);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

