using System.Data;
using Microsoft.Data.SqlClient;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Infra.Repositories
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly string _connectionString;

        public TeacherRepository(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
            _connectionString = connectionString;
        }

        public void AddTeacher(Teacher teacher)
        {
            ArgumentNullException.ThrowIfNull(teacher);
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "INSERT INTO dbo.TEACHER (NOME, EMAIL, URL_LATTES, DATA_ADMISSAO) " +
                "OUTPUT INSERTED.ID " +
                "VALUES (@Name, @Email, @UrlLattes, @DataAdmissao);", connection);
            AddTeacherParameters(command, teacher);
            connection.Open();
            teacher.Id = (int)command.ExecuteScalar()!;
        }

        public void UpdateTeacher(Teacher teacher)
        {
            ArgumentNullException.ThrowIfNull(teacher);
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "UPDATE dbo.TEACHER SET NOME = @Name, EMAIL = @Email, " +
                "URL_LATTES = @UrlLattes, DATA_ADMISSAO = @DataAdmissao " +
                "WHERE ID = @Id;", connection);
            AddTeacherParameters(command, teacher);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = teacher.Id;
            connection.Open();
            command.ExecuteNonQuery();
        }

        public void DeleteTeacher(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("DELETE FROM dbo.TEACHER WHERE ID = @Id;", connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            connection.Open();
            command.ExecuteNonQuery();
        }

        public Teacher? GetTeacherById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "SELECT ID, NOME, EMAIL, URL_LATTES, DATA_ADMISSAO FROM dbo.TEACHER WHERE ID = @Id;", connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            connection.Open();
            using var reader = command.ExecuteReader();
            return reader.Read() ? MapTeacher(reader) : null;
        }

        public List<Teacher> GetAllTeachers()
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "SELECT ID, NOME, EMAIL, URL_LATTES, DATA_ADMISSAO FROM dbo.TEACHER ORDER BY ID;", connection);
            connection.Open();
            using var reader = command.ExecuteReader();
            var teachers = new List<Teacher>();
            while (reader.Read())
            {
                teachers.Add(MapTeacher(reader));
            }
            return teachers;
        }

        private static void AddTeacherParameters(SqlCommand command, Teacher teacher)
        {
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = (object?)teacher.Name ?? DBNull.Value;
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (object?)teacher.Email ?? DBNull.Value;
            command.Parameters.Add("@UrlLattes", SqlDbType.NVarChar, 100).Value = (object?)teacher.urlLattes ?? DBNull.Value;
            command.Parameters.Add("@DataAdmissao", SqlDbType.Date).Value = teacher.DataAdmissao.ToDateTime(TimeOnly.MinValue);
        }

        private static Teacher MapTeacher(SqlDataReader reader) => new Teacher
        {
            Id = reader.GetInt32(0),
            Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
            Email = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
            urlLattes = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
            DataAdmissao = reader.IsDBNull(4) ? default : DateOnly.FromDateTime(reader.GetDateTime(4))
        };
    }
}