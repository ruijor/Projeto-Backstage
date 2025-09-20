using MySql.Data.MySqlClient;
using backend.Data;
using backend.Models;
using System.Collections.Generic;

namespace backend.Services
{
    public class MessageService
    {
        private readonly ApiContext _context;

        public MessageService(ApiContext context)
        {
            _context = context;
        }

        public virtual List<Message> GetAll()
        {
            var messages = new List<Message>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM message ORDER BY timestamp ASC";
                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        messages.Add(new Message
                        {
                            Id = reader.GetInt32("id"),
                            BandId = reader.IsDBNull(reader.GetOrdinal("band_id")) ? null : reader.GetInt32("band_id"),
                            UserId = reader.GetInt32("user_id"),
                            UserRecipient = reader.IsDBNull(reader.GetOrdinal("user_recipient")) ? null : reader.GetInt32("user_recipient"),
                            Content = reader.GetString("message"),
                            Timestamp = reader.GetDateTime("timestamp")
                        });
                    }
                }
            }
            return messages;
        }

        public virtual List<Message> GetPrivateMessages(int user1, int user2)
        {
            var messages = new List<Message>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT * FROM message
                    WHERE ((user_id = @user1 AND user_recipient = @user2)
                        OR (user_id = @user2 AND user_recipient = @user1))
                    ORDER BY timestamp ASC";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@user1", user1);
                    command.Parameters.AddWithValue("@user2", user2);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            messages.Add(new Message
                            {
                                Id = reader.GetInt32("id"),
                                BandId = reader.IsDBNull(reader.GetOrdinal("band_id")) ? null : reader.GetInt32("band_id"),
                                UserId = reader.GetInt32("user_id"),
                                UserRecipient = reader.GetInt32("user_recipient"),
                                Content = reader.GetString("message"),
                                Timestamp = reader.GetDateTime("timestamp")
                            });
                        }
                    }
                }
            }
            return messages;
        }

        public virtual List<Message> GetBandMessages(int bandId)
        {
            var messages = new List<Message>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM message WHERE band_id = @band_id ORDER BY timestamp ASC";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@band_id", bandId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            messages.Add(new Message
                            {
                                Id = reader.GetInt32("id"),
                                BandId = reader.GetInt32("band_id"),
                                UserId = reader.GetInt32("user_id"),
                                UserRecipient = reader.IsDBNull(reader.GetOrdinal("user_recipient")) ? null : reader.GetInt32("user_recipient"),
                                Content = reader.GetString("message"),
                                Timestamp = reader.GetDateTime("timestamp")
                            });
                        }
                    }
                }
            }
            return messages;
        }

        public virtual void SendMessage(MessagePostPut message)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();

                string query = "";
                var isBandMessage = message.BandId.HasValue;
                var isPrivateMessage = message.UserRecipient.HasValue;

                if (isBandMessage && !isPrivateMessage)
                {
                    // Mensagem de banda (grupo)
                    query = "INSERT INTO message (band_id, user_id, message, timestamp) " +
                            "VALUES (@band_id, @user_id, @message, @timestamp)";
                }
                else if (!isBandMessage && isPrivateMessage)
                {
                    // Mensagem privada entre users
                    query = "INSERT INTO message (user_id, user_recipient, message, timestamp, band_id) " +
                            "VALUES (@user_id, @user_recipient, @message, @timestamp, NULL)";
                }
                else
                {
                    throw new Exception("Mensagem inválida: deve ter bandId ou userRecipient, mas não ambos.");
                }

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@user_id", message.UserId);
                    command.Parameters.AddWithValue("@message", message.Content);
                    command.Parameters.AddWithValue("@timestamp", DateTime.Now);

                    if (isBandMessage)
                        command.Parameters.AddWithValue("@band_id", message.BandId);
                    if (isPrivateMessage)
                        command.Parameters.AddWithValue("@user_recipient", message.UserRecipient);

                    command.ExecuteNonQuery();
                }
            }
        }


        public virtual void Delete(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM message WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
