using MySqlConnector;
using System.Collections.Generic;

namespace WpfAppTasks
{
    public class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
    }

    public class Task
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Text { get; set; }
        public bool IsDone { get; set; }
    }

    public static class Database
    {
        private static string connString = "Server=localhost;Database=tasks_db;User ID=root;Password=root;";

        public static User Login(string login, string pass)
        {
            using var conn = new MySqlConnection(connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Login, Password, Role FROM Users WHERE Login = @l AND Password = @p";
            cmd.Parameters.AddWithValue("@l", login);
            cmd.Parameters.AddWithValue("@p", pass);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
                return new User { Login = reader.GetString(0), Password = reader.GetString(1), Role = reader.GetString(2) };
            return null;
        }

        public static List<Task> GetTasks(string login, string role)
        {
            var list = new List<Task>();
            using var conn = new MySqlConnection(connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            if (role == "superadmin")
                cmd.CommandText = "SELECT Id, Login, Text, IsDone FROM Tasks";
            else
            {
                cmd.CommandText = "SELECT Id, Login, Text, IsDone FROM Tasks WHERE Login = @l";
                cmd.Parameters.AddWithValue("@l", login);
            }
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new Task { Id = reader.GetInt32(0), Login = reader.GetString(1), Text = reader.GetString(2), IsDone = reader.GetBoolean(3) });
            return list;
        }

        public static void AddTask(string login, string text)
        {
            using var conn = new MySqlConnection(connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Tasks (Login, Text, IsDone) VALUES (@l, @t, 0)";
            cmd.Parameters.AddWithValue("@l", login);
            cmd.Parameters.AddWithValue("@t", text);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateTask(int id, string text, bool isDone)
        {
            using var conn = new MySqlConnection(connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Tasks SET Text = @t, IsDone = @d WHERE Id = @id";
            cmd.Parameters.AddWithValue("@t", text);
            cmd.Parameters.AddWithValue("@d", isDone);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteTask(int id)
        {
            using var conn = new MySqlConnection(connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Tasks WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static List<User> GetUsers(string role)
        {
            var list = new List<User>();
            using var conn = new MySqlConnection(connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Login, Password, Role FROM Users WHERE Role = @r";
            cmd.Parameters.AddWithValue("@r", role);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new User { Login = reader.GetString(0), Password = reader.GetString(1), Role = reader.GetString(2) });
            return list;
        }

        public static void AddUser(string login, string pass, string role)
        {
            using var conn = new MySqlConnection(connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Users (Login, Password, Role) VALUES (@l, @p, @r)";
            cmd.Parameters.AddWithValue("@l", login);
            cmd.Parameters.AddWithValue("@p", pass);
            cmd.Parameters.AddWithValue("@r", role);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateUser(string oldLogin, string newLogin, string pass)
        {
            using var conn = new MySqlConnection(connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Users SET Login = @nl, Password = @p WHERE Login = @ol";
            cmd.Parameters.AddWithValue("@nl", newLogin);
            cmd.Parameters.AddWithValue("@p", pass);
            cmd.Parameters.AddWithValue("@ol", oldLogin);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteUser(string login)
        {
            using var conn = new MySqlConnection(connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Users WHERE Login = @l";
            cmd.Parameters.AddWithValue("@l", login);
            cmd.ExecuteNonQuery();
        }
    }
}