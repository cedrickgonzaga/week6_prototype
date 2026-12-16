
using System;
using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public class DatabaseHelper
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=StudentQueueDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600000;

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

        // SECURITY: Create a user account with a random salt and PBKDF2 hash
        public bool CreateUser(string username, string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] passwordHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize
            );

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Users (Username, Salt, Hash)
                                 VALUES (@Username, @Salt, @Hash)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                    command.Parameters.Add("@Salt", SqlDbType.VarBinary, SaltSize).Value = salt;
                    command.Parameters.Add("@Hash", SqlDbType.VarBinary, HashSize).Value = passwordHash;

                    connection.Open();

                    try
                    {
                        command.ExecuteNonQuery();
                        return true;
                    }
                    catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                    {
                        // Username already exists.
                        return false;
                    }
                }
            }
        }

        // SECURITY: Verify a login using the stored salt and hash
        public bool ValidateUser(string username, string password)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT Salt, Hash
                                 FROM Users
                                 WHERE Username = @Username";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return false;
                        }

                        byte[] storedSalt = (byte[])reader["Salt"];
                        byte[] storedHash = (byte[])reader["Hash"];

                        byte[] enteredPasswordHash = Rfc2898DeriveBytes.Pbkdf2(
                            password,
                            storedSalt,
                            Iterations,
                            HashAlgorithmName.SHA256,
                            HashSize
                        );

                        return CryptographicOperations.FixedTimeEquals(
                            storedHash,
                            enteredPasswordHash
                        );
                    }
                }
            }
        }
    }
}
