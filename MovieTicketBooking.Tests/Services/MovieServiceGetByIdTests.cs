using Moq;
using MovieTicketBooking.Models;
using MovieTicketBooking.Repositories.Interfaces;
using MovieTicketBooking.Services;

namespace MovieTicketBooking.Tests.Services;

public class MovieServiceGetByIdTests
{
    [Fact]
    public async Task GetByIdAsync_WhenMovieExists_ReturnsMappedMovieResponse()
    {
        const int movieId = 1;
        var movie = new Movie
        {
            MovieId = movieId,
            Title = "Inception",
            Description = "A science-fiction movie",
            DurationMinutes = 148,
            ReleaseDate = new DateOnly(2010, 7, 16),
            Language = "English",
            Genre = "Science Fiction"
        };

        var repositoryMock = new Mock<IMovieRepository>();
        repositoryMock
            .Setup(repository => repository.GetByIdAsync(movieId))
            .ReturnsAsync(movie);

        var service = new MovieService(repositoryMock.Object);

        var result = await service.GetByIdAsync(movieId);

        Assert.NotNull(result);
        Assert.Equal(movie.MovieId, result.MovieId);
        Assert.Equal(movie.Title, result.Title);
        Assert.Equal(movie.Description, result.Description);
        Assert.Equal(movie.DurationMinutes, result.DurationMinutes);
        Assert.Equal(movie.ReleaseDate, result.ReleaseDate);
        Assert.Equal(movie.Language, result.Language);
        Assert.Equal(movie.Genre, result.Genre);
        repositoryMock.Verify(repository => repository.GetByIdAsync(movieId), Times.Once);
    }
}
