using DocumentFormat.OpenXml.Vml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace OneFiDiRoad_Fleet_System
{
    internal class EmailSender
    {
        public static void SendEmail()
        {
			try
			{
                string json = File.ReadAllText("appsettings.json");
                var config = JsonSerializer.Deserialize<AppConfig>(json);
                var emailSettings = config.EmailSettings;


                //var message = new MimeMessage();

                //var from = new MailboxAddress("One Fi Di Road", emailSettings.SenderEmail);
                //message.From.Add(from);

                //var to = new MailboxAddress("User", "onefidiroad67@gmail.com");
                //message.To.Add(to);

                //message.Subject = "we are attempting to send emails for our app";
                //message.Body = new TextPart(MimeKit.Text.TextFormat.Plain)
                //{

                //};

                //var smtp = new SmtpClient();
                //Console.WriteLine("Connecting...");

                //// Use SslOnConnect if port is 465, or StartTls if port is 587
                //var securityOption = emailSettings.SmtpPort == 465
                //     ? SecureSocketOptions.SslOnConnect
                //    : SecureSocketOptions.StartTls;

                //await smtp.ConnectAsync(emailSettings.SmtpHost, emailSettings.SmtpPort, securityOption);
                //Console.WriteLine("Connected!");

                //await smtp.AuthenticateAsync(emailSettings.SenderEmail, emailSettings.AppPassword);
                //Console.WriteLine("Authenticated!");

                //await smtp.SendAsync(message);
                //await smtp.DisconnectAsync(true);

            }
            catch (Exception)
			{

				throw;
			}
        }
    }

    public class EmailSettings
    {
        public string SmtpHost { get; set; }
        public int SmtpPort { get; set; }
        public string SenderEmail { get; set; }
        public string AppPassword { get; set; }
    }
    public class AppConfig
    {
        public EmailSettings EmailSettings { get; set; }
    }
}
