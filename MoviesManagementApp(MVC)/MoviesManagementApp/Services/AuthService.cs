using MoviesManagementApp.Models;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;

namespace MoviesManagementApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<string> Login(LoginViewModel login)
        {
            string token = "";
            var json = JsonConvert.SerializeObject(login);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync("https://localhost:44362/api/Auth/login", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        var result = JsonConvert.DeserializeObject<TokenResponse>(responseContent);
                        if (result != null && !string.IsNullOrEmpty(result.Token))
                        {
                            token = result.Token;
                        }
                        else
                        {
                            throw new Exception("Something went wrong while processing your login. Please try again.");
                        }
                    }
                    catch (JsonException ex)
                    {
                        throw new Exception("We couldn’t complete your login right now. Please try again shortly.");
                    }
                }
                else
                {
                    if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.InternalServerError)
                        throw new Exception("Invalid ID or password. Please try again.");

                    throw new Exception("Login failed due to a server error. Please contact support.");
                }
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Unable to reach the server. Please check your internet connection and try again.");
            }
            return token;
        }

        public bool Register(RegisterViewModel register)
        {
            throw new NotImplementedException();
        }
    }
}
