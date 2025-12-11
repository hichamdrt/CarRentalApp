using Microsoft.Extensions.Logging;
using System.IO;

namespace CarRental.Core.Services;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
}

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string to, string subject, string body)
    {
        // 1. Log (Keep existing behavior)
        _logger.LogInformation($"[Email Sent] To: {to}, Subject: {subject}");

        // 2. Save to File (Tangible proof for User)
        try 
        {
            var directory = Path.Combine(Directory.GetCurrentDirectory(), "SentEmails");
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var filename = $"Email_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString().Substring(0, 4)}.txt";
            var filePath = Path.Combine(directory, filename);
            
            var content = $"To: {to}\nSubject: {subject}\nDate: {DateTime.Now}\n\n{body}\n\n----------------------------\n(This is a simulated email saved by CarRentalApp)";
            
            File.WriteAllText(filePath, content);
            _logger.LogInformation($"Email saved to {filePath}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save email file.");
        }

        return Task.CompletedTask;
    }
}
