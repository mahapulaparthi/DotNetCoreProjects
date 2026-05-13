using MoviesManagementApp.Models;
using Newtonsoft.Json;
using System.Text;

namespace MoviesManagementApp.Services
{
    public class MovieService : IMovieService
    {
        private readonly HttpClient _httpClient;

        public MovieService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<MovieResponse>> GetAllMovies()
        {
            var response = await _httpClient.GetAsync("https://localhost:44362/api/Movies/GetAllMovies");

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var movies = JsonConvert.DeserializeObject<List<MovieResponse>>(jsonString);
                return movies;
            }

            // Optional: log the error or throw an exception
            return new List<MovieResponse>(); // Return an empty list on failure
        }
    }
}
