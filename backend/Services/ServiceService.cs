using MySql.Data.MySqlClient;
using System.Collections.Generic;
using backend.Data;
using backend.Models;

namespace backend.Services
{
    public class ServiceService
    {
        private readonly ApiContext _context;

        public ServiceService(ApiContext context)
        {
            _context = context;
        }

        public virtual List<Service> GetAllServices()
        {
            var services = new List<Service>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM services";
                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        services.Add(new Service
                        {
                            Id = reader.GetInt32("id"),
                            Owner = reader.GetInt32("owner"),
                            Price = reader.GetDouble("price"),
                            Description = reader.GetString("description")
                        });
                    }
                }
            }
            return services;
        }

        public virtual Service? GetServiceById(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM services WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Service
                            {
                                Id = reader.GetInt32("id"),
                                Owner = reader.GetInt32("owner"),
                                Price = reader.GetDouble("price"),
                                Description = reader.GetString("description")
                            };
                        }
                    }
                }
            }
            return null;
        }

        public virtual void AddService(ServicePostPut service)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO services (owner, price, description) VALUES (@owner, @price, @description)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@owner", service.Owner);
                    command.Parameters.AddWithValue("@price", service.Price);
                    command.Parameters.AddWithValue("@description", service.Description);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual void UpdateService(int id, ServicePostPut service)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "UPDATE services SET owner = @owner, price = @price, description = @description WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@owner", service.Owner);
                    command.Parameters.AddWithValue("@price", service.Price);
                    command.Parameters.AddWithValue("@description", service.Description);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual void DeleteService(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM services WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
