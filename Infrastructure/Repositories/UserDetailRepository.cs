using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using OnlineVotingSystemByCleanArchitecture.Domain.Interfaces;
using OnlineVotingSystemByCleanArchitecture.Domain.Models;

namespace OnlineVotingSystemByCleanArchitecture.Infrastructure.Repositories
{
    public class UserDetailRepository : IUserDetailRepository
    {
        private readonly string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ElectionSystem;Integrated Security=True;";

        public User GetUserByCNIC(string cnic)
        {
            User user = null;

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT * FROM [dbo].[User] WHERE IDNumber = @CNIC", connection);
                command.Parameters.AddWithValue("@CNIC", cnic);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        user = new User
                        {
                            UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                            FullName = reader.GetString(reader.GetOrdinal("FullName")),
                            Email = reader.GetString(reader.GetOrdinal("Email")),
                            Username = reader.GetString(reader.GetOrdinal("Username")),
                            IDNumber = reader.GetString(reader.GetOrdinal("IDNumber")),
                            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                        };
                    }
                }
            }

            return user;
        }
    }
}
