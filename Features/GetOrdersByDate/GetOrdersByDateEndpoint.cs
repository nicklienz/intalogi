using System;
using intalogi.Repositories;

namespace intalogi.Features.GetOrdersByDate
{
    public static class GetOrdersByDateEndpoint
    {
        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/orders/date", async(DateOnly datefilter, IRepository repo, CancellationToken ct) =>
            {
                var result = await repo.GetSalesByDateResponse(datefilter, ct);
                return result;
            });
        }
    }
}
