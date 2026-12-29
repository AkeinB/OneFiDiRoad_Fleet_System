using DocumentFormat.OpenXml.Vml;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;


namespace OneFiDiRoad_Fleet_System
{
    internal class EmailSender
    {
        public static async Task SendEmail(string userName, string emailAddress, string locationFrom)
        {
			try
			{
                string json = File.ReadAllText("appsettings.json");
                var config = JsonSerializer.Deserialize<AppConfig>(json);
                var emailSettings = config.EmailSettings;


                var message = new MimeMessage();

                var from = new MailboxAddress("One Fi Di Road", emailSettings.SenderEmail);
                message.From.Add(from);

                var to = new MailboxAddress(userName, emailAddress);
                message.To.Add(to);

               switch(locationFrom)
                {
                    case "ManagerUser":
                        message.Subject = EmailTemplates.Subject.newUserSubject;
                        message.Body = EmailTemplates.MessageBody.AccountCreatedEmail(userName);
                        break;

                    case "ManagerUserResetPassword":
                        message.Subject = EmailTemplates.Subject.PasswordReset;
                        message.Body = EmailTemplates.MessageBody.PasswordResetEmail(userName);
                        break;

                    case "Trips":
                        message.Subject = EmailTemplates.Subject.newTripAssignmentSubject;
                        message.Body = EmailTemplates.MessageBody.NewTripAssignmentEmail(userName);
                        break;

                    case "Assignments":
                        message.Subject = EmailTemplates.Subject.newAssignmentSubject;
                        message.Body = EmailTemplates.MessageBody.NewAssignmentEmail(userName);
                        break;

                    default:
                        break;
                }

                

                var smtp = new SmtpClient();
                

                // Use SslOnConnect if port is 465, or StartTls if port is 587
                var securityOption = emailSettings.SmtpPort == 465
                     ? SecureSocketOptions.SslOnConnect
                    : SecureSocketOptions.StartTls;

                await smtp.ConnectAsync(emailSettings.SmtpHost, emailSettings.SmtpPort, securityOption);
                

                await smtp.AuthenticateAsync(emailSettings.SenderEmail, emailSettings.AppPassword);
                

                await smtp.SendAsync(message);
                await smtp.DisconnectAsync(true);

            }
            catch (Exception ex)
			{

               MessageBox.Show("Error: " + ex.Message);
            }
        }
    }

    public class EmailTemplates
    {
        public class Subject
        {
            public static string newUserSubject = "Welcome to One Fi dI Road – Your Account Has Been Created";
            public static string newTripAssignmentSubject = "You have been assigned a new trip";
            public static string PasswordReset = "Your Password has been Reset";

            public static string newAssignmentSubject = " ";
        }
        public class MessageBody
        {
            public static TextPart AccountCreatedEmail(string driversName)
            {

                TextPart Body = new TextPart(MimeKit.Text.TextFormat.Plain)
                {
                    Text =
                   "Hello " + driversName + "\n" +
                   "Welcome to One Fi dI Road! \n" +
                   "\n" +
                   "Your One Fi dI Road fleet user account as been created. \n" +
                   "\n" +
                   "To get started, please contact Management for your login instructions and any additional \n" +
                   "information needed to access the system.\n" +
                   "\n" +
                   "We look forward to having you on board!\n" +
                   "\n" +
                   "kind regards, \n" +
                   "\n" +
                   "Management Team\n" +
                   "One Fi Di Road"

                };

                return Body;
            }

            public static TextPart NewTripAssignmentEmail(string driverName)
            {

                TextPart Body = new TextPart(MimeKit.Text.TextFormat.Plain)
                {
                    Text =
                    $"Hello " + driverName +",\n" +
                    "\n" +
                    "You have been assigned a new trip \n" +
                    "One Fi dI Road Fleet Management System.\n" +
                    "\n" +
                    "Please log in to the application to review your " +
                    "trip details\n" +
                    "\n" +
                    "Kindly ensure that you review all trip information " +
                    "before proceeding.\n" +
                    "\n" +
                    "Thank you, and drive safely!\n" +
                    "\n" +
                    "Kind regards,\n" +
                    "\n" +
                    "Management Team\n" +
                    "One Fi dI Road"
                };


                return Body;
            }

            public static TextPart NewAssignmentEmail(string driverName)
            {
                TextPart Body = new TextPart(MimeKit.Text.TextFormat.Plain)
                {
                     Text =
                    $"Hello " + driverName + "\n" +
                    "\n" +
                    "You have been assigned a new vehicle through the\n" +
                    "One Fi dI Road Fleet Management System.\n" +
                    "\n" +
                    "Please log in to the application to review your " +
                    "assignment details.\n" +
                    "\n" +
                    "Kindly ensure that you review all assignment " +
                    "information before proceeding.\n" +
                    "\n" +
                    "Thank you, and drive safely!\n" +
                    "\n" +
                    "Kind regards,\n" +
                    "\n" +
                    "Management Team\n" +
                    "One Fi dI Road"
                                };


                return Body;
            }

            public static TextPart PasswordResetEmail(string userName)
            {
                TextPart Body = new TextPart(MimeKit.Text.TextFormat.Plain)
                {
                    Text =
                    "Hello " + userName + "\n" +
                    "\n" +
                    "Your One Fi dI Road account password has been " +
                    "reset successfully by Management.\n" +
                    "\n" +
                    "Please contact Management to obtain your updated " +
                    "login credentials and any additional instructions " +
                    "required to access your account.\n" +
                    "\n" +
                    "If you did not request this password reset, " +
                    "please contact Management immediately.\n" +
                    "\n" +
                    "Thank you for your cooperation.\n" +
                    "\n" +
                    "Kind regards," +
                    "\n" +
                    "\n" +
                    "Management Team\n" +
                    "One Fi dI Road"
                };

                return Body;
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
