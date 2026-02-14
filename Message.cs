using System;

namespace EncryptionApp
{
    /// <summary>
    /// Класс для представления сообщения в мессенджере
    /// </summary>
    public class Message
    {
        public int Id { get; set; }
        public string SenderUsername { get; set; } = string.Empty;
        public string RecipientUsername { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public bool IsRead { get; set; }

        public Message()
        {
        }

        public Message(string senderUsername, string recipientUsername, string content)
        {
            SenderUsername = senderUsername;
            RecipientUsername = recipientUsername;
            Content = content;
            Timestamp = DateTime.Now;
            IsRead = false;
        }

        public override string ToString()
        {
            string readStatus = IsRead ? "✓" : "○";
            return $"[{Timestamp:yyyy-MM-dd HH:mm:ss}] {readStatus} {SenderUsername} → {RecipientUsername}: {Content}";
        }
    }
}

