using MySql.Data.MySqlClient;
using backend.Data;
using backend.Models;
using System.Collections.Generic;

namespace backend.Services
{
    public class QualificationService
    {
        private readonly ApiContext _context;

        public QualificationService(ApiContext context)
        {
            _context = context;
        }

        public virtual List<Qualification> GetAll()
        {
            var qualifications = new List<Qualification>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM qualification";
                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        qualifications.Add(new Qualification
                        {
                            Id = reader.GetInt32("id"),
                            SkillId = reader.GetInt32("skill_id"),
                            Company = reader.GetString("company")
                        });
                    }
                }
            }
            return qualifications;
        }

        public virtual Qualification? GetById(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM qualification WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Qualification
                            {
                                Id = reader.GetInt32("id"),
                                SkillId = reader.GetInt32("skill_id"),
                                Company = reader.GetString("company")
                            };
                        }
                    }
                }
            }
            return null;
        }

        public virtual void Add(QualificationPostPut qualification)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO qualification (skill_id, company) VALUES (@skill_id, @company)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@skill_id", qualification.SkillId);
                    command.Parameters.AddWithValue("@company", qualification.Company);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual void Update(int id, QualificationPostPut qualification)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "UPDATE qualification SET skill_id = @skill_id, company = @company WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@skill_id", qualification.SkillId);
                    command.Parameters.AddWithValue("@company", qualification.Company);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual void Delete(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM qualification WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual bool IsSkillOwnedByUser(int skillId, int userId)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM skills WHERE id = @skillId AND user_id = @userId";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@skillId", skillId);
                    command.Parameters.AddWithValue("@userId", userId);
                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
        }

    }
}
