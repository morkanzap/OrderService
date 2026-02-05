using FluentAssertions;
using MediatR;
using Moq;
using OrderService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Application.Tests.Features.Orders.Commands
{
    public class RemoveOrderCommandHandlerTests
    {
        [Fact]
        public async Task Should_remove_order_when_exists()
        {
            // Arrange
            var order = new Order(new Random().Next(Int32.MaxValue));

            var repoMock = new Mock<IOrderRepository>();
            repoMock
                .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync(order);

            var handler = new RemoveOrderCommandHandler(repoMock.Object);

            // Act
            var result = await handler.Handle(new RemoveOrderCommand(1), CancellationToken.None);

            // Assert
            result.Should().Be(Unit.Value);
            repoMock.Verify(r => r.RemoveAsync(order), Times.Once);
        }

    }
}
