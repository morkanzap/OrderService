using FluentAssertions;
using Moq;
using Xunit;

public class GetOrderByIdQueryHandlerTests
{
    [Fact]
    public async Task Should_return_order_when_order_exists()
    {
        // Arrange
        var orderId = 1;

        var expectedOrder = new OrderResponseDto(
            orderId,
            DateTime.UtcNow,
            "Created",
            new List<OrderItemDto>()
        );

        var repositoryMock = new Mock<IReadOrderRepository>();
        repositoryMock
            .Setup(r => r.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedOrder);

        var handler = new GetOrderByIdQueryHandler(repositoryMock.Object);

        var query = new GetOrderByIdQuery(orderId);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(orderId);
    }

    [Fact]
    public async Task Should_return_null_when_order_does_not_exist()
    {
        // Arrange
        var repositoryMock = new Mock<IReadOrderRepository>();
        repositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((OrderResponseDto?)null);

        var handler = new GetOrderByIdQueryHandler(repositoryMock.Object);

        // Act
        var result = await handler.Handle(new GetOrderByIdQuery(999), CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }
}
