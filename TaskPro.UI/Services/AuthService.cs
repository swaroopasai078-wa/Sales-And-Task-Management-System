// Week 9 Day 2 - Auth Service
using System.Net.Http.Json;

namespace TaskPro.UI.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;

        public AuthService(HttpClient http)
        {
            _http = http;
        }

        public async Task<string> Login(object data)
        {
            var response = await _http.PostAsJsonAsync("api/auth/login", data);

            if (!response.IsSuccessStatusCode)
                return "Invalid";

            return await response.Content.ReadAsStringAsync();
        }
    }
}