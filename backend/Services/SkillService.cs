using MySql.Data.MySqlClient;
using backend.Data;
using backend.Models;
using System.Collections.Generic;

namespace backend.Services
{
    public class SkillService
    {
        private readonly ApiContext _context;

        public SkillService(ApiContext context)
        {
            _context = context;
        }

        public virtual List<Skill> GetAllSkills()
        {
            var skills = new List<Skill>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM skills";
                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        skills.Add(new Skill
                        {
                            Id = reader.GetInt32("id"),
                            UserId = reader.GetInt32("user_id"),
                            Category = reader.GetString("category"),
                            Instrument = reader.GetString("instrument"),
                            Genre = reader.GetString("genre"),
                            Experience = reader.GetInt32("experience")
                        });
                    }
                }
            }
            return skills;
        }

        public virtual List<Skill> GetSkillsByUserId(int userId)
        {
            var skills = new List<Skill>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM skills WHERE user_id = @userId";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            skills.Add(new Skill
                            {
                                Id = reader.GetInt32("id"),
                                UserId = reader.GetInt32("user_id"),
                                Category = reader.GetString("category"),
                                Instrument = reader.GetString("instrument"),
                                Genre = reader.GetString("genre"),
                                Experience = reader.GetInt32("experience")
                            });
                        }
                    }
                }
            }
            return skills;
        }

        public virtual void AddSkill(SkillPostPut skill)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO skills (user_id, category, instrument, genre, experience) " +
                               "VALUES (@userId, @category, @instrument, @genre, @experience)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", skill.UserId);
                    command.Parameters.AddWithValue("@category", skill.Category);
                    command.Parameters.AddWithValue("@instrument", skill.Instrument);
                    command.Parameters.AddWithValue("@genre", skill.Genre);
                    command.Parameters.AddWithValue("@experience", skill.Experience);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual void UpdateSkill(int id, SkillPostPut skill)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "UPDATE skills SET category = @category, instrument = @instrument, genre = @genre, experience = @experience " +
                               "WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@category", skill.Category);
                    command.Parameters.AddWithValue("@instrument", skill.Instrument);
                    command.Parameters.AddWithValue("@genre", skill.Genre);
                    command.Parameters.AddWithValue("@experience", skill.Experience);
                    command.ExecuteNonQuery();
                }
            }
        }

        public virtual void DeleteSkill(int id)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string[] relatedTablesAndConditions = {
                            "qualification WHERE skill_id = @id"
                        };

                        foreach (var condition in relatedTablesAndConditions)
                        {
                            string deleteQuery = $"DELETE FROM {condition}";
                            using (var cmd = new MySqlCommand(deleteQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        string deleteSkillQuery = "DELETE FROM skills WHERE id = @id";
                        using (var cmd = new MySqlCommand(deleteSkillQuery, connection, transaction))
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
