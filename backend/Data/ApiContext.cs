using MySql.Data.MySqlClient;

namespace backend.Data
{
    public class ApiContext
    {

        private readonly string _connectionString;

        public ApiContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

    }
}
