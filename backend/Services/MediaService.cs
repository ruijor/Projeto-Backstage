using backend.Data;
using backend.Models;
using MySql.Data.MySqlClient;
using System.Data;

namespace backend.Services
{
    public class MediaService
    {
        private readonly ApiContext _context;

        public MediaService(ApiContext context)
        {
            _context = context;
        }

        public virtual async Task AddMediaAsync(MediaUpload mediaUpload)
        {
            var filesDirectory = Path.Combine(Directory.GetCurrentDirectory(), "files");
            if (!Directory.Exists(filesDirectory))
            {
                Directory.CreateDirectory(filesDirectory);
            }

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(mediaUpload.File.FileName)}";
            var filePath = Path.Combine(filesDirectory, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await mediaUpload.File.CopyToAsync(stream);
            }

            using var connection = _context.GetConnection();
            await connection.OpenAsync();

            string query = "INSERT INTO media (entity_id, entity_type, media_type, name) " +
                           "VALUES (@entity_id, @entity_type, @media_type, @name)";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@entity_id", mediaUpload.EntityId);
            command.Parameters.AddWithValue("@entity_type", mediaUpload.EntityType);
            command.Parameters.AddWithValue("@media_type", mediaUpload.MediaType);
            command.Parameters.AddWithValue("@name", fileName);

            await command.ExecuteNonQueryAsync();
        }

        public virtual async Task<Media?> GetMediaByIdAsync(int id)
        {
            using var connection = _context.GetConnection();
            await connection.OpenAsync();

            string query = "SELECT id, entity_id, entity_type, media_type, name FROM media WHERE id = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Media
                {
                    Id = reader.GetInt32("id"),
                    EntityId = reader.GetInt32("entity_id"),
                    EntityType = reader.GetString("entity_type"),
                    MediaType = reader.GetString("media_type"),
                    Name = reader.GetString("name"),
                };
            }

            return null;
        }

        public virtual async Task<List<Media>> GetAllMediaAsync(int entityId, string entityType)
        { 
            var mediaList = new List<Media>();

            using var connection = _context.GetConnection();
            await connection.OpenAsync();

            string query = "SELECT id, entity_id, entity_type, media_type, name FROM media WHERE entity_id = @entity_id AND entity_type = @entity_type";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@entity_id", entityId);
            command.Parameters.AddWithValue("@entity_type", entityType);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                mediaList.Add(new Media
                {
                    Id = reader.GetInt32("id"),
                    EntityId = reader.GetInt32("entity_id"),
                    EntityType = reader.GetString("entity_type"),
                    MediaType = reader.GetString("media_type"),
                    Name = reader.GetString("name"),
                });
            }

            return mediaList;
        }

        public virtual async Task<bool> UpdateMediaAsync(int id, MediaUpdate mediaUpdate)
        {
            var filesDirectory = Path.Combine(Directory.GetCurrentDirectory(), "files");
            if (!Directory.Exists(filesDirectory))
            {
                Directory.CreateDirectory(filesDirectory);
            }

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(mediaUpdate.File.FileName)}";
            var filePath = Path.Combine(filesDirectory, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await mediaUpdate.File.CopyToAsync(stream);
            }

            using var connection = _context.GetConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE media 
                SET media_type = @media_type, 
                    name = @name 
                WHERE id = @id";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@media_type", mediaUpdate.MediaType);
            command.Parameters.AddWithValue("@name", fileName);

            int rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public virtual async Task<bool> DeleteMediaAsync(int id)
        {
            using var connection = _context.GetConnection();
            await connection.OpenAsync();

            string query = "SELECT name FROM media WHERE id = @id";
            using var selectCommand = new MySqlCommand(query, connection);
            selectCommand.Parameters.AddWithValue("@id", id);

            var fileName = (string?)await selectCommand.ExecuteScalarAsync();
            if (fileName != null)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "files", fileName);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }

            string deleteQuery = "DELETE FROM media WHERE id = @id";
            using var deleteCommand = new MySqlCommand(deleteQuery, connection);
            deleteCommand.Parameters.AddWithValue("@id", id);

            int rowsAffected = await deleteCommand.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
    }
}
