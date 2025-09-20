using backend.Data;
using backend.Models;
using MySql.Data.MySqlClient;

namespace backend.Services
{
    public class BandMeetingService
    {
        private readonly ApiContext _context;

        public BandMeetingService(ApiContext context)
        {
            _context = context;
        }

        public virtual List<BandMeeting> GetAll()
        {
            var meetings = new List<BandMeeting>();

            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM band_meeting";
                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        meetings.Add(new BandMeeting
                        {
                            Id = reader.GetInt32("id"),
                            BandId = reader.GetInt32("band_id"),
                            CreatedBy = reader.GetInt32("created_by"),
                            LocationId = reader.GetInt32("location_id"),
                            StartDate = reader.GetDateTime("start_date"),
                            EndDate = reader.GetDateTime("end_date"),
                            Public = reader.GetBoolean("public")
                        });
                    }
                }
            }

            return meetings;
        }

        public virtual BandMeeting? GetById(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM band_meeting WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new BandMeeting
                            {
                                Id = reader.GetInt32("id"),
                                BandId = reader.GetInt32("band_id"),
                                CreatedBy = reader.GetInt32("created_by"),
                                LocationId = reader.GetInt32("location_id"),
                                StartDate = reader.GetDateTime("start_date"),
                                EndDate = reader.GetDateTime("end_date"),
                                Public = reader.GetBoolean("public")
                            };
                        }
                    }
                }
            }

            return null;
        }

        public virtual BandMeeting? GetByBandId(int band_id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM band_meeting WHERE band_id = @band_id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@band_id", band_id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new BandMeeting
                            {
                                Id = reader.GetInt32("id"),
                                BandId = reader.GetInt32("band_id"),
                                CreatedBy = reader.GetInt32("created_by"),
                                LocationId = reader.GetInt32("location_id"),
                                StartDate = reader.GetDateTime("start_date"),
                                EndDate = reader.GetDateTime("end_date"),
                                Public = reader.GetBoolean("public")
                            };
                        }
                    }
                }
            }

            return null;
        }

        public virtual void Add(BandMeetingPostPut meeting)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO band_meeting 
                                (band_id, created_by, location_id, start_date, end_date, public) 
                                VALUES (@band_id, @created_by, @location_id, @start_date, @end_date, @public)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@band_id", meeting.BandId);
                    command.Parameters.AddWithValue("@created_by", meeting.CreatedBy);
                    command.Parameters.AddWithValue("@location_id", meeting.LocationId);
                    command.Parameters.AddWithValue("@start_date", meeting.StartDate);
                    command.Parameters.AddWithValue("@end_date", meeting.EndDate);
                    command.Parameters.AddWithValue("@public", meeting.Public);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual bool IsUserFounderOfBand(int userId, int bandId)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM band_members WHERE band_id = @bandId AND user_id = @userId AND founder = true";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@bandId", bandId);
                    command.Parameters.AddWithValue("@userId", userId);
                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
        }

        public virtual void Update(int id, BandMeetingPostPut meeting)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = @"UPDATE band_meeting SET 
                                band_id = @band_id, 
                                created_by = @created_by, 
                                location_id = @location_id, 
                                start_date = @start_date, 
                                end_date = @end_date, 
                                public = @public 
                                WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@band_id", meeting.BandId);
                    command.Parameters.AddWithValue("@created_by", meeting.CreatedBy);
                    command.Parameters.AddWithValue("@location_id", meeting.LocationId);
                    command.Parameters.AddWithValue("@start_date", meeting.StartDate);
                    command.Parameters.AddWithValue("@end_date", meeting.EndDate);
                    command.Parameters.AddWithValue("@public", meeting.Public);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual void Delete(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int? locationId = null;

                        // Procurar e armazenar o location_id do band_meeting
                        string getLocationIdQuery = "SELECT location_id FROM band_meeting WHERE id = @id";
                        using (var selectCmd = new MySqlCommand(getLocationIdQuery, connection, transaction))
                        {
                            selectCmd.Parameters.AddWithValue("@id", id);
                            var result = selectCmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                locationId = Convert.ToInt32(result);
                        }

                        // apagar o band_meeting primeiro
                        string deleteMeetingQuery = "DELETE FROM band_meeting WHERE id = @id";
                        using (var deleteMeetingCmd = new MySqlCommand(deleteMeetingQuery, connection, transaction))
                        {
                            deleteMeetingCmd.Parameters.AddWithValue("@id", id);
                            deleteMeetingCmd.ExecuteNonQuery();
                        }

                        // Agora apagar o location (se houver um válido)
                        if (locationId.HasValue)
                        {
                            string deleteLocationQuery = "DELETE FROM location WHERE id = @locationId";
                            using (var deleteLocationCmd = new MySqlCommand(deleteLocationQuery, connection, transaction))
                            {
                                deleteLocationCmd.Parameters.AddWithValue("@locationId", locationId.Value);
                                deleteLocationCmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


    }
}
