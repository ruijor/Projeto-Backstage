using backend.Data;
using backend.Models;
using MySql.Data.MySqlClient;

namespace backend.Services
{
    public class BandMemberService
    {
        private readonly ApiContext _context;

        public BandMemberService(ApiContext context)
        {
            _context = context;
        }

        public List<BandMember> GetAll()
        {
            var members = new List<BandMember>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM band_members";
                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        members.Add(new BandMember
                        {
                            BandId = reader.GetInt32("band_id"),
                            UserId = reader.GetInt32("user_id"),
                            Founder = reader.GetBoolean("founder")
                        });
                    }
                }
            }
            return members;
        }

        public List<BandMember> GetMembersByBandID(int band_id)
        {
            var members = new List<BandMember>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM band_members WHERE band_id = @band_id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@band_id", band_id);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            members.Add(new BandMember
                            {
                                BandId = reader.GetInt32("band_id"),
                                UserId = reader.GetInt32("user_id"),
                                Founder = reader.GetBoolean("founder")
                            });
                        }
                    }
                }
            }
            return members;
        }

        public List<BandMember> GetMembersByUserID(int user_id)
        {
            var members = new List<BandMember>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM band_members WHERE user_id = @user_id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@user_id", user_id);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            members.Add(new BandMember
                            {
                                BandId = reader.GetInt32("band_id"),
                                UserId = reader.GetInt32("user_id"),
                                Founder = reader.GetBoolean("founder")
                            });
                        }
                    }
                }
            }
            return members;
        }

        public virtual bool IsUserFounderOfBand(int userId, int bandId)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = @"SELECT COUNT(*) FROM band_members 
                         WHERE user_id = @userId AND band_id = @bandId AND founder = TRUE";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);
                    command.Parameters.AddWithValue("@bandId", bandId);

                    var count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        public virtual void Add(BandMemberPost member)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO band_members (band_id, user_id, founder) VALUES (@band_id, @user_id, @founder)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@band_id", member.BandId);
                    command.Parameters.AddWithValue("@user_id", member.UserId);
                    command.Parameters.AddWithValue("@founder", member.Founder);

                    try
                    {
                        command.ExecuteNonQuery();
                    }
                    catch (MySqlException ex)
                    {
                        if (ex.Number == 1452) // ER_NO_REFERENCED_ROW_2 (FK constraint fails)
                        {
                            throw new InvalidOperationException("A banda ou o utilizador não existem.");
                        }

                        throw;
                    }
                }
            }
        }


        public void Delete(int bandId, int userId)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM band_members WHERE band_id = @band_id AND user_id = @user_id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@band_id", bandId);
                    command.Parameters.AddWithValue("@user_id", userId);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}

