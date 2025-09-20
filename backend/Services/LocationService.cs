using MySql.Data.MySqlClient;
using System.Collections.Generic;
using backend.Data;
using backend.Models;

namespace backend.Services
{
    public class LocationService
    {

        private readonly ApiContext _context;

        public LocationService(ApiContext context)
        {
            _context = context;
        }

        public virtual List<Location> GetAllLocation()
        {
            var location = new List<Location>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM location";
                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        location.Add(new Location
                        {
                            ID = reader.GetInt32("id"),
                            district = reader.GetString("district"),
                            municipality = reader.GetString("municipality"),
                            locality = reader.GetString("locality"),
                            postcode = reader.GetString("postcode"),
                            street = reader.GetString("street")
                        });
                    }
                }
            }
            return location;
        }

        public virtual Location? GetLocationById(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM location WHERE ID = @ID";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Location
                            {
                                ID = reader.GetInt32("id"),
                                district = reader.GetString("district"),
                                municipality = reader.GetString("municipality"),
                                locality = reader.GetString("locality"),
                                postcode = reader.GetString("postcode"),
                                street = reader.GetString("street")
                            };
                        }
                    }
                }
            }
            return null;
        }

        public virtual void AddLocation(LocationPostPut location)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO location (district, municipality, locality, postcode, street) VALUES (@district, @municipality, @locality, @postcode, @street)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@district", location.district);
                    command.Parameters.AddWithValue("@municipality", location.municipality);
                    command.Parameters.AddWithValue("@locality", location.locality);
                    command.Parameters.AddWithValue("@postcode", location.postcode);
                    command.Parameters.AddWithValue("@street", location.street);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual void UpdateLocation(int id, LocationPostPut location)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "UPDATE location SET district = @district, municipality = @municipality, locality = @locality, postcode = @postcode, street = @street WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@district", location.district);
                    command.Parameters.AddWithValue("@municipality", location.municipality);
                    command.Parameters.AddWithValue("@locality", location.locality);
                    command.Parameters.AddWithValue("@postcode", location.postcode);
                    command.Parameters.AddWithValue("@street", location.street);
                    command.ExecuteNonQuery();
                }
            }
        }

    }
}
