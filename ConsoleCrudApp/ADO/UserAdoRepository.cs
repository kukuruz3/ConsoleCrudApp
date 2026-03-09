using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ConsoleCrudApp.ADO
{
    public class UserAdoRepository
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public List<User> GetUsers()
        {
            var users = new List<User>();

            try
            {
                string sql = "SELECT Id, Name, Email FROM Users";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(sql, connection);

                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            Id = (int)reader["Id"],
                            Name = reader["Name"].ToString() ?? "",
                            Email = reader["Email"].ToString() ?? ""
                        });
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while getting users", ex);
            }

            return users;
        }

        public void AddUser(User user)
        {
            try
            {
                string sql = "INSERT INTO Users(Name, Email) VALUES(@Name,@Email)";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(sql, connection);

                    command.Parameters.Add("@Name", SqlDbType.NVarChar).Value = user.Name;
                    command.Parameters.Add("@Email", SqlDbType.NVarChar).Value = user.Email;

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while adding user", ex);
            }
        }

        public void DeleteUser(int id)
        {
            try
            {
                string sql = "DELETE FROM Users WHERE Id=@Id";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(sql, connection);

                    command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while deleting user", ex);
            }
        }
    }
}