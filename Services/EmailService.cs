using Keyspeech.FunctionApp.Configuration;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Keyspeech.FunctionApp.Services;

public class EmailService(EmailConfiguration config) : IEmailService
{
    public async Task SendLicenseAsync(
        string email, string fullName, byte[] licenseKey)
    {
        using MailMessage msg = new();
        using SmtpClient smtpClient = new(config.SmtpHost)
        {
            Port = config.SmtpPort,
            Credentials = new NetworkCredential(
                config.SenderAddress,
                config.SenderPassword
            ),
            EnableSsl = config.EnableSsl,
        };
        StringBuilder body = new();

        body.Append($"Dear {fullName},<br /><br />");
        body.Append("Thank you for purchasing KeySpeech!<br /><br />Your Full license file is attached to this email. To activate it:<br /><ol><li>Close KeySpeech completely.</li><li>Save the attached file. Its name must be exactly <b>keyspeech.license</b>.</li><li>Copy it to the folder that contains <b>KeySpeech.exe</b>(by default: <b>C:\\Program Files\\KeySpeech</b>).</li><li>If Windows asks, choose to replace the existing file and click <b>Continue</b> to grant administrator permission.</li><li>Start KeySpeech again.</li></ol>This license works only on the computer used for the purchase. Please keep this email in case you need to reinstall KeySpeech.");
        body.Append("Best regards,<br /><br />KeySpeech Support");

        using MemoryStream ms = new(licenseKey);
        Attachment data = new(ms, "keyspeech.license");
        msg.Attachments.Add(data);
        msg.Subject = config.SubjectTemplate;
        msg.From = new MailAddress(config.SenderAddress);
        msg.Bcc.Add(config.SenderAddress);
        msg.To.Add(email);
        msg.IsBodyHtml = true;
        msg.Body = body.ToString();

        await smtpClient.SendMailAsync(msg);
    }
}