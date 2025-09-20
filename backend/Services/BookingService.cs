using MySql.Data.MySqlClient;
using backend.Data;
using backend.Models;
using System.Collections.Generic;

namespace backend.Services
{
	public class BookingService
	{
		private readonly ApiContext _context;

		public BookingService(ApiContext context)
		{
			_context = context;
		}

		public virtual List<Booking> GetAllBookings()
		{
			var bookings = new List<Booking>();
			using (var connection = _context.GetConnection())
			{
				connection.Open();
				string query = "SELECT * FROM booking";
				using (var command = new MySqlCommand(query, connection))
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						bookings.Add(new Booking
						{
							Id = reader.GetInt32("id"),
							EntityId = reader.GetInt32("entity_id"),
							EntityType = reader.GetString("entity_type"),
							ClientId = reader.GetInt32("client_id"),
							StartDate = reader.GetDateTime("start_date"),
							EndDate = reader.GetDateTime("end_date"),
                            ClientType = reader.GetString("client_type"),
                            Canceled = reader.GetBoolean("canceled")
						});
					}
				}
			}
			return bookings;
		}

        public virtual List<Booking> GetStudioBookings(int studioId)
        {
            var bookings = new List<Booking>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM booking WHERE entity_type = 'studio' AND entity_id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", studioId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bookings.Add(new Booking
                            {
                                Id = reader.GetInt32("id"),
                                EntityId = reader.GetInt32("entity_id"),
                                EntityType = reader.GetString("entity_type"),
                                ClientId = reader.GetInt32("client_id"),
                                ClientType = reader.GetString("client_type"),
                                StartDate = reader.GetDateTime("start_date"),
                                EndDate = reader.GetDateTime("end_date"),
                                Canceled = reader.GetBoolean("canceled")
                            });
                        }
                    }
                }
            }
            return bookings;
        }

        public virtual List<Booking> GetServiceBookings(int serviceId)
        {
            var bookings = new List<Booking>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM booking WHERE entity_type = 'service' AND entity_id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", serviceId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bookings.Add(new Booking
                            {
                                Id = reader.GetInt32("id"),
                                EntityId = reader.GetInt32("entity_id"),
                                EntityType = reader.GetString("entity_type"),
                                ClientId = reader.GetInt32("client_id"),
                                ClientType = reader.GetString("client_type"),
                                StartDate = reader.GetDateTime("start_date"),
                                EndDate = reader.GetDateTime("end_date"),
                                Canceled = reader.GetBoolean("canceled")
                            });
                        }
                    }
                }
            }
            return bookings;
        }

        public virtual List<Booking> GetUserBookings(int userId)
        {
            var bookings = new List<Booking>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM booking WHERE client_type = 'user' AND client_id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bookings.Add(new Booking
                            {
                                Id = reader.GetInt32("id"),
                                EntityId = reader.GetInt32("entity_id"),
                                EntityType = reader.GetString("entity_type"),
                                ClientId = reader.GetInt32("client_id"),
                                ClientType = reader.GetString("client_type"),
                                StartDate = reader.GetDateTime("start_date"),
                                EndDate = reader.GetDateTime("end_date"),
                                Canceled = reader.GetBoolean("canceled")
                            });
                        }
                    }
                }
            }
            return bookings;
        }

        public virtual List<Booking> GetBandBookings(int bandId)
        {
            var bookings = new List<Booking>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM booking WHERE client_type = 'band' AND client_id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", bandId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bookings.Add(new Booking
                            {
                                Id = reader.GetInt32("id"),
                                EntityId = reader.GetInt32("entity_id"),
                                EntityType = reader.GetString("entity_type"),
                                ClientId = reader.GetInt32("client_id"),
                                ClientType = reader.GetString("client_type"),
                                StartDate = reader.GetDateTime("start_date"),
                                EndDate = reader.GetDateTime("end_date"),
                                Canceled = reader.GetBoolean("canceled")
                            });
                        }
                    }
                }
            }
            return bookings;
        }



        public virtual void AddBooking(BookingPostPut booking)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO booking (entity_id, entity_type, client_id, client_type, start_date, end_date, canceled) " +
                               "VALUES (@entityId, @entityType, @clientId, @clientType, @startDate, @endDate, @canceled)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@entityId", booking.EntityId);
                    command.Parameters.AddWithValue("@entityType", booking.EntityType);
                    command.Parameters.AddWithValue("@clientId", booking.ClientId);
                    command.Parameters.AddWithValue("@clientType", booking.ClientType);
                    command.Parameters.AddWithValue("@startDate", booking.StartDate);
                    command.Parameters.AddWithValue("@endDate", booking.EndDate);
                    command.Parameters.AddWithValue("@canceled", booking.Canceled);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual void UpdateBooking(int id, BookingPostPut booking)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "UPDATE booking SET entity_id = @entityId, entity_type = @entityType, client_id = @clientId, client_type = @clientType, " +
                               "start_date = @startDate, end_date = @endDate, canceled = @canceled WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@entityId", booking.EntityId);
                    command.Parameters.AddWithValue("@entityType", booking.EntityType);
                    command.Parameters.AddWithValue("@clientId", booking.ClientId);
                    command.Parameters.AddWithValue("@clientType", booking.ClientType);
                    command.Parameters.AddWithValue("@startDate", booking.StartDate);
                    command.Parameters.AddWithValue("@endDate", booking.EndDate);
                    command.Parameters.AddWithValue("@canceled", booking.Canceled);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual void SetBookingDecision(int id, bool cancel)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "UPDATE booking SET canceled = @cancel WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@cancel", cancel);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
