using Moq;
using NUnit.Framework;
using MoviesApi.Controllers;
using MoviesApi.Dtos;
using MoviesApi.Repository.Repository.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using MoviesApi.Business;

[TestFixture]
public class MoviesControllerTests
{
    private Mock<IMovieService> _movieServiceMock;
    private Mock<IMovieRepository> _movieRepositoryMock;
    private MoviesController _controller;

    [SetUp]
    public void Setup()
    {
        _movieServiceMock = new Mock<IMovieService>();
        _movieRepositoryMock = new Mock<IMovieRepository>();
        _controller = new MoviesController(_movieServiceMock.Object, _movieRepositoryMock.Object);
    }

    [Test]
    public void AddMovie_ValidData_ReturnsOk()
    {
        var movieDto = new MovieDto
        {
            Title = "Interstellar",
            Duration = "2h 49m",
            ReleasedDate = "2014-11-07",
            Rating = 8.6,
            Genres = new List<GenreDto> { new GenreDto { GenreName = "Sci-Fi" }, new GenreDto { GenreName = "Action" } },
            Director = new DirectorDto { DirectorName = "Christopher Nolan" },
            Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Matthew McConaughey", RoleType = "Lead" }
                }
        };
        _movieServiceMock.Setup(s => s.AddMovie(movieDto)).Returns(true);

        var result = _controller.AddMovie(movieDto) as OkObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        Assert.AreEqual("Movie Added Successfully", result.Value);
    }
    [Test]
    public void GetAllMovies_ReturnsMovieList()
    {
        var movieList = new List<MovieResponse>
        {
            new MovieResponse
            {
                Movie_Code = "Interstellar-2020-01-01",
                Title = "Interstellar",
                Duration = "2h",
                ReleasedDate = "2020-01-01",
                Rating = 8.5,
                Genres = new List<GenreDto> { new GenreDto { GenreName = "Action" }, new GenreDto { GenreName = "Sci-fi" } },
                Director = new DirectorDto { DirectorName = "Director 1" },
                Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Actor A", RoleType = "Lead" },
                    new ActorDto { Name = "Actor B", RoleType = "Supporting" }
                }
            },
            new MovieResponse
            {
                Movie_Code = "Inception-2021-06-15",
                Title = "Inception",
                Duration = "1h 45m",
                ReleasedDate = "2021-06-15",
                Rating = 7.9,
                Genres = new List<GenreDto> { new GenreDto { GenreName = "Action" }, new GenreDto { GenreName = "Sci-fi" } },
                Director = new DirectorDto { DirectorName = "Director 2" },
                Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Actor X", RoleType = "Lead" }
                }
            }
        };

        _movieServiceMock.Setup(s => s.GetAllMovies()).Returns(movieList);

        var result = _controller.GetAllMovies() as OkObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        Assert.AreEqual(movieList, result.Value);
    }
    [Test]
    public void GetMovieByTitle_ValidTitle_ReturnsMovies()
    {
        var title = "Inception";
        var movieList = new List<MovieResponse>
        {
            new MovieResponse
            {
                Movie_Code = "Inception-2021-06-15",
                Title = "Inception",
                Duration = "1h 45m",
                ReleasedDate = "2021-06-15",
                Rating = 7.9,
                Genres = new List<GenreDto> { new GenreDto { GenreName = "Action" }, new GenreDto { GenreName = "Drama" } },
                Director = new DirectorDto { DirectorName = "Director 2" },
                Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Actor X", RoleType = "Lead" }
                }
            }
        };

        _movieServiceMock.Setup(s => s.GetMovieByTitle(title)).Returns(movieList);

        var result = _controller.GetMovieByTitle(title) as OkObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        Assert.AreEqual(movieList, result.Value);
    }
    [Test]
    public void UpdateMovie_ValidData_ReturnsOk()
    {
        var movieCode = "Inception-2021-06-15";
        var movieDto = new MovieResponse
        {
            Movie_Code = "Inception-2021-06-15",
            Title = "Inception",
            Duration = "1h 45m",
            ReleasedDate = "2021-06-15",
            Rating = 7.9,
            Genres = new List<GenreDto> { new GenreDto { GenreName = "Action" }, new GenreDto { GenreName = "Drama" } },
            Director = new DirectorDto { DirectorName = "Director 2" },
            Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Actor X", RoleType = "Lead" }
                }
        };

        _movieServiceMock.Setup(s => s.UpdateMovie(movieCode, movieDto)).Returns(true);

        var result = _controller.UpdateMovie(movieCode, movieDto) as OkObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        Assert.AreEqual("Movie Updated", result.Value);
    }
    [Test]
    public void DeleteMovie_ValidCode_ReturnsOk()
    {
        var movieCode = "Inception-2021-06-15";
        _movieRepositoryMock.Setup(r => r.DeleteMovie(movieCode)).Returns(true);

        var result = _controller.DeleteMovie(movieCode) as OkObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        Assert.AreEqual("Movie Deleted Successfully", result.Value);
    }
    [Test]
    public void AddMovie_InvalidModel_ReturnsBadRequest()
    {
        var movieDto = new MovieDto
        {
            Title = "",
            Duration = "2h 49m",
            ReleasedDate = "2014-11-07",
            Rating = 8.6,
            Genres = new List<GenreDto> { new GenreDto { GenreName = "Sci-Fi" }, new GenreDto { GenreName = "Action" } },
            Director = new DirectorDto { DirectorName = "Christopher Nolan" },
            Actors = new List<ActorDto>
                {
                    new ActorDto { Name = "Matthew McConaughey", RoleType = "Lead" }
                }
        };
        _controller.ModelState.AddModelError("Title", "Required");
        var result = _controller.AddMovie(movieDto) as BadRequestObjectResult;

        Assert.That(result.StatusCode, Is.EqualTo(400));
    }
    [Test]
    public void GetAllMovies_ThrowsException_Returns500()
    {
        _movieServiceMock.Setup(s => s.GetAllMovies()).Throws(new Exception("DB error"));

        var result = _controller.GetAllMovies() as ObjectResult;

        Assert.That(result.StatusCode, Is.EqualTo(500));
        Assert.That(result.Value, Is.EqualTo("DB error"));
    }
    [Test]
    public void GetMovieByTitle_InvalidModel_ReturnsBadRequest()
    {
        var movieTitle = "";
        _controller.ModelState.AddModelError("Title", "Required");
        var result = _controller.GetMovieByTitle(movieTitle) as BadRequestObjectResult;

        Assert.That(result.StatusCode, Is.EqualTo(400));
    }
    [Test]
    public void UpdateMovie_ValidInput_ReturnsBadRequest()
    {
        var dto = new MovieResponse { Title = "Updated" };
        _movieServiceMock.Setup(s => s.UpdateMovie("MV123", dto)).Returns(false);

        var result = _controller.UpdateMovie("MV123", dto) as BadRequestObjectResult;

        Assert.That(result.StatusCode, Is.EqualTo(400));
        Assert.That(result.Value, Is.EqualTo("Error updating Movies"));
    }
    [Test]
    public void DeleteMovie_ValidInput_ReturnsBadRequest()
    {
        _movieRepositoryMock.Setup(r => r.DeleteMovie("MV123")).Returns(false);

        var result = _controller.DeleteMovie("MV123") as BadRequestObjectResult;

        Assert.That(result.StatusCode, Is.EqualTo(400));
        Assert.That(result.Value, Is.EqualTo("Error deleting movie"));
    }

}
