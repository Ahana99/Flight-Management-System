using FlightFrontend.Models;
using FlightManagementFrontend.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace FlightManagementFrontend.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        private string baseUrl => _configuration["ApiGateway:ApiBaseUrl"];

        //Dependency Injection
        public ApiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        //Helper Methods for API Calls to add JWT Header
        private void AddJwt(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // To convert objects to JSON content
        private StringContent GetContent(object obj)
        {
            var json = JsonConvert.SerializeObject(obj);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }

        // To register user 
        public async Task<string> Register(RegisterDto register)
        {
            var response = await _httpClient.PostAsync(
                $"{baseUrl}/users/register",
                GetContent(register)
            );

            return await response.Content.ReadAsStringAsync();
        }

        //To login user
        public async Task<string> Login(LoginDto user)
        {
            var response = await _httpClient.PostAsync(
                $"{baseUrl}/users/login",
                GetContent(user)
            );

            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return null;

            return result;
        }

        // To get user details
        public async Task<List<FlightDto>> GetFlights()
        {
            var response = await _httpClient.GetAsync($"{baseUrl}/flights");

            var json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<List<FlightDto>>(json);
        }

        // To get flight details by id
        public async Task<FlightDto> GetFlightById(int id, string token)
        {
            AddJwt(token);

            var response = await _httpClient.GetAsync($"{baseUrl}/flights/{id}");

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<FlightDto>(json);
        }

        // To creatt flight
        public async Task<string> CreateFlight(FlightDto flight, string token)
        {
            AddJwt(token);

            var response = await _httpClient.PostAsync(
                $"{baseUrl}/flights",
                GetContent(flight)
            );

            return await response.Content.ReadAsStringAsync();
        }

        // To update flight
        public async Task<string> UpdateFlight(int id, FlightDto flight, string token)
        {
            AddJwt(token);

            var response = await _httpClient.PutAsync(
                $"{baseUrl}/flights/{id}",
                GetContent(flight)
            );

            return await response.Content.ReadAsStringAsync();
        }

        // To delete flight
        public async Task<string> DeleteFlight(int id, string token)
        {
            AddJwt(token);

            var response = await _httpClient.DeleteAsync($"{baseUrl}/flights/{id}");

            return await response.Content.ReadAsStringAsync();
        }

        // To get tickets of logged in user
        public async Task<List<TicketDto>> GetMyTickets(string token)
        {
            AddJwt(token);

            var response = await _httpClient.GetAsync($"{baseUrl}/tickets");

            var json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<List<TicketDto>>(json)
                   ?? new List<TicketDto>();
        }

        // To book a ticket
        public async Task<string> BookTicket(TicketDto ticket, string token)
        {
            AddJwt(token);

            var response = await _httpClient.PostAsync(
                $"{baseUrl}/tickets/book",
                GetContent(ticket)
            );

            return await response.Content.ReadAsStringAsync();
        }

        // To cancel a ticket
        public async Task<string> CancelTicket(int id, string token)
        {
            AddJwt(token);

            var response = await _httpClient.DeleteAsync($"{baseUrl}/tickets/{id}");

            return await response.Content.ReadAsStringAsync();
        }
    }
}