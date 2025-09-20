using backend.Data;
using backend.Models;
using MySql.Data.MySqlClient;

namespace backend.Services
{
    public class BandService
    {
        private readonly ApiContext _context;

        public BandService(ApiContext context)
        {
            _context = context;
        }

        public virtual List<Band> GetAllBands()
        {
            var bands = new List<Band>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM band";
                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        bands.Add(new Band
                        {
                            ID = reader.GetInt32("id"),
                            Name = reader.GetString("name"),
                            Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description")
                        });
                    }
                }
            }
            return bands;
        }

        public virtual Band? GetBandById(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM band WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Band
                            {
                                ID = reader.GetInt32("id"),
                                Name = reader.GetString("name"),
                                Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description")
                            };
                        }
                    }
                }
            }
            return null;
        }

        public virtual void AddBand(BandPostPut band, int userId)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Inserir a banda
                        int bandId;
                        string insertBandQuery = "INSERT INTO band (name, description) VALUES (@name, @description)";
                        using (var command = new MySqlCommand(insertBandQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@name", band.Name);
                            command.Parameters.AddWithValue("@description", band.Description);
                            command.ExecuteNonQuery();

                            // Obter o ID da banda recém-criada
                            bandId = Convert.ToInt32(command.LastInsertedId);
                            if (bandId == 0)
                            {
                                throw new Exception("Falha ao obter o ID da banda criada.");
                            }
                        }

                        // Inserir o registro em band_members
                        string insertBandMemberQuery = "INSERT INTO band_members (band_id, user_id, founder) VALUES (@bandId, @userId, @founder)";
                        using (var command = new MySqlCommand(insertBandMemberQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@bandId", bandId);
                            command.Parameters.AddWithValue("@userId", userId);
                            command.Parameters.AddWithValue("@founder", true);
                            int rowsAffected = command.ExecuteNonQuery();

                            // Garantir que o registro foi inserido
                            if (rowsAffected == 0)
                            {
                                throw new Exception("Falha ao inserir registro em band_members.");
                            }
                        }

                        // Confirmar transação
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        // Reverter transação em caso de erro
                        transaction.Rollback();
                        throw new Exception($"Erro ao criar banda: {ex.Message}", ex);
                    }
                }
            }
        }



        public virtual void UpdateBand(int id, BandPostPut band)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "UPDATE band SET name = @name, description = @description WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@name", band.Name);
                    command.Parameters.AddWithValue("@description", band.Description);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual bool IsUserFounderOfBand(int userId, int bandId)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT 1 FROM band_members WHERE user_id = @userId AND band_id = @bandId AND founder = TRUE LIMIT 1";
                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@bandId", bandId);
                    var result = cmd.ExecuteScalar();
                    return result != null;
                }
            }
        }

        public virtual void DeleteBand(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string[] relatedTables = { "band_members", "band_meeting", "message", "band_vacancy" };
                        foreach (var table in relatedTables)
                        {
                            string deleteRelatedQuery = $"DELETE FROM {table} WHERE band_id = @id";
                            using (var cmd = new MySqlCommand(deleteRelatedQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        string deleteBandQuery = "DELETE FROM band WHERE id = @id";
                        using (var cmd = new MySqlCommand(deleteBandQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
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
