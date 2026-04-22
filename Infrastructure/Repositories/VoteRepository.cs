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
    public class VoteRepository : IVoteRepository
    {
        private readonly string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ElectionSystem;Integrated Security=True;";

        public List<ElectionManagement> GetCandidatesByElectionId(int electionId)
        {
            var candidates = new List<ElectionManagement>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT * FROM ElectionManagement WHERE ElectionId = @ElectionId", connection);
                command.Parameters.AddWithValue("@ElectionId", electionId);

                var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    candidates.Add(new ElectionManagement
                    {
                        TempCandidateId = reader.GetInt32(reader.GetOrdinal("TempCandidateId")),
                        ElectionId = reader.GetInt32(reader.GetOrdinal("ElectionId")),
                        CandidateName = reader.GetString(reader.GetOrdinal("CandidateName")),
                        CandidateParty = reader.GetString(reader.GetOrdinal("CandidateParty")),
                        CandidateImage = reader.GetString(reader.GetOrdinal("CandidateImage")),
                        CandidateVoteCount = reader.GetInt32(reader.GetOrdinal("CandidateVoteCount"))
                    });
                }
            }

            return candidates;
        }

        public void IncrementVoteCount(int candidateId, int electionId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var updateCommand = new SqlCommand("UPDATE ElectionManagement SET CandidateVoteCount = CandidateVoteCount + 1 WHERE TempCandidateId = @CandidateId AND ElectionId = @ElectionId", connection);
                updateCommand.Parameters.AddWithValue("@CandidateId", candidateId);
                updateCommand.Parameters.AddWithValue("@ElectionId", electionId);
                updateCommand.ExecuteNonQuery();
            }
        }

        public int GetUpdatedVoteCount(int candidateId, int electionId)
        {
            int newVoteCount = 0;

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var getVoteCommand = new SqlCommand("SELECT CandidateVoteCount FROM ElectionManagement WHERE TempCandidateId = @CandidateId AND ElectionId = @ElectionId", connection);
                getVoteCommand.Parameters.AddWithValue("@CandidateId", candidateId);
                getVoteCommand.Parameters.AddWithValue("@ElectionId", electionId);
                newVoteCount = (int)getVoteCommand.ExecuteScalar();
            }

            return newVoteCount;
        }
    }
}
