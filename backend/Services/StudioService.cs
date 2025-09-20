using MySql.Data.MySqlClient;
using System.Collections.Generic;
using backend.Data;
using backend.Models;

namespace backend.Services
{
    public class StudioService
    {
        private readonly ApiContext _context;

        public StudioService(ApiContext context)
        {
            _context = context;
        }

        public virtual List<Studio> GetAllStudios()
        {
            var studios = new List<Studio>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM studio";
                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        studios.Add(new Studio
                        {
                            Id = reader.GetInt32("id"),
                            Type = reader.GetString("type"),
                            PriceCoverage = reader.GetDouble("price_coverage"),
                            LocationId = reader.GetInt32("location_id"),
                            Owner = reader.GetInt32("owner")
                        });
                    }
                }
            }
            return studios;
        }

        public virtual Studio? GetStudioById(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM studio WHERE ID = @ID";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Studio
                            {
                                Id = reader.GetInt32("id"),
                                Type = reader.GetString("type"),
                                PriceCoverage = reader.GetDouble("price_coverage"),
                                LocationId = reader.GetInt32("location_id"),
                                Owner = reader.GetInt32("owner")
                            };
                        }
                    }
                }
            }
            return null;
        }

        public virtual int AddStudio(StudioPostPut studio)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO studio (type, price_coverage, location_id, owner) VALUES (@type, @price_coverage, @location_id, @owner)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@type", studio.Type);
                    command.Parameters.AddWithValue("@price_coverage", studio.PriceCoverage);
                    command.Parameters.AddWithValue("@location_id", studio.LocationId);
                    command.Parameters.AddWithValue("@owner", studio.Owner);
                    command.ExecuteNonQuery();

                    return (int)command.LastInsertedId;
                }
            }
        }

        public virtual List<Studio> GetStudioByUserId(int userId)
        {
            var studios = new List<Studio>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM studio WHERE owner = @userId";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            studios.Add(new Studio
                            {
                                Id = reader.GetInt32("id"),
                                Type = reader.GetString("type"),
                                PriceCoverage = reader.GetDouble("price_coverage"),
                                LocationId = reader.GetInt32("location_id"),
                                Owner = reader.GetInt32("owner")
                            });
                        }
                    }
                }
            }
            return studios;
        }

        public virtual void UpdateStudio(int id, StudioPostPut studio)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "UPDATE studio SET type = @type, price_coverage = @price_coverage, location_id = @location_id, owner = @owner WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@type", studio.Type);
                    command.Parameters.AddWithValue("@price_coverage", studio.PriceCoverage);
                    command.Parameters.AddWithValue("@location_id", studio.LocationId);
                    command.Parameters.AddWithValue("@owner", studio.Owner);
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }


        public virtual void DeleteStudio(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Buscar o location_id associado ao estúdio
                        int locationId = 0;
                        string getLocationQuery = "SELECT location_id FROM studio WHERE id = @id";
                        using (var cmd = new MySqlCommand(getLocationQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            var result = cmd.ExecuteScalar();
                            if (result != null)
                            {
                                locationId = Convert.ToInt32(result);
                            }
                        }

                        // 2. Apagar os eventos associados ao location_id
                        if (locationId != 0)
                        {
                            string deleteEventsQuery = "DELETE FROM event WHERE location_id = @locId";
                            using (var cmd = new MySqlCommand(deleteEventsQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@locId", locationId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 3. Apagar o estúdio
                        string deleteStudioQuery = "DELETE FROM studio WHERE id = @id";
                        using (var cmd = new MySqlCommand(deleteStudioQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }

                        // 4. Apagar a localização associada
                        if (locationId != 0)
                        {
                            string deleteLocationQuery = "DELETE FROM location WHERE id = @locId";
                            using (var cmd = new MySqlCommand(deleteLocationQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@locId", locationId);
                                cmd.ExecuteNonQuery();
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
