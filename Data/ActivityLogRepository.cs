using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Mouchat.Models;

namespace Mouchat.Data
{
    public class ActivityLogRepository
    {
        public int CreateLog(ActivityLog log)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = @"INSERT INTO ActivityLogs (UserId, Action, Description, CreatedAt)
                           VALUES (@UserId, @Action, @Description, @CreatedAt);
                           SELECT LAST_INSERT_ID();";
            
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserId", log.UserId);
            command.Parameters.AddWithValue("@Action", log.Action);
            command.Parameters.AddWithValue("@Description", log.Description);
            command.Parameters.AddWithValue("@CreatedAt", log.CreatedAt);
            
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public List<ActivityLog> GetUserLogs(int userId, int limit = 50)
        {
            var logs = new List<ActivityLog>();
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = @"SELECT * FROM ActivityLogs 
                           WHERE UserId = @UserId 
                           ORDER BY CreatedAt DESC 
                           LIMIT @Limit";
            
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@Limit", limit);
            
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                logs.Add(MapActivityLog(reader));
            }
            
            return logs;
        }

        private ActivityLog MapActivityLog(MySqlDataReader reader)
        {
            return new ActivityLog
            {
                LogId = reader.GetInt32(0),
                UserId = reader.GetInt32(1),
                Action = reader.GetString(2),
                Description = reader.GetString(3),
                CreatedAt = reader.GetDateTime(4)
            };
        }
    }
}
