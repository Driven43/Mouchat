using System;
using Mouchat.Data;
using Mouchat.Models;

namespace Mouchat.Services
{
    public class LoggingService
    {
        private readonly ActivityLogRepository _logRepository;

        public LoggingService()
        {
            _logRepository = new ActivityLogRepository();
        }

        public void LogCustomAction(int userId, string action, string description)
        {
            try
            {
                var log = new ActivityLog
                {
                    UserId = userId,
                    Action = action,
                    Description = description,
                    CreatedAt = DateTime.Now
                };

                _logRepository.CreateLog(log);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la journalisation: {ex.Message}");
            }
        }
    }
}
