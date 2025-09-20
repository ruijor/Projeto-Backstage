using backend.Data;
using backend.Models;
using MySql.Data.MySqlClient;

namespace backend.Services
{
    public class BandVacancyService
    {
        private readonly ApiContext _context;

        public BandVacancyService(ApiContext context)
        {
            _context = context;
        }

        // GET: Listar todas as vagas
        public virtual List<BandVacancy> GetAll()
        {
            var vacancies = new List<BandVacancy>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM band_vacancy";
                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        vacancies.Add(new BandVacancy
                        {
                            Id = reader.GetInt32("id"),
                            BandId = reader.GetInt32("band_id"),
                            Category = reader.GetString("category"),
                            Instrument = reader.GetString("instrument"),
                            Genre = reader.GetString("genre"),
                            Experience = reader.GetInt32("experience")
                        });
                    }
                }
            }
            return vacancies;
        }

        public virtual List<BandVacancy> GetByBandId(int bandId)
        {
            var vacancies = new List<BandVacancy>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM band_vacancy WHERE band_id = @bandId";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@bandId", bandId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            vacancies.Add(new BandVacancy
                            {
                                Id = reader.GetInt32("id"),
                                BandId = reader.GetInt32("band_id"),
                                Category = reader.GetString("category"),
                                Instrument = reader.GetString("instrument"),
                                Genre = reader.GetString("genre"),
                                Experience = reader.GetInt32("experience")
                            });
                        }
                    }
                }
            }
            return vacancies;
        }

        // GET by Id: Buscar uma vaga pela ID
        public virtual BandVacancy? GetById(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM band_vacancy WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new BandVacancy
                            {
                                Id = reader.GetInt32("id"),
                                BandId = reader.GetInt32("band_id"),
                                Category = reader.GetString("category"),
                                Instrument = reader.GetString("instrument"),
                                Genre = reader.GetString("genre"),
                                Experience = reader.GetInt32("experience")
                            };
                        }
                    }
                }
            }
            return null;
        }

        // POST: Adicionar uma vaga
        public virtual void Add(BandVacancyPostPut vacancy)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO band_vacancy (band_id, category, instrument, genre, experience) " +
                               "VALUES (@band_id, @category, @instrument, @genre, @experience)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@band_id", vacancy.BandId);
                    command.Parameters.AddWithValue("@category", vacancy.Category);
                    command.Parameters.AddWithValue("@instrument", vacancy.Instrument);
                    command.Parameters.AddWithValue("@genre", vacancy.Genre);
                    command.Parameters.AddWithValue("@experience", vacancy.Experience);
                    command.ExecuteNonQuery();
                }
            }
        }

        // PUT: Atualizar uma vaga
        public virtual void Update(int id, BandVacancyPostPut vacancy)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "UPDATE band_vacancy SET band_id = @band_id, category = @category, instrument = @instrument, " +
                               "genre = @genre, experience = @experience WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@band_id", vacancy.BandId);
                    command.Parameters.AddWithValue("@category", vacancy.Category);
                    command.Parameters.AddWithValue("@instrument", vacancy.Instrument);
                    command.Parameters.AddWithValue("@genre", vacancy.Genre);
                    command.Parameters.AddWithValue("@experience", vacancy.Experience);
                    command.ExecuteNonQuery();
                }
            }
        }

        // DELETE: Remover uma vaga
        public virtual void Delete(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM band_vacancy WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
