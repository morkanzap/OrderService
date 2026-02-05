using FluentAssertions;
using Moq;
using Xunit;

namespace OrderService.Application.Tests.Features.Orders.Queries;

public class GetOrdersQueryHandlerTests
{
    [Fact]
    public async Task Should_return_list_of_orders_when_orders_exist()
    {
        // Arrange
        var orders = new List<OrderResponseDto>
        {
            new(
                Id: 1,
                OrderDate: DateTime.UtcNow.AddDays(-1),
                Status: "Created",
                Items: new List<OrderItemDto>()
            ),
            new(
                Id: 2,
                OrderDate: DateTime.UtcNow,
                Status: "Paid",
                Items: new List<OrderItemDto>()
            )
        };

        var repositoryMock = new Mock<IReadOrderRepository>();
        repositoryMock
            .Setup(r => r.GetOrdersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(orders);

        var handler = new GetOrdersQueryHandler(repositoryMock.Object);
        var query = new GetOrdersQuery();

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result[0].Id.Should().Be(1);
        result[1].Status.Should().Be("Paid");
    }

    [Fact]
    public async Task Should_return_empty_list_when_no_orders_exist()
    {
        // Arrange
        var repositoryMock = new Mock<IReadOrderRepository>();
        repositoryMock
            .Setup(r => r.GetOrdersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<OrderResponseDto>());

        var handler = new GetOrdersQueryHandler(repositoryMock.Object);
        var query = new GetOrdersQuery();

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Should_call_repository_once()
    {
        // Arrange
        var repositoryMock = new Mock<IReadOrderRepository>();
        repositoryMock
            .Setup(r => r.GetOrdersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<OrderResponseDto>());

        var handler = new GetOrdersQueryHandler(repositoryMock.Object);

        // Act
        await handler.Handle(new GetOrdersQuery(), CancellationToken.None);

        // Assert
        repositoryMock.Verify(
            r => r.GetOrdersAsync(It.IsAny<CancellationToken>()),
            Times.Once
        );
    }
}
