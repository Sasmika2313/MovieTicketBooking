using Moq;
using MovieTicketBooking.DTOs.Movies;
using MovieTicketBooking.Models;
using MovieTicketBooking.Repositories.Interfaces;
using MovieTicketBooking.Services;

namespace MovieTicketBooking.Tests.Services;

public class MovieServiceCreateTests
{
    [Fact]
    public async Task CreateAsync_TrimsTextFieldsBeforeSavingMovie()
    {
        var repositoryMock = new Mock<IMovieRepository>();
        repositoryMock
            .Setup(repository => repository.AddAsync(It.IsAny<Movie>()))
            .ReturnsAsync((Movie movie) => movie);

        var service = new MovieService(repositoryMock.Object);
        var request = new CreateMovieRequest
        {
            Title = "  Leo  ",
            Description = "A movie",
            DurationMinutes = 120,
            ReleaseDate = new DateOnly(2024, 1, 1),
            Language = "  English  ",
            Genre = "  Drama  "
        };

        var result = await service.CreateAsync(request);

        Assert.Equal("Leo", result.Title);
        Assert.Equal("English", result.Language);
        Assert.Equal("Drama", result.Genre);
        repositoryMock.Verify(
            repository => repository.AddAsync(It.Is<Movie>(movie =>
                movie.Title == "Leo" &&
                movie.Language == "English" &&
                movie.Genre == "Drama")),
            Times.Once);
    }
}
