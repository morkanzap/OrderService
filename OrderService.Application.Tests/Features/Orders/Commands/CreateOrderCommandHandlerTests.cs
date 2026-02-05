using FluentAssertions;
using MediatR;
using Moq;
using OrderService.Domain.Entities;
using OrderService.Domain.Exceptions;
using Xunit;

namespace OrderService.Application.Tests.Features.Orders.Commands;

public class CreateOrderCommandHandlerTests
{
    [Fact]
    public async Task Should_create_order_and_return_order_id()
    {
        // Arrange
        var customer = new Customer("Cliente Teste", "cliente@email.com", "11999999999");

        var product = new Product("Produto A", 100m);

        var command = new CreateOrderCommand(
            new List<CreateOrderItemDto>
            {
                new(
                    ProductId: product.Id,
                    Quantity: 2
                )
            }
        );

        var orderRepositoryMock = new Mock<IOrderRepository>();
        var productRepositoryMock = new Mock<IProductRepository>();
        var customerRepositoryMock = new Mock<ICustomerRepository>();

        customerRepositoryMock
            .Setup(r => r.GetDefaultAsync())
            .ReturnsAsync(customer);

        productRepositoryMock
            .Setup(r => r.GetByIdAsync(product.Id))
            .ReturnsAsync(product);

        orderRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);

        var handler = new CreateOrderCommandHandler(
            orderRepositoryMock.Object,
            productRepositoryMock.Object,
            customerRepositoryMock.Object
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().Be(Unit.Value);

        orderRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Order>()),
            Times.Once
        );

    }

    [Fact]
    public async Task Should_throw_exception_when_product_not_found()
    {
        // Arrange
        var command = new CreateOrderCommand(
            new List<CreateOrderItemDto>
            {
                new(ProductId: 999, Quantity: 1)
            }
        );

        var productRepositoryMock = new Mock<IProductRepository>();
        var orderRepositoryMock = new Mock<IOrderRepository>();
        var customerRepositoryMock = new Mock<ICustomerRepository>();

        customerRepositoryMock
            .Setup(r => r.GetDefaultAsync())
            .ReturnsAsync(new Customer("Cliente", "email@email.com", "111111111"));

        productRepositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Product?)null);

        var handler = new CreateOrderCommandHandler(
            orderRepositoryMock.Object,
            productRepositoryMock.Object,
            customerRepositoryMock.Object
        );

        // Act
        Func<Task> act = async () =>
            await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Product with ID '999' was not found.");
    }

    [Fact]
    public async Task Should_throw_exception_when_quantity_is_invalid()
    {
        // Arrange
        var product = new Product("Produto A", 100m);

        var command = new CreateOrderCommand(
            new List<CreateOrderItemDto>
            {
                new(ProductId: product.Id, Quantity: 0)
            }
        );

        var orderRepositoryMock = new Mock<IOrderRepository>();
        var productRepositoryMock = new Mock<IProductRepository>();
        var customerRepositoryMock = new Mock<ICustomerRepository>();

        customerRepositoryMock
            .Setup(r => r.GetDefaultAsync())
            .ReturnsAsync(new Customer("Cliente", "email@email.com", "111111111"));

        productRepositoryMock
            .Setup(r => r.GetByIdAsync(product.Id))
            .ReturnsAsync(product);

        var handler = new CreateOrderCommandHandler(
            orderRepositoryMock.Object,
            productRepositoryMock.Object,
            customerRepositoryMock.Object
        );

        // Act
        Func<Task> act = async () =>
            await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("*Quantity*");
    }
}
