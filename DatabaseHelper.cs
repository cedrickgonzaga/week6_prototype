
using System.Data;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public class DatabaseHelper
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=StudentQueueDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // READ: Retrieve all students
        public DataTable GetAllStudents()
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students ORDER BY StudentId";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }

        // CREATE: Add a student
        public void AddStudent(string fullName, string course, int yearLevel)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Students
                                (FullName, Course, YearLevel)
                                VALUES (@FullName, @Course, @YearLevel)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
                    command.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = course;
                    command.Parameters.Add("@YearLevel", SqlDbType.Int).Value = yearLevel;

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // UPDATE: Modify an existing student
        public void UpdateStudent(int studentId, string fullName, string course, int yearLevel)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Students
                                SET FullName = @FullName,
                                    Course = @Course,
                                    YearLevel = @YearLevel
                                WHERE StudentId = @StudentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
                    command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
                    command.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = course;
                    command.Parameters.Add("@YearLevel", SqlDbType.Int).Value = yearLevel;

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // DELETE: Remove a student
        public void DeleteStudent(int studentId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Students WHERE StudentId = @StudentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
