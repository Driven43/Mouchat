using System;

namespace Mouchat.Models
{
    public class FileTransfer
    {
        public int TransferId { get; set; }
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime TransferredAt { get; set; } = DateTime.Now;
        public string Status { get; set; } = "pending";
    }
}
