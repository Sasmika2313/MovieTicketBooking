using Moq;
using MovieTicketBooking.Repositories.Interfaces;
using MovieTicketBooking.Services;

namespace MovieTicketBooking.Tests.Services;

public class MovieServiceDeleteTests
{
    [Fact]
    public async Task DeleteAsync_WhenRepositoryDeletesMovie_ReturnsTrue()
    {
        const int movieId = 1;
        var repositoryMock = new Mock<IMovieRepository>();
        repositoryMock
            .Setup(repository => repository.DeleteAsync(movieId))
            .ReturnsAsync(true);

        var service = new MovieService(repositoryMock.Object);

        var result = await service.DeleteAsync(movieId);

        Assert.True(result);
        repositoryMock.Verify(repository => repository.DeleteAsync(movieId), Times.Once);
    }
}
