using AutoMapper;
using Moq;
using NUnit.Framework;
using MoviesApi.Business;
using MoviesApi.Dtos;
using MoviesApi.Repository.Repository.Models;
using MoviesApi.Repository.Repository.Services;
using System.Collections.Generic;

[TestFixture]
public class MovieServiceTests
{
    private Mock<IMapper> _mapperMock;
    private Mock<IMovieRepository> _movieRepositoryMock;
    private MovieService _movieService;

    [SetUp]
    public void Setup()
    {
        _mapperMock = new Mock<IMapper>();
        _movieRepositoryMock = new Mock<IMovieRepository>();
        _movieService = new MovieService(_mapperMock.Object, _movieRepositoryMock.Object);
    }

    [Test]
    public void AddMovie_ValidData_ReturnsTrue()
    {
        // Arrange
        var movieDto = new MovieDto
        {
            Title = "Test Movie",
            Duration = "2h",
            ReleasedDate = "2023-01-01",
            Rating = 8.5,
            Genres = new List<GenreDto> { new GenreDto { GenreName = "Action" }, new GenreDto { GenreName = "Action" } },
            Director = new DirectorDto { DirectorName = "John Doe" },
            Actors = new List<ActorDto>
            {
                new ActorDto { Name = "Actor 1", RoleType = "Lead" }
            }
        };

        var mappedMovie = new Movie
        {
            Title = "Test Movie",
            Duration = "2h",
            ReleasedDate = "2023-01-01",
            Rating = 8.5,
            Genres = new List<Genre> { new Genre { GenreName = "Action" }, new Genre { GenreName = "Action" } },
            Director = new Director { DirectorName = "John Doe" },
            MovieActors = new List<MovieActor>
            {
                new MovieActor { Actor = new Actor { Name = "Actor 1" }, RoleType = "Lead" }
            }
        };

        // Mock AutoMapper to return the mapped movie when mapping from MovieDto
        _mapperMock.Setup(m => m.Map<Movie>(movieDto)).Returns(mappedMovie);

        // Mock repository method
        _movieRepositoryMock.Setup(r => r.AddMovie(mappedMovie)).Returns(true);

        // Act
        var result = _movieService.AddMovie(movieDto);

        _mapperMock.Verify(m => m.Map<Movie>(movieDto), Times.Once);
        _movieRepositoryMock.Verify(r => r.AddMovie(It.IsAny<Movie>()), Times.Once);
        Assert.IsTrue(result);
    }
    [Test]
    public void GetAllMovies_RepositoryReturnsMovies_ReturnsMappedResponses()
    {
        // Arrange
        var movies = new List<Movie>
            {
                new Movie { Title = "Movie 1", Genres = new List<Genre>(), Director = new Director(), MovieActors = new List<MovieActor>() },
                new Movie { Title = "Movie 2", Genres = new List < Genre >(), Director = new Director(), MovieActors = new List<MovieActor>() }
            };

        _movieRepositoryMock.Setup(r => r.GetAllMovies()).Returns(movies);
        _mapperMock.Setup(m => m.Map<MovieResponse>(It.IsAny<Movie>())).Returns((Movie movie) =>
            new MovieResponse { Title = movie.Title });

        // Act
        var result = _movieService.GetAllMovies();

        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Movie 1", result[0].Title);
    }

    [Test]
    public void GetMovieByTitle_ValidTitle_ReturnsMappedMovies()
    {
        // Arrange
        string title = "Inception";
        var movieList = new List<Movie>
            {
                new Movie { Title = "Inception", Genres = new List < Genre >(), Director = new Director(), MovieActors = new List<MovieActor>() }
            };

        _movieRepositoryMock.Setup(r => r.GetMovieByTitle(title)).Returns(movieList);
        _mapperMock.Setup(m => m.Map<MovieResponse>(It.IsAny<Movie>())).Returns((Movie movie) =>
            new MovieResponse { Title = movie.Title });

        // Act
        var result = _movieService.GetMovieByTitle(title);

        // Assert
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("Inception", result[0].Title);
    }

    [Test]
    public void UpdateMovie_ValidInput_ReturnsTrue()
    {
        // Arrange
        string movieCode = "Inception-2010-07-16";
        var response = new MovieResponse
        {
            Title = "Inception",
            Genres = new List<GenreDto>(),
            Director = new DirectorDto(),
            Actors = new List<ActorDto>()
        };

        var mappedMovie = new Movie
        {
            Title = "Inception",
            Genres = new List<Genre>(),
            Director = new Director(),
            MovieActors = new List<MovieActor>()
        };

        _mapperMock.Setup(m => m.Map<Movie>(response)).Returns(mappedMovie);
        _movieRepositoryMock.Setup(r => r.UpdateMovieDetails(movieCode, mappedMovie)).Returns(true);

        // Act
        var result = _movieService.UpdateMovie(movieCode, response);

        // Assert
        Assert.IsTrue(result);
    }
    [Test]
    public void AddMovie_ServiceReturnsFalse_ReturnsFalse()
    {
        // Arrange
        var movieDto = new MovieDto
        {
            Title = "Inception",
            ReleasedDate = "2010-07-16",
            Duration = "148 min",
            Rating = 8.8,
            Genres = new List<GenreDto> { new GenreDto { GenreName = "Sci-Fi" }, new GenreDto { GenreName = "Action" } },
            Director = new DirectorDto { DirectorName = "Christopher Nolan" },
            Actors = new List<ActorDto>
            {
                new ActorDto { Name = "Leonardo DiCaprio", RoleType = "Lead" }
            }
        };

        var mappedMovie = new Movie
        {
            Title = "Inception",
            Genres = new List<Genre> { new Genre { GenreName = "Action" }, new Genre { GenreName = "Action" } },
            Director = new Director { DirectorName = "Christopher Nolan" },
            MovieActors = new List<MovieActor>
            {
                new MovieActor { Actor = new Actor { Name = "Leonardo DiCaprio" }, RoleType = "Lead" }
            }
        };

        _mapperMock.Setup(m => m.Map<Movie>(movieDto)).Returns(mappedMovie);
        _movieRepositoryMock.Setup(r => r.AddMovie(It.IsAny<Movie>())).Returns(false); // Simulating failure on adding movie

        // Act
        var result = _movieService.AddMovie(movieDto);

        // Assert
        Assert.IsFalse(result);
        _movieRepositoryMock.Verify(r => r.AddMovie(It.IsAny<Movie>()), Times.Once);
    }
    [Test]
    public void GetAllMovies_ThrowsException_ReturnsEmptyList()
    {
        // Arrange
        _movieRepositoryMock.Setup(r => r.GetAllMovies()).Throws(new System.Exception("Database error"));

        // Act & Assert
        var result = Assert.Throws<System.Exception>(() => _movieService.GetAllMovies());
        Assert.That(result.Message, Is.EqualTo("Database error"));
    }
    [Test]
    public void GetMovieByTitle_ThrowsException_ReturnsEmptyList()
    {
        // Arrange
        string title = "Inception";
        _movieRepositoryMock.Setup(r => r.GetMovieByTitle(title)).Throws(new System.Exception("Database error"));

        // Act & Assert
        var result = Assert.Throws<System.Exception>(() => _movieService.GetMovieByTitle(title));
        Assert.That(result.Message, Is.EqualTo("Database error"));
    }
    [Test]
    public void UpdateMovie_ServiceReturnsFalse_ReturnsFalse()
    {
        // Arrange
        string movieCode = "Inception-2010-07-16";
        var response = new MovieResponse
        {
            Title = "Inception",
            Genres = new List<GenreDto>(),
            Director = new DirectorDto(),
            Actors = new List<ActorDto>()
        };

        var mappedMovie = new Movie
        {
            Title = "Inception",
            Genres = new List<Genre>(),
            Director = new Director(),
            MovieActors = new List<MovieActor>()
        };

        _mapperMock.Setup(m => m.Map<Movie>(response)).Returns(mappedMovie);
        _movieRepositoryMock.Setup(r => r.UpdateMovieDetails(movieCode, mappedMovie)).Returns(false); // Simulating failure on update

        // Act
        var result = _movieService.UpdateMovie(movieCode, response);

        // Assert
        Assert.IsFalse(result);
    }
    [Test]
    public void UpdateMovie_ThrowsException_ReturnsFalse()
    {
        // Arrange
        string movieCode = "Inception-2010-07-16";
        var response = new MovieResponse
        {
            Title = "Inception",
            Genres = new List<GenreDto>(),
            Director = new DirectorDto(),
            Actors = new List<ActorDto>()
        };

        var mappedMovie = new Movie
        {
            Title = "Inception",
            Genres = new List<Genre>(),
            Director = new Director(),
            MovieActors = new List<MovieActor>()
        };

        _mapperMock.Setup(m => m.Map<Movie>(response)).Returns(mappedMovie);
        _movieRepositoryMock.Setup(r => r.UpdateMovieDetails(movieCode, mappedMovie)).Throws(new System.Exception("Update failed"));

        // Act & Assert
        var ex = Assert.Throws<System.Exception>(() => _movieService.UpdateMovie(movieCode, response));
        Assert.That(ex.Message, Is.EqualTo("Update failed"));
    }

}
