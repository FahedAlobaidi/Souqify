

using MailKit.Net.Smtp;
using MailKit;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using MimeKit;
using Souqify.Application.Interfaces;
using Souqify.Domain.Entities;
using Souqify.Application.Options;
using Microsoft.Extensions.Options;
using Souqify.Domain.Entities.Enums;

namespace Souqify.Infrastructure.Email
{
    public class MailkitEmailSender : IEmailSender
    {
        private readonly ILogger<MailkitEmailSender> _logger;
        private readonly EmailSenderOptions _emailSenderOptions;

        public MailkitEmailSender(ILogger<MailkitEmailSender> logger,IOptions<EmailSenderOptions> emailSenderOptions)
        {
            _logger = logger;   
            _emailSenderOptions = emailSenderOptions.Value;
        }

        public async Task SendEmailAsync(OutboxEmail outboxEmail)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_emailSenderOptions.FromName, _emailSenderOptions.FromAddress));
            message.To.Add(MailboxAddress.Parse(outboxEmail.ToEmail));
            message.Subject=outboxEmail.Subject;


            var builder = new BodyBuilder()
            {
                HtmlBody = outboxEmail.Body,
                TextBody = System.Net.WebUtility.HtmlDecode(System.Text.RegularExpressions.Regex.Replace(outboxEmail.Body, "<.*?>", ""))
            };

            message.Body=builder.ToMessageBody();

            using var client = new SmtpClient { Timeout = 10000 };

            SecureSocketOptions socket = SecureSocketOptions.None;//it will change when i add the options

            try
            {
                await client.ConnectAsync(_emailSenderOptions.Host, _emailSenderOptions.Port, socket);
                //await client.AuthenticateAsync("www.souqify.com", "Password"); ****now its not used bcs i use mailpit (testing) when i deploy i will add it
                await client.SendAsync(message);

            }catch (Exception ex)
            {
                _logger.LogError(ex, "Email to {Recipient} failed", outboxEmail.ToEmail);
                throw;
            }
            finally
            {
                await client.DisconnectAsync(true);
            }
        }
    }
}
