using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Mouchat.Models;

namespace Mouchat.Data
{
    public class FileTransferRepository
    {
        public int CreateFileTransfer(FileTransfer transfer)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = @"INSERT INTO FileTransfers (SenderId, ReceiverId, FileName, FilePath, FileSize, TransferredAt, Status)
                           VALUES (@SenderId, @ReceiverId, @FileName, @FilePath, @FileSize, @TransferredAt, @Status);
                           SELECT LAST_INSERT_ID();";
            
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@SenderId", transfer.SenderId);
            command.Parameters.AddWithValue("@ReceiverId", transfer.ReceiverId);
            command.Parameters.AddWithValue("@FileName", transfer.FileName);
            command.Parameters.AddWithValue("@FilePath", transfer.FilePath);
            command.Parameters.AddWithValue("@FileSize", transfer.FileSize);
            command.Parameters.AddWithValue("@TransferredAt", transfer.TransferredAt);
            command.Parameters.AddWithValue("@Status", transfer.Status);
            
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public List<FileTransfer> GetFileTransferHistory(int user1Id, int user2Id)
        {
            var transfers = new List<FileTransfer>();
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = @"SELECT * FROM FileTransfers 
                           WHERE (SenderId = @User1Id AND ReceiverId = @User2Id)
                              OR (SenderId = @User2Id AND ReceiverId = @User1Id)
                           ORDER BY TransferredAt ASC";
            
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@User1Id", user1Id);
            command.Parameters.AddWithValue("@User2Id", user2Id);
            
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                transfers.Add(MapFileTransfer(reader));
            }
            
            return transfers;
        }

        public FileTransfer GetFileTransferById(int transferId)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            
            string query = "SELECT * FROM FileTransfers WHERE TransferId = @TransferId";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@TransferId", transferId);
            
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapFileTransfer(reader);
            }
            
            return null;
        }

        private FileTransfer MapFileTransfer(MySqlDataReader reader)
        {
            return new FileTransfer
            {
                TransferId = reader.GetInt32(0),
                SenderId = reader.GetInt32(1),
                ReceiverId = reader.GetInt32(2),
                FileName = reader.GetString(3),
                FilePath = reader.GetString(4),
                FileSize = reader.GetInt64(5),
                TransferredAt = reader.GetDateTime(6),
                Status = reader.GetString(7)
            };
        }
    }
}
