using Moq;
using MovieTicketBooking.Repositories.Interfaces;
using MovieTicketBooking.Services;

namespace MovieTicketBooking.Tests.Services;

public class MovieServicePagingTests
{
    [Fact]
    public async Task GetAllAsync_ClampsPageValuesAndTrimsTitle()
    {
        var repositoryMock = new Mock<IMovieRepository>();
        repositoryMock
            .Setup(repository => repository.GetAllAsync(1, 100, "leo"))
            .ReturnsAsync([]);
        repositoryMock
            .Setup(repository => repository.GetCountAsync("leo"))
            .ReturnsAsync(0);

        var service = new MovieService(repositoryMock.Object);

        var result = await service.GetAllAsync(0, 200, "  leo  ");

        Assert.Equal(1, result.PageNumber);
        Assert.Equal(100, result.PageSize);
        Assert.Equal(0, result.TotalRecords);
        Assert.Equal(0, result.TotalPages);
        Assert.Empty(result.Movies);
        repositoryMock.Verify(
            repository => repository.GetAllAsync(1, 100, "leo"),
            Times.Once);
        repositoryMock.Verify(
            repository => repository.GetCountAsync("leo"),
            Times.Once);
    }
}
