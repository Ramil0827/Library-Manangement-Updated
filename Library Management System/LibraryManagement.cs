using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Library_Management_System
{
    internal class LibraryManagement
    {
        private string connectionString = "server=localhost;user=root;password=123456;database=librarymanagement;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public bool ValidateUser(string username, string password)
        {
            bool isValid = false;

            string query = "SELECT COUNT(*) FROM users WHERE username = @username AND password = @password";

            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open(); 
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        int userCount = Convert.ToInt32(cmd.ExecuteScalar());
                        isValid = userCount > 0;
                    }
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine("Database error: " + ex.Message);
                }
            }
            return isValid;
        }

        public bool RegisterUser(string username, string password)
        {
            string query = "INSERT INTO users (username, password) VALUES (@username, @password)";

            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open(); 
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        int result = cmd.ExecuteNonQuery();

                        return result > 0;
                    }
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine("Database error: " + ex.Message);
                    return false;
                }
            }
        }

    }
}
