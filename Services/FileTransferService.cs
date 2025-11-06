using System;
using System.IO;
using Mouchat.Data;
using Mouchat.Models;

namespace Mouchat.Services
{
    public class FileTransferService
    {
        private readonly FileTransferRepository _fileTransferRepository;
        private readonly ActivityLogRepository _logRepository;
        private readonly string _fileStoragePath;

        public FileTransferService()
        {
            _fileTransferRepository = new FileTransferRepository();
            _logRepository = new ActivityLogRepository();
            
            _fileStoragePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TransferredFiles");
            
            if (!Directory.Exists(_fileStoragePath))
            {
                Directory.CreateDirectory(_fileStoragePath);
            }
        }

        public FileTransfer SendFile(int senderId, int receiverId, string sourceFilePath, out string errorMessage)
        {
            errorMessage = null;
            
            try
            {
                if (!File.Exists(sourceFilePath))
                {
                    errorMessage = "Le fichier source n'existe pas.";
                    return null;
                }

                FileInfo fileInfo = new FileInfo(sourceFilePath);
                string fileName = fileInfo.Name;
                string uniqueFileName = $"{DateTime.Now:yyyyMMddHHmmss}_{fileName}";
                string destinationPath = Path.Combine(_fileStoragePath, uniqueFileName);

                File.Copy(sourceFilePath, destinationPath, true);

                FileTransfer transfer = new FileTransfer
                {
                    SenderId = senderId,
                    ReceiverId = receiverId,
                    FileName = fileName,
                    FilePath = destinationPath,
                    FileSize = fileInfo.Length,
                    Status = "completed",
                    TransferredAt = DateTime.Now
                };

                transfer.TransferId = _fileTransferRepository.CreateFileTransfer(transfer);

                if (transfer.TransferId > 0)
                {
                    _logRepository.CreateLog(new ActivityLog
                    {
                        UserId = senderId,
                        Action = "FILE_SENT",
                        Description = $"Fichier '{fileName}' envoyé à l'utilisateur ID {receiverId}"
                    });

                    return transfer;
                }
                else
                {
                    errorMessage = "Échec de la création de l'enregistrement de transfert de fichier.";
                    return null;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                
                _logRepository.CreateLog(new ActivityLog
                {
                    UserId = senderId,
                    Action = "FILE_SEND_ERROR",
                    Description = $"Erreur lors de l'envoi du fichier: {ex.Message}"
                });
                
                return null;
            }
        }

        public string GetFilePath(int transferId)
        {
            FileTransfer transfer = _fileTransferRepository.GetFileTransferById(transferId);
            return transfer?.FilePath;
        }

        public bool OpenFile(int transferId, out string errorMessage)
        {
            errorMessage = null;
            
            try
            {
                string filePath = GetFilePath(transferId);
                
                if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                {
                    errorMessage = "Le fichier n'existe pas.";
                    return false;
                }

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
