using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Mouchat.Models;

namespace Mouchat.Data
{
    public class UserRepository
    {
        public User GetUserByUsername(string username)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = "SELECT * FROM Users WHERE Username = @Username";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Username", username);
            
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapUser(reader);
            }
            
            return null;
        }

        public User GetUserById(int userId)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = "SELECT * FROM Users WHERE UserId = @UserId";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserId", userId);
            
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapUser(reader);
            }
            
            return null;
        }

        public int CreateUser(User user)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = @"INSERT INTO Users (Username, Email, PasswordHash, FullName, Status, IsOnline, CreatedAt)
                           VALUES (@Username, @Email, @PasswordHash, @FullName, @Status, @IsOnline, @CreatedAt);
                           SELECT LAST_INSERT_ID();";
            
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Username", user.Username);
            command.Parameters.AddWithValue("@Email", user.Email);
            command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            command.Parameters.AddWithValue("@FullName", user.FullName);
            command.Parameters.AddWithValue("@Status", user.Status);
            command.Parameters.AddWithValue("@IsOnline", user.IsOnline ? 1 : 0);
            command.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);
            
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public bool UpdateUserStatus(int userId, string status, bool isOnline)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = @"UPDATE Users 
                           SET Status = @Status, IsOnline = @IsOnline, LastSeen = @LastSeen
                           WHERE UserId = @UserId";
            
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Status", status);
            command.Parameters.AddWithValue("@IsOnline", isOnline ? 1 : 0);
            command.Parameters.AddWithValue("@LastSeen", DateTime.Now);
            command.Parameters.AddWithValue("@UserId", userId);
            
            return command.ExecuteNonQuery() > 0;
        }

        public List<User> GetAllUsersExcept(int userId)
        {
            var users = new List<User>();
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = "SELECT * FROM Users WHERE UserId != @UserId ORDER BY FullName";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserId", userId);
            
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                users.Add(MapUser(reader));
            }
            
            return users;
        }

        public bool UserExists(string username, string email)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username OR Email = @Email";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Username", username);
            command.Parameters.AddWithValue("@Email", email);
            
            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        private User MapUser(MySqlDataReader reader)
        {
            return new User
            {
                UserId = reader.GetInt32(0),
                Username = reader.GetString(1),
                Email = reader.GetString(2),
                PasswordHash = reader.GetString(3),
                FullName = reader.GetString(4),
                Status = reader.GetString(5),
                IsOnline = reader.GetInt32(6) == 1,
                CreatedAt = reader.GetDateTime(7),
                LastSeen = reader.IsDBNull(8) ? null : reader.GetDateTime(8)
            };
        }
    }
}
