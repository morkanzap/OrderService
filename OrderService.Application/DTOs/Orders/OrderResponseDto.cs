public record OrderResponseDto(
    int Id,
    DateTime OrderDate,
    string Status,
    List<OrderItemDto> Items
);