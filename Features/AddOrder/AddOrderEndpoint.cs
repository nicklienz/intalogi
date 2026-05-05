using System;
using intalogi.Models;
using intalogi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace intalogi.Features.AddOrder
{
    public static class AddOrderEndpoint
    {
        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/orders", async([FromBody]AddOrderDto dto, IRepository repo, CancellationToken ct) =>
            {
                await repo.AddOrderWithItems(dto);
                return Results.Created();
            });
        }
    }
}
