using Moq;
using MovieTicketBooking.DTOs.Movies;
using MovieTicketBooking.Models;
using MovieTicketBooking.Repositories.Interfaces;
using MovieTicketBooking.Services;

namespace MovieTicketBooking.Tests.Services;

public class MovieServiceTests
{
    private readonly Mock<IMovieRepository> _mockRepository;
    private readonly MovieService _movieService;

    public MovieServiceTests()
    {
        _mockRepository = new Mock<IMovieRepository>();
        _movieService = new MovieService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMovie_WhenMovieExists()
    {
        // Arrange
        var movie = new Movie
        {
            MovieId = 1,
            Title = "Leo",
            DurationMinutes = 150,
            ReleaseDate = new DateTime(2023, 10, 19),
            Language = "Tamil",
            Genre = "Action"
        };

        _mockRepository
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(movie);

        // Act
        var result = await _movieService.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Leo", result.Title);
        Assert.Equal(1, result.MovieId);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenMovieDoesNotExist()
    {
        // Arrange
        _mockRepository
            .Setup(repository => repository.GetByIdAsync(100))
            .ReturnsAsync((Movie?)null);

        // Act
        var result = await _movieService.GetByIdAsync(100);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByTitleAsync_ReturnsMovie_WhenMovieExists()
    {
        // Arrange
        var movie = new Movie
        {
            MovieId = 2,
            Title = "Vikram",
            DurationMinutes = 170,
            ReleaseDate = new DateTime(2022, 6, 3),
            Language = "Tamil",
            Genre = "Action"
        };

        _mockRepository
            .Setup(repository => repository.GetByTitleAsync("Vikram"))
            .ReturnsAsync(movie);

        // Act
        var result = await _movieService.GetByTitleAsync("Vikram");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Vikram", result.Title);
        Assert.Equal(2, result.MovieId);
    }

    [Fact]
    public async Task GetByTitleAsync_ReturnsNull_WhenMovieDoesNotExist()
    {
        // Arrange
        _mockRepository
            .Setup(repository => repository.GetByTitleAsync("Unknown"))
            .ReturnsAsync((Movie?)null);

        // Act
        var result = await _movieService.GetByTitleAsync("Unknown");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMovies_WhenMoviesExist()
    {
        // Arrange
        var movies = new List<Movie>
        {
            new Movie
            {
                MovieId = 1,
                Title = "Leo",
                DurationMinutes = 150,
                ReleaseDate = new DateTime(2023, 10, 19),
                Language = "Tamil",
                Genre = "Action"
            },
            new Movie
            {
                MovieId = 2,
                Title = "Vikram",
                DurationMinutes = 170,
                ReleaseDate = new DateTime(2022, 6, 3),
                Language = "Tamil",
                Genre = "Action"
            }
        };

        _mockRepository
            .Setup(repository => repository.GetAllAsync(null, 1, 10))
            .ReturnsAsync(movies);

        // Act
        var result = await _movieService.GetAllAsync(null, 1, 10);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("Leo", result[0].Title);
        Assert.Equal("Vikram", result[1].Title);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmptyList_WhenNoMoviesExist()
    {
        // Arrange
        _mockRepository
            .Setup(repository => repository.GetAllAsync(null, 1, 10))
            .ReturnsAsync(new List<Movie>());

        // Act
        var result = await _movieService.GetAllAsync(null, 1, 10);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task CreateAsync_ReturnsCreatedMovie()
    {
        // Arrange
        var dto = new CreateMovieDto
        {
            Title = "Master",
            Description = "Action thriller movie",
            DurationMinutes = 179,
            ReleaseDate = new DateTime(2021, 1, 13),
            Language = "Tamil",
            Genre = "Action"
        };

        _mockRepository
            .Setup(repo => repo.AddAsync(It.IsAny<Movie>()))
            .Callback<Movie>(movie => movie.MovieId = 3)
            .Returns(Task.CompletedTask);

        // Act
        var result = await _movieService.CreateAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.MovieId);
        Assert.Equal("Master", result.Title);
        Assert.Equal("Action thriller movie", result.Description);
        Assert.Equal(179, result.DurationMinutes);
        Assert.Equal("Tamil", result.Language);
        Assert.Equal("Action", result.Genre);

        _mockRepository.Verify(
            repo => repo.AddAsync(It.IsAny<Movie>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsTrue_WhenMovieExists()
    {
        // Arrange
        var movie = new Movie
        {
            MovieId = 1,
            Title = "Old Movie",
            Description = "Old description",
            DurationMinutes = 120,
            ReleaseDate = new DateTime(2020, 1, 1),
            Language = "English",
            Genre = "Drama"
        };

        var dto = new UpdateMovieDto
        {
            Title = "Updated Movie",
            Description = "Updated description",
            DurationMinutes = 150,
            ReleaseDate = new DateTime(2022, 5, 10),
            Language = "Tamil",
            Genre = "Action"
        };

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(movie);

        _mockRepository
            .Setup(repo => repo.UpdateAsync(It.IsAny<Movie>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _movieService.UpdateAsync(1, dto);

        // Assert
        Assert.True(result);
        Assert.Equal("Updated Movie", movie.Title);
        Assert.Equal("Updated description", movie.Description);
        Assert.Equal(150, movie.DurationMinutes);
        Assert.Equal("Tamil", movie.Language);
        Assert.Equal("Action", movie.Genre);

        _mockRepository.Verify(
            repo => repo.UpdateAsync(It.IsAny<Movie>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsFalse_WhenMovieDoesNotExist()
    {
        // Arrange
        _mockRepository
            .Setup(repo => repo.GetByIdAsync(100))
            .ReturnsAsync((Movie?)null);

        var dto = new UpdateMovieDto
        {
            Title = "Updated Movie",
            Description = "Updated description",
            DurationMinutes = 150,
            ReleaseDate = new DateTime(2022, 5, 10),
            Language = "Tamil",
            Genre = "Action"
        };

        // Act
        var result = await _movieService.UpdateAsync(100, dto);

        // Assert
        Assert.False(result);

        _mockRepository.Verify(
            repo => repo.UpdateAsync(It.IsAny<Movie>()),
            Times.Never);
    }
    [Fact]
    public async Task DeleteAsync_ReturnsTrue_WhenMovieExists()
    {
        // Arrange
        var movie = new Movie
        {
            MovieId = 1,
            Title = "Master",
            DurationMinutes = 179,
            ReleaseDate = new DateTime(2021, 1, 13),
            Language = "Tamil",
            Genre = "Action"
        };

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(movie);

        _mockRepository
            .Setup(repo => repo.DeleteAsync(movie))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _movieService.DeleteAsync(1);

        // Assert
        Assert.True(result);

        _mockRepository.Verify(
            repo => repo.DeleteAsync(movie),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenMovieDoesNotExist()
    {
        // Arrange
        _mockRepository
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync((Movie?)null);

        // Act
        var result = await _movieService.DeleteAsync(1);

        // Assert
        Assert.False(result);

        _mockRepository.Verify(
            repo => repo.DeleteAsync(It.IsAny<Movie>()),
            Times.Never);
    }
}
