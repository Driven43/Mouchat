using System;
using System.Configuration;
using MySql.Data.MySqlClient;
using System.IO;

namespace Mouchat.Data
{
    public class DatabaseHelper
    {
        private static readonly string _connectionString;

        static DatabaseHelper()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["MouchatDB"]?.ConnectionString;
            if (string.IsNullOrEmpty(connectionString))
            {
                _connectionString = "Server=localhost;Database=mouchat_db;Uid=root;Pwd=;Port=3306;";
            }
            else
            {
                _connectionString = connectionString;
            }

            InitializeDatabase();
        }

        public static string ConnectionString => _connectionString;

        private static void InitializeDatabase()
        {
            try
            {
                // Test connection
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();
                
                // Check if tables exist, if not execute schema
                using var command = new MySqlCommand("SHOW TABLES LIKE 'Users'", connection);
                var result = command.ExecuteScalar();
                
                if (result == null)
                {
                    ExecuteSchemaScript();
                }
            }
            catch (MySqlException ex)
            {
                // If database doesn't exist, try to create it
                if (ex.Number == 1049) // Unknown database
                {
                    CreateDatabase();
                    ExecuteSchemaScript();
                }
                else
                {
                    throw;
                }
            }
        }

        private static void CreateDatabase()
        {
            try
            {
                var builder = new MySqlConnectionStringBuilder(_connectionString);
                string dbName = builder.Database;
                builder.Database = "";
                
                using var connection = new MySqlConnection(builder.ConnectionString);
                connection.Open();
                
                using var command = new MySqlCommand($"CREATE DATABASE IF NOT EXISTS {dbName} CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci", connection);
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de la création de la base de données: {ex.Message}", ex);
            }
        }

        private static void ExecuteSchemaScript()
        {
            string schemaPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "schema.sql");
            if (!File.Exists(schemaPath))
            {
                schemaPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Database", "schema.sql");
            }

            if (File.Exists(schemaPath))
            {
                string schemaScript = File.ReadAllText(schemaPath);
                
                // Split by semicolon and execute each statement
                var statements = schemaScript.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();
                
                foreach (var statement in statements)
                {
                    string trimmedStatement = statement.Trim();
                    if (!string.IsNullOrWhiteSpace(trimmedStatement) && 
                        !trimmedStatement.StartsWith("--") &&
                        !trimmedStatement.ToUpper().StartsWith("CREATE DATABASE") &&
                        !trimmedStatement.ToUpper().StartsWith("USE "))
                    {
                        try
                        {
                            using var command = new MySqlCommand(trimmedStatement, connection);
                            command.ExecuteNonQuery();
                        }
                        catch (MySqlException ex)
                        {
                            // Ignore duplicate key errors (admin user already exists)
                            if (ex.Number != 1062)
                            {
                                Console.WriteLine($"Erreur SQL: {ex.Message}");
                            }
                        }
                    }
                }
            }
        }

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
