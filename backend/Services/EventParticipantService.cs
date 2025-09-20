using backend.Data;
using backend.Models;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace backend.Services
{
    public class EventParticipantService
    {
        private readonly ApiContext _context;

        public EventParticipantService(ApiContext context)
        {
            _context = context;
        }

        public virtual List<EventParticipant> GetAll()
        {
            var list = new List<EventParticipant>();
            using var connection = _context.GetConnection();
            connection.Open();

            var query = "SELECT * FROM event_participant";
            using var command = new MySqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new EventParticipant
                {
                    EventId = reader.GetInt32("event_id"),
                    EntityId = reader.GetInt32("entity_id"),
                    EntityType = reader.GetString("entity_type"),
                    Accepted = reader.GetBoolean("accepted"),
                    Public = reader.GetBoolean("public")
                });
            }

            return list;
        }


        public virtual EventParticipant? GetSpecificParticipant(int eventId, int entityId, string entityType)
        {
            using var connection = _context.GetConnection();
            connection.Open();

            string query = "SELECT * FROM event_participant WHERE event_id = @eventId AND entity_id = @entityId AND entity_type = @entityType";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@eventId", eventId);
            command.Parameters.AddWithValue("@entityId", entityId);
            command.Parameters.AddWithValue("@entityType", entityType);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new EventParticipant
                {
                    EventId = reader.GetInt32("event_id"),
                    EntityId = reader.GetInt32("entity_id"),
                    EntityType = reader.GetString("entity_type"),
                    Accepted = reader.GetBoolean("accepted"),
                    Public = reader.GetBoolean("public")
                };
            }

            return null;
        }


        public virtual List<EventParticipant> GetParticipantsByEventId(int eventId)
        {
            var list = new List<EventParticipant>();
            using var connection = _context.GetConnection();
            connection.Open();

            var query = "SELECT * FROM event_participant WHERE event_id = @eventId";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@eventId", eventId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new EventParticipant
                {
                    EventId = reader.GetInt32("event_id"),
                    EntityId = reader.GetInt32("entity_id"),
                    EntityType = reader.GetString("entity_type"),
                    Accepted = reader.GetBoolean("accepted"),
                    Public = reader.GetBoolean("public")
                });
            }

            return list;
        }


        public virtual List<EventParticipant> GetEventsParticipedByEntity(int entityId, string entityType)
        {
            var list = new List<EventParticipant>();
            using var connection = _context.GetConnection();
            connection.Open();

            var query = "SELECT event_id FROM event_participant WHERE entity_id = @entityId AND entity_type = @entityType";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@entityId", entityId);
            command.Parameters.AddWithValue("@entityType", entityType);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new EventParticipant
                {
                    EventId = reader.GetInt32("event_id")
                });
            }

            return list;
        }

        public virtual void UpdateParticipantAccStatus(int eventId, int entityId, string entityType, EventParticipant ep)
        {
            using var connection = _context.GetConnection();
            connection.Open();

            string query = "UPDATE event_participant SET accepted = @accepted, public = @public WHERE event_id = @eventId AND entity_id = @entityId AND entity_type = @entityType";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@eventId", eventId);
            command.Parameters.AddWithValue("@entityId", entityId);
            command.Parameters.AddWithValue("@entityType", entityType);
            command.Parameters.AddWithValue("@accepted", ep.Accepted);
            command.Parameters.AddWithValue("@public", ep.Public);

            command.ExecuteNonQuery();
        }


        public virtual void AddParticipant(EventParticipant ep)
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var query = "INSERT INTO event_participant (event_id, entity_id, entity_type, accepted, public) VALUES (@eventId, @entityId, @entityType, @accepted, @public)";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@eventId", ep.EventId);
            command.Parameters.AddWithValue("@entityId", ep.EntityId);
            command.Parameters.AddWithValue("@entityType", ep.EntityType);
            command.Parameters.AddWithValue("@accepted", ep.Accepted);
            command.Parameters.AddWithValue("@public", ep.Public);

            command.ExecuteNonQuery();
        }

        public virtual bool RemoveParticipant(int eventId, int entityId, string entityType)
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var query = "DELETE FROM event_participant WHERE event_id = @eventId AND entity_id = @entityId AND entity_type = @entityType";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@eventId", eventId);
            command.Parameters.AddWithValue("@entityId", entityId);
            command.Parameters.AddWithValue("@entityType", entityType);

            return command.ExecuteNonQuery() > 0;
        }
    }
}
