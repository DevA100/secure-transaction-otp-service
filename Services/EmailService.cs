using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using OTP.Services.Interface;

namespace OTP.Services
{
    public class EmailService : IEmailService
    {
        private readonly HttpClient _httpClient;

        public EmailService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
        }

        public async Task SendEmailAsync(string to, string subject, string htmlContent)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            var baseAddress = "https://api.zeptomail.com/v1.1/email";

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                // ✅ Use Add() for Zoho API key
                httpClient.DefaultRequestHeaders.Remove("Authorization");
                httpClient.DefaultRequestHeaders.Add("Authorization",
                    "Zoho-enczapikey wSsVR610qBL1B6Z/lGWsdbhpmw9SUQ//EEt42ASnunL8S6uRoMdvwhLHBFKiFaMYFW9hHGZD9r97nxtSg2UOiNkrwg5WCyiF9mqRe1U4J3x17qnvhDzPWmxakxaIK4oOxgVim2RjEMEg+g==");

                var body = new JObject
                {
                    ["from"] = new JObject
                    {
                        ["address"] = "einfo@jubileelifeng.com",
                        ["name"] = "Jubilee-Life Mortgage"
                    },

                    ["to"] = new JArray
                    {
                        new JObject
                        {
                            ["email_address"] = new JObject
                            {
                                ["address"] = to,
                                ["name"] = to
                            }
                        }
                    },
                    ["subject"] = subject,
                    ["htmlbody"] = htmlContent
                };

                var jsonContent = new StringContent(body.ToString(), Encoding.UTF8, "application/json");

                try
                {
                    var response = await httpClient.PostAsync(baseAddress, jsonContent);
                    string result = await response.Content.ReadAsStringAsync();

                    Console.WriteLine($"Status: {(int)response.StatusCode} {response.ReasonPhrase}");
                    Console.WriteLine("Response content:");
                    Console.WriteLine(result);
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"HTTP Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected Error: {ex.Message}");
                }
            }
        }
    }
}
