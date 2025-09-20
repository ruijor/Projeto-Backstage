using MySql.Data.MySqlClient;
using backend.Data;
using backend.Models;

namespace backend.Services
{
    public class VacancyCandidateService
    {
        private readonly ApiContext _context;

        public VacancyCandidateService(ApiContext context)
        {
            _context = context;
        }

        public  virtual List<VacancyCandidate> GetAll()
        {
            var candidates = new List<VacancyCandidate>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM vacancy_candidate";
                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        candidates.Add(new VacancyCandidate
                        {
                            VacancyId = reader.GetInt32("vacancy_id"),
                            UserId = reader.GetInt32("user_id"),
                            Approved = reader.GetBoolean("approved")
                        });
                    }
                }
            }
            return candidates;
        }

        public virtual void Add(VacancyCandidatePost candidate)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();

                // Verificar se vacancy_id e user_id existem
                var checkQuery = "SELECT COUNT(*) FROM band_vacancy WHERE id = @vacancy_id";
                using (var checkCmd = new MySqlCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@vacancy_id", candidate.VacancyId);
                    var exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                    if (!exists)
                        throw new Exception("VacancyId não existe.");
                }

                checkQuery = "SELECT COUNT(*) FROM user WHERE id = @user_id";
                using (var checkCmd = new MySqlCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@user_id", candidate.UserId);
                    var exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                    if (!exists)
                        throw new Exception("UserId não existe.");
                }

                string query = "INSERT INTO vacancy_candidate (vacancy_id, user_id, approved) " +
                               "VALUES (@vacancy_id, @user_id, false)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@vacancy_id", candidate.VacancyId);
                    command.Parameters.AddWithValue("@user_id", candidate.UserId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual void Update(VacancyCandidatePost candidate)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();

                string query = "UPDATE vacancy_candidate SET approved = @approved WHERE vacancy_id = @vacancy_id AND user_id = @user_id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@approved", candidate.Approved);
                    command.Parameters.AddWithValue("@vacancy_id", candidate.VacancyId);
                    command.Parameters.AddWithValue("@user_id", candidate.UserId);

                    var rows = command.ExecuteNonQuery();
                    if (rows == 0)
                        throw new Exception("Candidatura não encontrada.");
                }
            }
        }


        public virtual void Delete(int vacancyId, int userId)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM vacancy_candidate WHERE vacancy_id = @vacancy_id AND user_id = @user_id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@vacancy_id", vacancyId);
                    command.Parameters.AddWithValue("@user_id", userId);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
