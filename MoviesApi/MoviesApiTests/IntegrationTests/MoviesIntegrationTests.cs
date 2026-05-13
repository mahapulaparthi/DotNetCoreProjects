using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MoviesApi.Dtos;
using MoviesApi.Repository.Repository.Services;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace MoviesApiTests.IntegrationTests
{
    public class MoviesIntegrationTests
    {
        private WebApplicationFactory<Program> _factory;
        private HttpClient _client;

        [SetUp]
        public void SetUp()
        {
            _factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.UseEnvironment("Testing");
                    builder.ConfigureServices(services =>
                    {
                        var descriptors = services.Where(
                            d => d.ServiceType.Name.Contains("MovieDbContext")).ToList();

                        foreach (var d in descriptors)
                            services.Remove(d);

                        services.AddDbContext<MovieDbContext>(options =>
                        {
                            options.UseInMemoryDatabase("TestDb");
                        });
                    });
                });

            _client = _factory.CreateClient();
        }
        //positive testcase for add
        [Test]
        public async Task AddMovie_ReturnsOk()
        {
            var movieDto = new MovieDto
            {
                Title = "Interstellar",
                Duration = "2h 49m",
                ReleasedDate = "2014-11-07",
                Rating = 8.6,
                Genres = new List<GenreDto>
                {
                    new GenreDto { GenreName = "Sci-Fi" }
                },
                Director = new DirectorDto
                {
                    DirectorName = "Christopher Nolan"
                },
                Actors = new List<ActorDto>
                {
                    new ActorDto
                    {
                        Name = "Matthew McConaughey",
                        RoleType = "Lead"
                    }
                }
            };


            var response = await _client.PostAsJsonAsync("/api/Movies/AddMovie", movieDto);

            Assert.That(response.IsSuccessStatusCode, Is.True);
        }

        //postive test case for getall
        [Test]
        public async Task GetAllMovies_ReturnsList()
        {
            // Arrange: Add a movie first so we have at least one in the list
            var movieDto = new MovieDto
            {
                Title = "Interstellar",
                Duration = "2h 49m",
                ReleasedDate = "2014-11-07",
                Rating = 8.6,
                Genres = new List<GenreDto> { new GenreDto { GenreName = "Sci-Fi" }, new GenreDto { GenreName = "Adventure" } },
                Director = new DirectorDto { DirectorName = "Christopher Nolan" },
                Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Matthew McConaughey", RoleType = "Lead" },
                    new ActorDto { Name = "Anne Hathaway", RoleType = "Supporting" }
                }
            };

            var postResponse = await _client.PostAsJsonAsync("/api/Movies/AddMovie", movieDto);
            postResponse.EnsureSuccessStatusCode();

            // Act: Call GetAllMovies
            var response = await _client.GetAsync("/api/Movies/GetAllMovies");

            // Assert
            response.EnsureSuccessStatusCode(); // Make sure status is 200 OK
            var movieList = await response.Content.ReadFromJsonAsync<List<MovieResponse>>();
            Assert.That(movieList, Is.Not.Null);
            Assert.That(movieList.Count, Is.GreaterThan(0));
            Assert.That(movieList.Any(m => m.Title == "Interstellar"), Is.True);
        }

        //positive test case for get
        [Test]
        public async Task GetMovieByTitle_ReturnsCorrectMovie()
        {
            // Arrange – Add a movie first
            var movieDto = new MovieDto
            {
                Title = "Inception",
                Duration = "2h 28m",
                ReleasedDate = "2010-07-16",
                Rating = 8.8,
                Genres = new List<GenreDto> { new GenreDto { GenreName = "Sci-Fi" }, new GenreDto { GenreName = "Horror" } },
                Director = new DirectorDto { DirectorName = "Christopher Nolan" },
                Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Leonardo DiCaprio", RoleType = "Lead" }
                }
            };

            var postResponse = await _client.PostAsJsonAsync("/api/Movies/AddMovie", movieDto);
            postResponse.EnsureSuccessStatusCode();

            // Act – Make a GET call to fetch by title
            var response = await _client.GetAsync($"/api/Movies/GetMovieByTitle?title=Inception");

            // Assert
            response.EnsureSuccessStatusCode();

            var movieList = await response.Content.ReadFromJsonAsync<List<MovieResponse>>();

            Assert.That(movieList, Is.Not.Null);
            Assert.That(movieList.Any(m => m.Title == "Inception"));
            Assert.That(movieList.Any(m => m.Director.DirectorName == "Christopher Nolan"));
        }

        //positive test case for update
        [Test]
        public async Task UpdateMovie_ReturnsOk()
        {
            // Arrange – Add a movie first
            var movieDto = new MovieDto
            {
                Title = "The Prestige",
                Duration = "2h 10m",
                ReleasedDate = "2006-10-20",
                Rating = 8.5,
                Genres = new List<GenreDto> { new GenreDto { GenreName = "Mystery" } },
                Director = new DirectorDto { DirectorName = "Christopher Nolan" },
                Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Hugh Jackman", RoleType = "Lead" },
                    new ActorDto { Name = "Christian Bale", RoleType = "Lead" }
                }
            };

            var addResponse = await _client.PostAsJsonAsync("/api/Movies/AddMovie", movieDto);
            addResponse.EnsureSuccessStatusCode();

            // Get the movie back by title (assumes it returns a list)
            var getResponse = await _client.GetAsync("/api/Movies/GetMovieByTitle?title=The Prestige");
            var movieList = await getResponse.Content.ReadFromJsonAsync<List<MovieResponse>>();

            var movieToUpdate = movieList.First();

            // Prepare updated movie
            movieToUpdate.Duration = "2h 15m"; // update
            movieToUpdate.Rating = 9.1; // update

            // Act – Send PUT to update
            var updateResponse = await _client.PutAsJsonAsync($"/api/Movies/UpdateMovie?movieCode={movieToUpdate.Movie_Code}", movieToUpdate);

            // Assert
            Assert.That(updateResponse.IsSuccessStatusCode, Is.True);
        }

        //positive testcase for delete
        [Test]
        public async Task DeleteMovie_ReturnsOk()
        {
            // Arrange – Add a movie first
            var movieDto = new MovieDto
            {
                Title = "The Prestige",
                Duration = "2h 10m",
                ReleasedDate = "2006-10-20",
                Rating = 8.5,
                Genres = new List<GenreDto> { new GenreDto { GenreName = "Mystery" }, new GenreDto { GenreName = "Sci-Fi" } },
                Director = new DirectorDto { DirectorName = "Christopher Nolan" },
                Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Hugh Jackman", RoleType = "Lead" },
                    new ActorDto { Name = "Christian Bale", RoleType = "Lead" }
                }
            };

            var addResponse = await _client.PostAsJsonAsync("/api/Movies/AddMovie", movieDto);
            addResponse.EnsureSuccessStatusCode();

            var getResponse = await _client.GetAsync("/api/Movies/GetMovieByTitle?title=The Prestige");
            var movieList = await getResponse.Content.ReadFromJsonAsync<List<MovieResponse>>();

            var movieToDelete = movieList.First();

            var deleteResponse = await _client.DeleteAsync($"/api/Movies/DeleteMovie?movieCode={movieToDelete.Movie_Code}");

            // Assert
            Assert.That(deleteResponse.IsSuccessStatusCode, Is.True);
        }

        //negative test case for add
        [Test]
        public async Task AddMovie_WithMissingFields_ReturnsBadRequest()
        {
            // Arrange – Add a movie first
            var movieDto = new MovieDto
            {
                Title = "",
                Duration = "2h 10m",
                ReleasedDate = "2006-10-20",
                Rating = 8.5,
                Genres = new List<GenreDto> { new GenreDto { GenreName = "Mystery" }, new GenreDto { GenreName = "Sci-Fi" } },
                Director = new DirectorDto { DirectorName = "Christopher Nolan" },
                Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Hugh Jackman", RoleType = "Lead" },
                    new ActorDto { Name = "Christian Bale", RoleType = "Lead" }
                }
            };

            //act
            var response = await _client.PostAsJsonAsync("/api/Movies/AddMovie", movieDto);
            //assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        //negative testcase for getall
        [Test]
        public async Task GetAllMovies_EmptyDatabase_ReturnsEmptyList()
        {
            //Arrange – clean up database manually
            using (var scope = _factory.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<MovieDbContext>();
                dbContext.Movies.RemoveRange(dbContext.Movies);
                dbContext.Directors.RemoveRange(dbContext.Directors);
                dbContext.Genres.RemoveRange(dbContext.Genres);
                dbContext.Actors.RemoveRange(dbContext.Actors);
                await dbContext.SaveChangesAsync();
            }

            var response = await _client.GetAsync("/api/Movies/GetAllMovies");
            var content = await response.Content.ReadAsStringAsync();
            var movies = JsonConvert.DeserializeObject<List<MovieResponse>>(content);

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(movies, Is.Empty);
        }

        //negative testcase for get
        [Test]
        public async Task GetMovieByTitle_WithInvalidTitle_ReturnsNotFoundOrEmpty()
        {
            //arrange
            var movieDto = new MovieDto
            {
                Title = "The Prestige",
                Duration = "2h 10m",
                ReleasedDate = "2006-10-20",
                Rating = 8.5,
                Genres = new List<GenreDto> { new GenreDto { GenreName = "Mystery" }, },
                Director = new DirectorDto { DirectorName = "Christopher Nolan" },
                Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Hugh Jackman", RoleType = "Lead" },
                    new ActorDto { Name = "Christian Bale", RoleType = "Lead" }
                }
            };

            //act
            var response = await _client.PostAsJsonAsync("/api/Movies/AddMovie", movieDto);

            // Act – Make a GET call to fetch by title
            var getResponse = await _client.GetAsync($"/api/Movies/GetMovieByTitle?title=Inception123");

            // Assert
            getResponse.EnsureSuccessStatusCode();

            var movieList = await getResponse.Content.ReadFromJsonAsync<List<MovieResponse>>();

            Assert.That(getResponse.IsSuccessStatusCode, Is.True);
            Assert.That(movieList, Is.Not.Null);
            Assert.That(movieList.Count(), Is.EqualTo(0));
        }

        //negative testcase for update
        [Test]
        public async Task UpdateMovie_WithInvalidCode_ReturnsBadRequest()
        {
            // Arrange – Add a movie first
            var movieDto = new MovieDto
            {
                Title = "The Prestige",
                Duration = "2h 10m",
                ReleasedDate = "2006-10-20",
                Rating = 8.5,
                Genres = new List<GenreDto> { new GenreDto { GenreName = "Mystery" }, new GenreDto { GenreName = "Action" } },
                Director = new DirectorDto { DirectorName = "Christopher Nolan" },
                Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Hugh Jackman", RoleType = "Lead" },
                    new ActorDto { Name = "Christian Bale", RoleType = "Lead" }
                }
            };

            var addResponse = await _client.PostAsJsonAsync("/api/Movies/AddMovie", movieDto);
            addResponse.EnsureSuccessStatusCode();

            // Get the movie back by title (assumes it returns a list)
            var getResponse = await _client.GetAsync("/api/Movies/GetMovieByTitle?title=The Prestige");
            var movieList = await getResponse.Content.ReadFromJsonAsync<List<MovieResponse>>();

            var movieToUpdate = movieList.First();

            // Prepare updated movie
            movieToUpdate.Duration = "2h 15m"; // update
            movieToUpdate.Rating = 9.1; // update
            var Movie_Code = "Mv123";

            // Act – Send PUT to update
            var updateResponse = await _client.PutAsJsonAsync($"/api/Movies/UpdateMovie?movieCode={Movie_Code}", movieToUpdate);

            // Assert
            Assert.That(updateResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        //negative testcase for delete
        [Test]
        public async Task DeleteMovie_WithInvalidCode_ReturnsBadRequest()
        {
            //arrange
            var Movie_Code = "Mv123";
            //act
            var deleteResponse = await _client.DeleteAsync($"/api/Movies/DeleteMovie?movieCode={Movie_Code}");

            // Assert
            Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task AddMultipleMovies_ThenGetAll_ReturnsCorrectCount()
        {
            //Arrange – clean up database manually
            using (var scope = _factory.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<MovieDbContext>();
                dbContext.Movies.RemoveRange(dbContext.Movies);
                dbContext.Directors.RemoveRange(dbContext.Directors);
                dbContext.Genres.RemoveRange(dbContext.Genres);
                dbContext.Actors.RemoveRange(dbContext.Actors);
                await dbContext.SaveChangesAsync();
            }
            // Arrange: Define multiple movie DTOs
            var moviesToAdd = new List<MovieDto>
            {
                new MovieDto
                {
                    Title = "Inception",
                    Duration = "2h 28m",
                    ReleasedDate = "2010-07-16",
                    Rating = 8.8,
                    Genres = new List < GenreDto > { new GenreDto { GenreName = "Sci-Fi" },new GenreDto { GenreName = "Action" } },
                    Director = new DirectorDto { DirectorName = "Christopher Nolan" },
                    Actors = new List<ActorDto>
                    {
                        new ActorDto { Name = "Leonardo DiCaprio", RoleType = "Lead" }
                    }
                },
                new MovieDto
                {
                    Title = "The Prestige",
                    Duration = "2h 10m",
                    ReleasedDate = "2006-10-20",
                    Rating = 8.5,
                    Genres = new List < GenreDto > { new GenreDto { GenreName = "Drama" },new GenreDto { GenreName = "Action" } },
                    Director = new DirectorDto { DirectorName = "Christopher Nolan" },
                    Actors = new List<ActorDto>
                    {
                        new ActorDto { Name = "Hugh Jackman", RoleType = "Lead" }
                    }
                }
            };

            // Act: Add movies
            foreach (var movie in moviesToAdd)
            {
                var response = await _client.PostAsJsonAsync("/api/Movies/AddMovie", movie);
                response.EnsureSuccessStatusCode();
            }

            // Act: Get all movies
            var getResponse = await _client.GetAsync("/api/Movies/GetAllMovies");
            getResponse.EnsureSuccessStatusCode();

            var movieList = await getResponse.Content.ReadFromJsonAsync<List<MovieResponse>>();

            // Assert
            Assert.That(movieList, Is.Not.Null);
            Assert.That(movieList.Count, Is.GreaterThanOrEqualTo(moviesToAdd.Count));

            foreach (var movie in moviesToAdd)
            {
                Assert.That(movieList.Any(m => m.Title == movie.Title), Is.True, $"Movie '{movie.Title}' not found in list.");
            }
        }

        [Test]
        public async Task UpdateMovie_ChangesPersistedCorrectly()
        {
            // Arrange: First add a movie
            var originalMovie = new MovieDto
            {
                Title = "Inception",
                Duration = "2h 28m",
                ReleasedDate = "2010-07-16",
                Rating = 8.8,
                Genres = new List<GenreDto> { new GenreDto { GenreName = "Sci-Fi" }, new GenreDto { GenreName = "Action" } },
                Director = new DirectorDto { DirectorName = "Christopher Nolan" },
                Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Leonardo DiCaprio", RoleType = "Lead" }
                }
            };

            var addResponse = await _client.PostAsJsonAsync("/api/Movies/AddMovie", originalMovie);
            addResponse.EnsureSuccessStatusCode();

            // Act: Get all movies and get the movieCode of the inserted movie
            var getResponse = await _client.GetAsync("/api/Movies/GetAllMovies");
            getResponse.EnsureSuccessStatusCode();
            var movies = await getResponse.Content.ReadFromJsonAsync<List<MovieResponse>>();

            var movieToUpdate = movies.FirstOrDefault(m => m.Title == "Inception");
            Assert.That(movieToUpdate, Is.Not.Null);

            // Modify details
            movieToUpdate.Duration = "2h 30m";
            movieToUpdate.Rating = 9.0;

            // Act: Send PUT request
            var updateResponse = await _client.PutAsJsonAsync($"/api/Movies/UpdateMovie?movieCode={movieToUpdate.Movie_Code}", movieToUpdate);
            updateResponse.EnsureSuccessStatusCode();

            // Assert: Fetch again and verify the changes
            var getAfterUpdate = await _client.GetAsync("/api/Movies/GetAllMovies");
            getAfterUpdate.EnsureSuccessStatusCode();
            var updatedMovies = await getAfterUpdate.Content.ReadFromJsonAsync<List<MovieResponse>>();

            var updatedMovie = updatedMovies.FirstOrDefault(m => m.Movie_Code == movieToUpdate.Movie_Code);
            Assert.That(updatedMovie, Is.Not.Null);
            Assert.That(updatedMovie.Duration, Is.EqualTo("2h 30m"));
            Assert.That(updatedMovie.Rating, Is.EqualTo(9.0));
        }

        [Test]
        public async Task DeleteMovie_ThenGetAll_VerifiesRemoved()
        {
            var movieDto = new MovieDto
            {
                Title = "HaryPotter",
                Duration = "2h 28m",
                ReleasedDate = "2009-07-16",
                Rating = 8.8,
                Genres = new List<GenreDto> { new GenreDto { GenreName = "Sci-Fi" }, new GenreDto { GenreName = "Action" }   },
                Director = new DirectorDto { DirectorName = "Christopher Nolan" },
                Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Leonardo DiCaprio", RoleType = "Lead" }
                }
            };

            var addResponse = await _client.PostAsJsonAsync("/api/Movies/AddMovie", movieDto);
            addResponse.EnsureSuccessStatusCode();

            var getResponse = await _client.GetAsync("/api/Movies/GetMovieByTitle?title=HaryPotter");
            var getMovie = await getResponse.Content.ReadFromJsonAsync<List<MovieResponse>>();

            var movieToDelete = getMovie.First();

            var deleteResponse = await _client.DeleteAsync($"/api/Movies/DeleteMovie?movieCode={movieToDelete.Movie_Code}");
            deleteResponse.EnsureSuccessStatusCode();
            var getAllResponse = await _client.GetAsync("/api/Movies/GetAllMovies");
            getAllResponse.EnsureSuccessStatusCode();

            var moviesList = await getAllResponse.Content.ReadFromJsonAsync<List<MovieResponse>>();
            var movie = moviesList.FirstOrDefault(m => m.Movie_Code == movieToDelete.Movie_Code);

            Assert.That(movie, Is.Null);
        }

        [TearDown]
        public void TearDown()
        {
            _client?.Dispose();
            _factory?.Dispose();
        }
    }
}
