using backend.Data;
using backend.Models;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace backend.Services
{
    public class EventService
    {
        private readonly ApiContext _context;

        public EventService(ApiContext context)
        {
            _context = context;
        }

        public virtual async Task<List<Event>> GetAllEventsAsync()
        {
            var events = new List<Event>();
            using var connection = _context.GetConnection();
            await connection.OpenAsync();

            var query = "SELECT * FROM event";
            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                events.Add(new Event
                {
                    Id = reader.GetInt32("id"),
                    Name = reader.GetString("name"),
                    StartDate = reader.GetDateTime("start_date"),
                    EndDate = reader.GetDateTime("end_date"),
                    Type = reader.GetString("type"),
                    LocationId = reader.GetInt32("location_id"),
                    BandLimit = reader.GetInt32("band_limit"),
                    Owner = reader.GetInt32("owner")
                });
            }

            return events;
        }

        public virtual async Task<Event?> GetEventByIdAsync(int id)
        {
            using var connection = _context.GetConnection();
            await connection.OpenAsync();

            var query = "SELECT * FROM event WHERE id = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Event
                {
                    Id = reader.GetInt32("id"),
                    Name = reader.GetString("name"),
                    StartDate = reader.GetDateTime("start_date"),
                    EndDate = reader.GetDateTime("end_date"),
                    Type = reader.GetString("type"),
                    LocationId = reader.GetInt32("location_id"),
                    BandLimit = reader.GetInt32("band_limit"),
                    Owner = reader.GetInt32("owner")
                };
            }

            return null;
        }


        public virtual async Task<int> CreateEventAsync(EventPostPut evt)
        {
            using var connection = _context.GetConnection();
            await connection.OpenAsync();

            var query = @"INSERT INTO event (name, start_date, end_date, type, location_id, band_limit, owner)
                  VALUES (@name, @start, @end, @type, @loc, @limit, @owner)";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", evt.Name);
            command.Parameters.AddWithValue("@start", evt.StartDate);
            command.Parameters.AddWithValue("@end", evt.EndDate);
            command.Parameters.AddWithValue("@type", evt.Type);
            command.Parameters.AddWithValue("@loc", evt.LocationId);
            command.Parameters.AddWithValue("@limit", evt.BandLimit);
            command.Parameters.AddWithValue("@owner", evt.Owner);

            await command.ExecuteNonQueryAsync();
            return (int)command.LastInsertedId;
        }

        public virtual async Task<List<Event>> GetEventsByUserIdAsync(int userId)
        {
            var events = new List<Event>();
            using var connection = _context.GetConnection();
            await connection.OpenAsync();

            var query = "SELECT * FROM event WHERE owner = @userId";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@userId", userId);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                events.Add(new Event
                {
                    Id = reader.GetInt32("id"),
                    Name = reader.GetString("name"),
                    StartDate = reader.GetDateTime("start_date"),
                    EndDate = reader.GetDateTime("end_date"),
                    Type = reader.GetString("type"),
                    LocationId = reader.GetInt32("location_id"),
                    BandLimit = reader.GetInt32("band_limit"),
                    Owner = reader.GetInt32("owner")
                });
            }

            return events;
        }


        public virtual async Task<bool> UpdateEventAsync(int id, int userId, EventPostPut evt)
        {
            using var connection = _context.GetConnection();
            await connection.OpenAsync();

            // Verificar se o user é o proprietário do evento
            var ownershipQuery = "SELECT owner FROM event WHERE id = @id";
            using (var ownershipCmd = new MySqlCommand(ownershipQuery, connection))
            {
                ownershipCmd.Parameters.AddWithValue("@id", id);
                var result = await ownershipCmd.ExecuteScalarAsync();
                if (result == null || (int)result != userId)
                {
                    return false; // Não é o proprietário ou evento inexistente
                }
            }

            // Atualizar o evento
            var query = @"UPDATE event SET name=@name, start_date=@start, end_date=@end,
                  type=@type, location_id=@loc, band_limit=@limit WHERE id=@id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", evt.Name);
            command.Parameters.AddWithValue("@start", evt.StartDate);
            command.Parameters.AddWithValue("@end", evt.EndDate);
            command.Parameters.AddWithValue("@type", evt.Type);
            command.Parameters.AddWithValue("@loc", evt.LocationId);
            command.Parameters.AddWithValue("@limit", evt.BandLimit);
            command.Parameters.AddWithValue("@id", id);

            return await command.ExecuteNonQueryAsync() > 0;
        }



        public virtual async Task<bool> DeleteEventAsync(int id, int userId)
        {
            using var connection = _context.GetConnection();
            await connection.OpenAsync();

            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // Verificar se o usuário é o proprietário do evento
                var ownershipQuery = "SELECT owner FROM event WHERE id = @id";
                using (var ownershipCmd = new MySqlCommand(ownershipQuery, connection, (MySqlTransaction)transaction))
                {
                    ownershipCmd.Parameters.AddWithValue("@id", id);
                    var result = await ownershipCmd.ExecuteScalarAsync();
                    if (result == null || (int)result != userId)
                    {
                        return false; // Não é o proprietário ou evento inexistente
                    }
                }

                // Deletar os participantes relacionados ao evento
                var deleteParticipantsQuery = "DELETE FROM event_participant WHERE event_id = @id";
                using (var deleteParticipantsCmd = new MySqlCommand(deleteParticipantsQuery, connection, (MySqlTransaction)transaction))
                {
                    deleteParticipantsCmd.Parameters.AddWithValue("@id", id);
                    await deleteParticipantsCmd.ExecuteNonQueryAsync();
                }

                // Deletar o evento
                var deleteEventQuery = "DELETE FROM event WHERE id = @id";
                using (var deleteEventCmd = new MySqlCommand(deleteEventQuery, connection, (MySqlTransaction)transaction))
                {
                    deleteEventCmd.Parameters.AddWithValue("@id", id);
                    int affectedRows = await deleteEventCmd.ExecuteNonQueryAsync();
                    await transaction.CommitAsync();
                    return affectedRows > 0;
                }
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


    }
}
