using OrderService.Domain.Util;
using System.Windows.Input;

public record UpdateOrderCommand(int OrderId, string Status) : ICommand;
