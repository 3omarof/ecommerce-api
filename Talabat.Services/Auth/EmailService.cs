using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Talabat.core.Services.contract;
using Talabat.core.Settings;
using Talabat.core.Shared.Results;

namespace Talabat.Services.Auth
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public Task<Result> SendEmailConfirmationAsync(string recipientEmail, string confirmationLink)
        {
            var subject = "Confirm Your Talabat Email Address";
            var htmlBody = BuildEmailBody(
                "Confirm Your Email",
                "Thank you for registering. Please confirm your email address by clicking the button below.",
                confirmationLink,
                "Confirm Email"
            );
            return SendAsync(recipientEmail, subject, htmlBody);
        }

        public Task<Result> SendPasswordResetAsync(string recipientEmail, string resetLink)
        {
            var subject = "Reset Your Talabat Password";
            var htmlBody = BuildEmailBody(
                "Reset Your Password",
                "You requested a password reset. Click the button below to set a new password. This link expires in 24 hours.",
                resetLink,
                "Reset Password"
            );
            return SendAsync(recipientEmail, subject, htmlBody);
        }

        public Task<Result> SendEmailConfirmationOtpAsync(string recipientEmail, string otp)
        {
            var subject = "Your Talabat Email Confirmation OTP";
            var htmlBody = $"""
            <!DOCTYPE html>
            <html>
            <body style="font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px;">
              <div style="max-width: 600px; margin: auto; background: white; border-radius: 8px; padding: 32px;">
                <h2 style="color: #E02020;">Confirm Your Email</h2>
                <p style="color: #555;">Use the OTP below to confirm your email address. It expires in 15 minutes.</p>
                <div style="font-size: 28px; font-weight: bold; letter-spacing: 4px; text-align: center; padding: 16px; background: #f8f8f8; border-radius: 6px; color: #222;">
                  {otp}
                </div>
                <p style="margin-top: 24px; font-size: 12px; color: #aaa;">
                  If you did not request this, you can safely ignore this email.
                </p>
              </div>
            </body>
            </html>
            """;
            return SendAsync(recipientEmail, subject, htmlBody);
        }

        private async Task<Result> SendAsync(string recipientEmail, string subject, string htmlBody)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Mail));
                message.To.Add(MailboxAddress.Parse(recipientEmail));
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = htmlBody };

                using var client = new SmtpClient();
                await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_settings.Mail, _settings.Password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(new Error("Email.SendFailed", $"Failed to send email: {ex.Message}"));
            }
        }

        private static string BuildEmailBody(string heading, string bodyText, string actionUrl, string actionLabel) =>
            $"""
            <!DOCTYPE html>
            <html>
            <body style="font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px;">
              <div style="max-width: 600px; margin: auto; background: white; border-radius: 8px; padding: 32px;">
                <h2 style="color: #E02020;">{heading}</h2>
                <p style="color: #555;">{bodyText}</p>
                <a href="{actionUrl}"
                   style="display: inline-block; margin-top: 16px; padding: 12px 24px;
                          background-color: #E02020; color: white; text-decoration: none;
                          border-radius: 6px; font-weight: bold;">
                  {actionLabel}
                </a>
                <p style="margin-top: 24px; font-size: 12px; color: #aaa;">
                  If you did not request this, you can safely ignore this email.
                </p>
              </div>
            </body>
            </html>
            """;
    }
}