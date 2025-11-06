using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using MouchatMessage = Mouchat.Models.Message;

namespace Mouchat.Data
{
    public class MessageRepository
    {
        public int CreateMessage(MouchatMessage message)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = @"INSERT INTO Messages (SenderId, ReceiverId, MessageContent, SentAt, IsRead)
                           VALUES (@SenderId, @ReceiverId, @MessageContent, @SentAt, @IsRead);
                           SELECT LAST_INSERT_ID();";
            
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@SenderId", message.SenderId);
            command.Parameters.AddWithValue("@ReceiverId", message.ReceiverId);
            command.Parameters.AddWithValue("@MessageContent", message.MessageContent);
            command.Parameters.AddWithValue("@SentAt", message.SentAt);
            command.Parameters.AddWithValue("@IsRead", message.IsRead ? 1 : 0);
            
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public List<MouchatMessage> GetConversationHistory(int user1Id, int user2Id)
        {
            var messages = new List<MouchatMessage>();
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = @"SELECT * FROM Messages 
                           WHERE (SenderId = @User1Id AND ReceiverId = @User2Id)
                              OR (SenderId = @User2Id AND ReceiverId = @User1Id)
                           ORDER BY SentAt ASC";
            
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@User1Id", user1Id);
            command.Parameters.AddWithValue("@User2Id", user2Id);
            
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                messages.Add(MapMessage(reader));
            }
            
            return messages;
        }

        public int GetUnreadMessageCount(int userId, int fromUserId)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = @"SELECT COUNT(*) FROM Messages 
                           WHERE ReceiverId = @UserId AND SenderId = @FromUserId AND IsRead = 0";
            
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@FromUserId", fromUserId);
            
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public bool MarkConversationAsRead(int userId, int otherUserId)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = @"UPDATE Messages 
                           SET IsRead = 1
                           WHERE ReceiverId = @UserId AND SenderId = @OtherUserId AND IsRead = 0";
            
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@OtherUserId", otherUserId);
            
            return command.ExecuteNonQuery() > 0;
        }

        private MouchatMessage MapMessage(MySqlDataReader reader)
        {
            return new MouchatMessage
            {
                MessageId = reader.GetInt32(0),
                SenderId = reader.GetInt32(1),
                ReceiverId = reader.GetInt32(2),
                MessageContent = reader.GetString(3),
                SentAt = reader.GetDateTime(4),
                IsRead = reader.GetInt32(5) == 1
            };
        }
    }
}
