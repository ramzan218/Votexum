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
    public class AddElectionRepository : IAddElectionRepository
    {
        private readonly string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ElectionSystem;Integrated Security=True;";

        public void AddElection(Election election)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var query = "INSERT INTO Election (ElectionName, Description, Date) VALUES (@ElectionName, @Description, @Date)";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ElectionName", election.ElectionName);
                    cmd.Parameters.AddWithValue("@Description", election.Description);
                    cmd.Parameters.AddWithValue("@Date", election.Date);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public Election GetElectionByName(string electionName)
        {
            Election election = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var query = "SELECT ElectionID, ElectionName, Description, Date FROM Election WHERE ElectionName = @ElectionName";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ElectionName", electionName);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            election = new Election
                            {
                                ElectionID = reader.GetInt32(0),
                                ElectionName = reader.GetString(1),
                                Description = reader.GetString(2),
                                Date = reader.GetDateTime(3)
                            };
                        }
                    }
                }
            }

            return election;
        }

        public List<CandidateModel> GetAllCandidates()
        {
            var candidates = new List<CandidateModel>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var query = "SELECT CandidateId, Name, Party, PicUrl FROM Candidate";

                using (var cmd = new SqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            candidates.Add(new CandidateModel
                            {
                                CandidateId = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Party = reader.GetString(2),
                                ImageUrl = reader.GetString(3)
                            });
                        }
                    }
                }
            }

            return candidates;
        }

        public void InsertSelectedCandidates(int electionId, List<CandidateModel> candidates)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                foreach (var candidate in candidates)
                {
                    var query = @"INSERT INTO ElectionManagement 
                               (ElectionId, TempCandidateId, CandidateName, CandidateImage, CandidateParty, CandidateVoteNumber, CandidateVoteCount) 
                               VALUES (@ElectionId, @TempCandidateId, @CandidateName, @CandidateImage, @CandidateParty, 0, 0)";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ElectionId", electionId);
                        cmd.Parameters.AddWithValue("@TempCandidateId", candidate.CandidateId);
                        cmd.Parameters.AddWithValue("@CandidateName", candidate.Name);
                        cmd.Parameters.AddWithValue("@CandidateImage", candidate.ImageUrl);
                        cmd.Parameters.AddWithValue("@CandidateParty", candidate.Party);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
