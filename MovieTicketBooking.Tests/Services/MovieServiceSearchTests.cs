using Moq;
using MovieTicketBooking.Repositories.Interfaces;
using MovieTicketBooking.Services;

namespace MovieTicketBooking.Tests.Services;

public class MovieServiceSearchTests
{
    [Fact]
    public async Task SearchAsync_WhenTitleIsBlank_ReturnsEmptyListWithoutCallingRepository()
    {
        var repositoryMock = new Mock<IMovieRepository>();
        var service = new MovieService(repositoryMock.Object);

        var result = await service.SearchAsync("   ");

        Assert.Empty(result);
        repositoryMock.Verify(
            repository => repository.SearchAsync(It.IsAny<string>()),
            Times.Never);
    }
}
