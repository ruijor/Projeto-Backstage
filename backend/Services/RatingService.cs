using MySql.Data.MySqlClient;
using backend.Data;
using backend.Models;
using System.Collections.Generic;

namespace backend.Services
{
    public class RatingService
    {
        private readonly ApiContext _context;

        public RatingService(ApiContext context)
        {
            _context = context;
        }

        // Obter todos os ratings
        public virtual List<Rating> GetAllRatings()
        {
            var ratings = new List<Rating>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM rating";
                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ratings.Add(new Rating
                        {
                            Id = reader.GetInt32("id"),
                            BookingId = reader.GetInt32("booking_id"),
                            RatingScore = reader.GetInt32("rating_score"),
                            Comment = reader.IsDBNull(reader.GetOrdinal("comment")) ? "" : reader.GetString("comment")
                        });
                    }
                }
            }
            return ratings;
        }

        // Obter rating por BookingId
        public virtual Rating GetRatingByBookingId(int bookingId)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM rating WHERE booking_id = @bookingId";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@bookingId", bookingId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Rating
                            {
                                Id = reader.GetInt32("id"),
                                BookingId = reader.GetInt32("booking_id"),
                                RatingScore = reader.GetInt32("rating_score"),
                                Comment = reader.IsDBNull(reader.GetOrdinal("comment")) ? "" : reader.GetString("comment")
                            };
                        }
                        else
                        {
                            // Se não encontrar o bookingId, lança a exceção
                            throw new NotFoundException($"Rating not found for bookingId: {bookingId}");
                        }
                    }
                }
            }
        }

        public virtual List<Rating> GetRatingsForStudio(int entityId)
        {
            var ratings = new List<Rating>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = @"
            SELECT r.id, r.booking_id, r.rating_score, r.comment
            FROM rating r
            JOIN booking b ON r.booking_id = b.id
            WHERE b.entity_id = @entityId AND b.entity_type = 'studio'";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@entityId", entityId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ratings.Add(new Rating
                            {
                                Id = reader.GetInt32("id"),
                                BookingId = reader.GetInt32("booking_id"),
                                RatingScore = reader.GetInt32("rating_score"),
                                Comment = reader.IsDBNull(reader.GetOrdinal("comment")) ? "" : reader.GetString("comment")
                            });
                        }
                    }
                }
            }

            return ratings;
        }


        // Adicionar novo rating
        public virtual void AddRating(RatingPostPut rating)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO rating (booking_id, rating_score, comment) " +
                               "VALUES (@bookingId, @ratingScore, @comment)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@bookingId", rating.BookingId);
                    command.Parameters.AddWithValue("@ratingScore", rating.RatingScore);
                    command.Parameters.AddWithValue("@comment", rating.Comment);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Atualizar rating existente
        public virtual void UpdateRating(int id, RatingPostPut rating)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "UPDATE rating SET rating_score = @ratingScore, comment = @comment " +
                               "WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@ratingScore", rating.RatingScore);
                    command.Parameters.AddWithValue("@comment", rating.Comment);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Eliminar rating por ID
        public virtual void DeleteRating(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM rating WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }

    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }

}
