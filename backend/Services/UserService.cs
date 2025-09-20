using MySql.Data.MySqlClient;
using backend.Data;
using backend.Models;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace backend.Services
{
    public class UserService
    {
        private readonly ApiContext _context;

        public UserService(ApiContext context)
        {
            _context = context;
        }

        public virtual List<User> GetAllUsers()
        {
            var users = new List<User>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM user";
                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            ID = reader.GetInt32("id"),
                            Username = reader.GetString("username"),
                            Name = reader.IsDBNull(reader.GetOrdinal("name")) ? "" : reader.GetString("name"),
                            Surname = reader.IsDBNull(reader.GetOrdinal("surname")) ? "" : reader.GetString("surname"),
                            Age = reader.IsDBNull(reader.GetOrdinal("age")) ? null : reader.GetInt32("age"),
                            Objective = reader.IsDBNull(reader.GetOrdinal("objective")) ? "" : reader.GetString("objective"),
                            PasswordHash = reader.GetString("password"),
                            Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description"),
                            LocationId = reader.IsDBNull(reader.GetOrdinal("location_id")) ? null : reader.GetInt32("location_id")
                        });
                    }
                }
            }
            return users;
        }

        public virtual User? GetUserById(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM user WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                ID = reader.GetInt32("id"),
                                Username = reader.GetString("username"),
                                Name = reader.IsDBNull(reader.GetOrdinal("name")) ? "" : reader.GetString("name"),
                                Surname = reader.IsDBNull(reader.GetOrdinal("surname")) ? "" : reader.GetString("surname"),
                                Age = reader.IsDBNull(reader.GetOrdinal("age")) ? null : reader.GetInt32("age"),
                                Objective = reader.IsDBNull(reader.GetOrdinal("objective")) ? "" : reader.GetString("objective"),
                                PasswordHash = reader.GetString("password"),
                                Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description"),
                                LocationId = reader.IsDBNull(reader.GetOrdinal("location_id")) ? null : reader.GetInt32("location_id")
                            };
                        }
                    }
                }
            }
            return null;
        }

        public virtual User? GetUserByUsername(string username)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM user WHERE username = @username";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                ID = reader.GetInt32("id"),
                                Username = reader.GetString("username"),
                                Name = reader.IsDBNull(reader.GetOrdinal("name")) ? "" : reader.GetString("name"),
                                Surname = reader.IsDBNull(reader.GetOrdinal("surname")) ? "" : reader.GetString("surname"),
                                Age = reader.IsDBNull(reader.GetOrdinal("age")) ? null : reader.GetInt32("age"),
                                Objective = reader.IsDBNull(reader.GetOrdinal("objective")) ? "" : reader.GetString("objective"),
                                PasswordHash = reader.GetString("password"),
                                Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description"),
                                LocationId = reader.IsDBNull(reader.GetOrdinal("location_id")) ? null : reader.GetInt32("location_id")
                            };
                        }
                    }
                }
            }
            return null;
        }


        public virtual void AddUser(UserPostPut user)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();

                // Primeiro, verificamos se o username já existe
                string checkQuery = "SELECT COUNT(*) FROM user WHERE username = @username";
                using (var checkCommand = new MySqlCommand(checkQuery, connection))
                {
                    checkCommand.Parameters.AddWithValue("@username", user.Username);

                    // Se o username já existir, retornamos um erro adequado
                    int userCount = Convert.ToInt32(checkCommand.ExecuteScalar());
                    if (userCount > 0)
                    {
                        throw new Exception("O username já existe.");
                    }
                }

                // Se o username não existe, prosseguimos com a inserção
                string query = "INSERT INTO user (username, name, surname, age, objective, password, description, location_id) " +
                               "VALUES (@username, @name, @surname, @age, @objective, @password, @description, @location_id)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", user.Username);
                    command.Parameters.AddWithValue("@name", user.Name);
                    command.Parameters.AddWithValue("@surname", user.Surname);
                    command.Parameters.AddWithValue("@age", user.Age ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@objective", user.Objective);
                    command.Parameters.AddWithValue("@password", HashPassword(user.Password));
                    command.Parameters.AddWithValue("@description", user.Description);
                    command.Parameters.AddWithValue("@location_id", user.LocationId ?? (object)DBNull.Value);
                    command.ExecuteNonQuery();
                }
            }
        }


        public virtual void UpdateUser(int id, UserPostPut user)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "UPDATE user SET username = @username, name = @name, surname = @surname, age = @age, " +
                               "objective = @objective, description = @description, location_id = @location_id WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@username", user.Username);
                    command.Parameters.AddWithValue("@name", user.Name);
                    command.Parameters.AddWithValue("@surname", user.Surname);
                    command.Parameters.AddWithValue("@age", user.Age ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@objective", user.Objective);
                    command.Parameters.AddWithValue("@description", user.Description);
                    command.Parameters.AddWithValue("@location_id", user.LocationId ?? (object)DBNull.Value);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual void DeleteUser(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Lista de tabelas e colunas relacionadas
                        var relatedTableColumns = new[]
                        {
                    new { Table = "band_members", Column = "user_id" },
                    new { Table = "vacancy_candidate", Column = "user_id" },
                    new { Table = "skills", Column = "user_id" },
                    new { Table = "services", Column = "owner" },
                    new { Table = "studio", Column = "owner" },
                    new { Table = "booking", Column = "client_id" },
                    new { Table = "band_meeting", Column = "created_by" },
                    new { Table = "message", Column = "user_id" },
                    new { Table = "message", Column = "user_recipient" }
                };

                        // Excluir as entradas relacionadas nas tabelas padrão
                        foreach (var entry in relatedTableColumns)
                        {
                            string deleteQuery = $"DELETE FROM {entry.Table} WHERE {entry.Column} = @id";
                            using (var cmd = new MySqlCommand(deleteQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Excluir registos da tabela event_participant
                        string deleteEventParticipantQuery =
                            "DELETE FROM event_participant WHERE entity_id = @id AND entity_type = 'user'";
                        using (var cmd = new MySqlCommand(deleteEventParticipantQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }

                        // Por fim, apagar o próprio utilizador
                        string deleteUserQuery = "DELETE FROM user WHERE id = @id";
                        using (var cmd = new MySqlCommand(deleteUserQuery, connection, transaction))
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

        public virtual User? AuthenticateUser(string username, string password)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM user WHERE username = @username";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var storedHash = reader.GetString("password");
                            var inputHash = HashPassword(password);

                            if (storedHash == inputHash)
                            {
                                return new User
                                {
                                    ID = reader.GetInt32("id"),
                                    Username = reader.GetString("username"),
                                    Name = reader.IsDBNull(reader.GetOrdinal("name")) ? "" : reader.GetString("name"),
                                    Surname = reader.IsDBNull(reader.GetOrdinal("surname")) ? "" : reader.GetString("surname"),
                                    Age = reader.IsDBNull(reader.GetOrdinal("age")) ? null : reader.GetInt32("age"),
                                    Objective = reader.IsDBNull(reader.GetOrdinal("objective")) ? "" : reader.GetString("objective"),
                                    PasswordHash = storedHash,
                                    Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description"),
                                    LocationId = reader.IsDBNull(reader.GetOrdinal("location_id")) ? null : reader.GetInt32("location_id")
                                };
                            }
                        }
                    }
                }
            }
            return null;
        }

        public virtual async Task RegisterUser(Register model)
        {
            using var connection = _context.GetConnection();
            await connection.OpenAsync();
            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // 1. Consultar a GeoAPI
                using var httpClient = new HttpClient();
                var response = await httpClient.GetStringAsync($"https://json.geoapi.pt/cp/{model.Location.postcode}");
                var geoData = JsonConvert.DeserializeObject<dynamic>(response);

                if (geoData == null || geoData["Distrito"] == null)
                {
                    throw new Exception("Código postal inválido ou não encontrado.");
                }

                model.Location.district = geoData["Distrito"];
                model.Location.municipality = geoData["Concelho"];
                model.Location.locality = geoData["Localidade"];
                model.Location.street = geoData["partes"][0]["Artéria"] ?? string.Empty;

                // 2. Inserir localização
                int locationId;
                var locationQuery = @"INSERT INTO location (district, municipality, locality, postcode, street) 
                              VALUES (@district, @municipality, @locality, @postcode, @street);
                              SELECT LAST_INSERT_ID();";

                using (var cmd = new MySqlCommand(locationQuery, connection, transaction))
                {
                    cmd.Parameters.AddWithValue("@district", model.Location.district);
                    cmd.Parameters.AddWithValue("@municipality", model.Location.municipality);
                    cmd.Parameters.AddWithValue("@locality", model.Location.locality);
                    cmd.Parameters.AddWithValue("@postcode", model.Location.postcode);
                    cmd.Parameters.AddWithValue("@street", model.Location.street);

                    locationId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }

                // 3. Verificar se o username já existe
                var checkQuery = "SELECT COUNT(*) FROM user WHERE username = @username";
                using (var checkCmd = new MySqlCommand(checkQuery, connection, transaction))
                {
                    checkCmd.Parameters.AddWithValue("@username", model.User.Username);
                    var userCount = Convert.ToInt32(await checkCmd.ExecuteScalarAsync());
                    if (userCount > 0)
                    {
                        throw new Exception("O username já existe.");
                    }
                }

                // 4. Inserir utilizador
                int userId;
                var userQuery = @"INSERT INTO user (username, name, surname, age, objective, password, description, location_id)
                          VALUES (@username, @name, @surname, @age, @objective, @password, @description, @location_id);
                          SELECT LAST_INSERT_ID();";

                using (var cmd = new MySqlCommand(userQuery, connection, transaction))
                {
                    cmd.Parameters.AddWithValue("@username", model.User.Username);
                    cmd.Parameters.AddWithValue("@name", model.User.Name);
                    cmd.Parameters.AddWithValue("@surname", model.User.Surname);
                    cmd.Parameters.AddWithValue("@age", model.User.Age ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@objective", model.User.Objective);
                    cmd.Parameters.AddWithValue("@password", HashPassword(model.User.Password));
                    cmd.Parameters.AddWithValue("@description", model.User.Description);
                    cmd.Parameters.AddWithValue("@location_id", locationId);

                    userId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }

                // 5. Inserir skills
                var skillQuery = @"INSERT INTO skills (user_id, category, instrument, genre, experience)
                           VALUES (@user_id, @category, @instrument, @genre, @experience)";
                foreach (var skill in model.Skills)
                {
                    using var cmd = new MySqlCommand(skillQuery, connection, transaction);
                    cmd.Parameters.AddWithValue("@user_id", userId);
                    cmd.Parameters.AddWithValue("@category", skill.Category);
                    cmd.Parameters.AddWithValue("@instrument", skill.Instrument);
                    cmd.Parameters.AddWithValue("@genre", skill.Genre);
                    cmd.Parameters.AddWithValue("@experience", skill.Experience);
                    await cmd.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
