using intalogi.Models;

namespace intalogi.Features.AddOrder
{
    public record AddOrderDto (Guid PelangganId, List<OrderItem> OrderItems );
}
