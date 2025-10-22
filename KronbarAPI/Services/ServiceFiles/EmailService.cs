using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using RestSharp;

namespace KronbarAPI.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var apiKey = _configuration["MailgunSettings:ApiKey"];
            var domain = _configuration["MailgunSettings:Domain"];
            var fromEmail = _configuration["MailgunSettings:FromEmail"];
            var fromName = _configuration["MailgunSettings:FromName"];

            var client = new RestClient($"https://api.mailgun.net/v3/{domain}/messages");
            var request = new RestRequest("", Method.Post);
            request.AddHeader("Authorization", "Basic " + Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes("api:" + apiKey)));
            request.AddParameter("from", $"{fromName} <{fromEmail}>");
            request.AddParameter("to", to);
            request.AddParameter("subject", subject);
            request.AddParameter("html", body);

            var response = await client.ExecuteAsync(request);
            if (!response.IsSuccessful)
            {
                throw new Exception($"Failed to send email: {response.StatusCode} - {response.Content}");
            }
        }
    }
}