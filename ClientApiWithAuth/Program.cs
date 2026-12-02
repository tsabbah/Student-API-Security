using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace ClientApiWithAuth
{
    class program
    {


        private const string BaseUrl = "https://localhost:7244";
        private const string Email = "alia.maher@admin.com";
        private const string password = "admin123";


        static async Task Main(string[] args)
        {
            using var httpClient = CreateHttpClientForLocalDev(BaseUrl);

            var token = await LoginAndGetTokenAsync(
                httpClient, Email, password);

            if (string.IsNullOrEmpty(token))
            {
                Console.WriteLine("Login failed.");
                return;
            }

            Console.WriteLine("Login succeeded.");
            Console.WriteLine();

            Console.WriteLine("Calling GET /api/Students/AllStudents WITHOUT token...");
            await CallGetAllStudentsAsync(httpClient, null);

            Console.WriteLine();

            Console.WriteLine("Calling GET /api/Students/AllStudents WITH token...");
            await CallGetAllStudentsAsync(httpClient, token);
        }


        static HttpClient CreateHttpClientForLocalDev(string baseUrl)
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    (message, certificate, chain, sslErrors) =>
                        sslErrors == SslPolicyErrors.None ||
                        sslErrors == SslPolicyErrors.RemoteCertificateChainErrors
            };

            return new HttpClient(handler)
            {
                BaseAddress = new Uri(baseUrl)
            };
        }


        static async Task<string> LoginAndGetTokenAsync(
            HttpClient http, string email, string password)
        {
            var request = new LoginRequest
            {
                Email = email,
                Password = password
            };

            var response = await http.PostAsJsonAsync(
                "/api/Auth/login", request);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                Console.WriteLine("Invalid credentials.");
                return "";
            }

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Login failed: {response.StatusCode}");
                return "";
            }

            var tokens = await response.Content.ReadFromJsonAsync<TokenResponse>();

            return tokens?.AccessToken ?? "";
        }


        static async Task CallGetAllStudentsAsync(HttpClient http, string token)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get, "api/Students/AllStudents");

            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await http.SendAsync(request);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                Console.WriteLine("401 Unauthorized");
                return;
            }

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Request failed: {response.StatusCode}");
                return;
            }

            var students =
                await response.Content.ReadFromJsonAsync<List<StudentDto>>();

            if (students == null)
            {
                Console.WriteLine("No students returned.");
                return;
            }

            Console.WriteLine($"{students.Count} students returned:");

            foreach (var s in students)
            {
                Console.WriteLine(
                    $"- {s.Name} (Age: {s.Age}, Grade: {s.Grade})");
            }
        }
    }
}


class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}


class TokenResponse
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}

class StudentDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public int Grade { get; set; }
}
