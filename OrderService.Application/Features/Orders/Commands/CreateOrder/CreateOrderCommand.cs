public record CreateOrderCommand(List<CreateOrderItemDto> Items) : ICommand;
