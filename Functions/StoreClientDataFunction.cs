using System;
using System.IO;
using System.Xml.Serialization;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using DemoApp1.Models;
using DemoApp1.Commands;

namespace DemoApp1.StoreClientDataFunction
{
    public static class StoreClientDataFunction
    {
        [FunctionName("StoreClientDataFunction")]
        public static async Task<IActionResult> StoreClientData(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("Received a request to store client data XML.");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();

            // Deserialize XML to Client model
            Client client = null;
            try
            {
                var serializer = new XmlSerializer(typeof(Client));
                using (var reader = new StringReader(requestBody))
                {
                    client = (Client)serializer.Deserialize(reader);
                }
            }
            catch (Exception ex)
            {
                log.LogError($"Failed to deserialize XML: {ex.Message}");
                return new BadRequestObjectResult("Invalid XML format for Client model.");
            }

            // Use ClientId from XML as the folder name and correlation id
            var correlationId = client.ClientId ?? Guid.NewGuid().ToString();
            var createdAt = DateTime.UtcNow;
            var clientCommand = new SendClientCommand { Client = client, CorrelationId = correlationId, CreatedAt = createdAt };
            var phoneCommand = new SendPhoneNumberCommand { PhoneNumbers = client.PhoneNumbers ?? new List<PhoneNumber>(), CorrelationId = correlationId, CreatedAt = createdAt };
            var addressCommand = new SendAddressCommand { Addresses = client.Addresses ?? new List<Address>(), CorrelationId = correlationId, CreatedAt = createdAt };
            var emailCommand = new SendEmailCommand { Emails = client.EmailAddresses ?? new List<Email>(), CorrelationId = correlationId, CreatedAt = createdAt };
            var accountCommand = new SendAccountCommand { Accounts = client.Accounts ?? new List<Account>(), CorrelationId = correlationId, CreatedAt = createdAt };

            // Read output root from settings
            string outputRoot = Environment.GetEnvironmentVariable("OutputRoot") ?? "Output";
            if (!Path.IsPathRooted(outputRoot))
            {
                outputRoot = Path.Combine(Directory.GetCurrentDirectory(), outputRoot);
            }
            string outputFolder = Path.Combine(outputRoot, correlationId);
            Directory.CreateDirectory(outputFolder);
            string xmlPath = Path.Combine(outputFolder, $"{correlationId}.xml");
            await File.WriteAllTextAsync(xmlPath, requestBody);

            string commandsFolder = Path.Combine(outputFolder, "commands");
            Directory.CreateDirectory(commandsFolder);
            await File.WriteAllTextAsync(Path.Combine(commandsFolder, "client.json"), System.Text.Json.JsonSerializer.Serialize(clientCommand));
            await File.WriteAllTextAsync(Path.Combine(commandsFolder, "phones.json"), System.Text.Json.JsonSerializer.Serialize(phoneCommand));
            await File.WriteAllTextAsync(Path.Combine(commandsFolder, "addresses.json"), System.Text.Json.JsonSerializer.Serialize(addressCommand));
            await File.WriteAllTextAsync(Path.Combine(commandsFolder, "emails.json"), System.Text.Json.JsonSerializer.Serialize(emailCommand));
            await File.WriteAllTextAsync(Path.Combine(commandsFolder, "accounts.json"), System.Text.Json.JsonSerializer.Serialize(accountCommand));

            log.LogInformation($"XML stored at {xmlPath} and commands saved as JSON.");
            return new OkObjectResult($"XML stored at {xmlPath} and commands created.");
        }
    }
}
