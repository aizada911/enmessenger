using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace EncryptionApp
{
    /// <summary>
    /// Класс для парсинга и анализа TLS/SSL протокола
    /// </summary>
    public class TLSParser
    {
        /// <summary>
        /// Получает информацию о TLS/SSL сертификате
        /// </summary>
        public static TLSCertificateInfo GetCertificateInfo(string hostname, int port = 443)
        {
            var info = new TLSCertificateInfo
            {
                Hostname = hostname,
                Port = port
            };

            try
            {
                using (var client = new TcpClient(hostname, port))
                using (var stream = client.GetStream())
                using (var sslStream = new SslStream(stream, false, ValidateServerCertificate, null))
                {
                    sslStream.AuthenticateAsClient(hostname);
                    X509Certificate2? cert = sslStream.RemoteCertificate as X509Certificate2;
                    
                    if (cert != null)
                    {
                        info.Certificate = cert;
                        info.Protocol = sslStream.SslProtocol.ToString();
                        info.CipherSuite = sslStream.NegotiatedCipherSuite.ToString();
                        info.IsValid = true;
                        info.Subject = cert.Subject;
                        info.Issuer = cert.Issuer;
                        info.ValidFrom = cert.NotBefore;
                        info.ValidTo = cert.NotAfter;
                        info.Thumbprint = cert.Thumbprint;
                    }
                }
            }
            catch (Exception ex)
            {
                info.ErrorMessage = ex.Message;
                info.IsValid = false;
            }

            return info;
        }

        private static bool ValidateServerCertificate(object sender, X509Certificate? certificate, X509Chain? chain, SslPolicyErrors sslPolicyErrors)
        {
            // Принимаем все сертификаты для анализа
            return true;
        }

        /// <summary>
        /// Анализирует TLS handshake
        /// </summary>
        public static void AnalyzeTLSHandshake(string hostname, int port = 443)
        {
            Console.WriteLine($"=== Анализ TLS/SSL для {hostname}:{port} ===");
            
            var certInfo = GetCertificateInfo(hostname, port);
            
            if (certInfo.IsValid && certInfo.Certificate != null)
            {
                Console.WriteLine($"Протокол: {certInfo.Protocol}");
                Console.WriteLine($"Cipher Suite: {certInfo.CipherSuite}");
                Console.WriteLine($"Субъект: {certInfo.Subject}");
                Console.WriteLine($"Издатель: {certInfo.Issuer}");
                Console.WriteLine($"Действителен с: {certInfo.ValidFrom}");
                Console.WriteLine($"Действителен до: {certInfo.ValidTo}");
                Console.WriteLine($"Отпечаток: {certInfo.Thumbprint}");
                
                if (certInfo.Certificate != null)
                {
                    Console.WriteLine($"Алгоритм подписи: {certInfo.Certificate.SignatureAlgorithm.FriendlyName}");
                    Console.WriteLine($"Размер ключа: {certInfo.Certificate.PublicKey.Key.KeySize} bits");
                }
            }
            else
            {
                Console.WriteLine($"Ошибка: {certInfo.ErrorMessage}");
            }
            
            Console.WriteLine("==========================================");
        }

        /// <summary>
        /// Парсит TLS версию из байтов
        /// </summary>
        public static string ParseTLSVersion(byte[] data)
        {
            if (data.Length < 2)
                return "Unknown";

            // TLS версия находится в первых двух байтах
            byte major = data[0];
            byte minor = data[1];

            if (major == 0x03)
            {
                return minor switch
                {
                    0x00 => "SSL 3.0",
                    0x01 => "TLS 1.0",
                    0x02 => "TLS 1.1",
                    0x03 => "TLS 1.2",
                    0x04 => "TLS 1.3",
                    _ => $"TLS Unknown (0x03{minor:X2})"
                };
            }

            return $"Unknown (0x{major:X2}{minor:X2})";
        }
    }

    /// <summary>
    /// Информация о TLS сертификате
    /// </summary>
    public class TLSCertificateInfo
    {
        public string Hostname { get; set; } = string.Empty;
        public int Port { get; set; }
        public X509Certificate2? Certificate { get; set; }
        public string Protocol { get; set; } = string.Empty;
        public string CipherSuite { get; set; } = string.Empty;
        public bool IsValid { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public string Thumbprint { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }
}

