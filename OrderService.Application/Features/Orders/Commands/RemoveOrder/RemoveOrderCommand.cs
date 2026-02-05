using System.Windows.Input;

public record RemoveOrderCommand(int OrderId) : ICommand;
