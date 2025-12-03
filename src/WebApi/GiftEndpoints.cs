using VictorFrye.SecretSanta.Core;

namespace VictorFrye.SecretSanta.WebApi;

public static class GiftEndpoints
{
    internal const string BaseRoute = "/api/wishlists/{wishlistId:guid}/gifts";

    public static IEndpointRouteBuilder MapGiftEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(BaseRoute, PostGift)
            .Produces<Gift>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status404NotFound);

        endpoints.MapGet(BaseRoute, GetGiftsByWishlist)
            .Produces<IEnumerable<Gift>>()
            .CacheOutput(p => p.Expire(TimeSpan.FromSeconds(10)));

        endpoints.MapGet($"{BaseRoute}/{{id:guid}}", GetGiftById)
            .Produces<Gift>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .CacheOutput(p => p.Expire(TimeSpan.FromSeconds(10)));

        endpoints.MapPut($"{BaseRoute}/{{id:guid}}", PutGift)
            .Produces<Gift>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        endpoints.MapDelete($"{BaseRoute}/{{id:guid}}", DeleteGift)
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return endpoints;
    }

    public static async Task<IResult> PostGift(Guid wishlistId, Gift gift, IGiftService service, CancellationToken cancellationToken)
    {
        var created = await service.CreateGift(wishlistId, gift, cancellationToken);

        if (created is null)
        {
            return Results.NotFound(wishlistId);
        }

        return Results.Created($"/api/wishlists/{wishlistId}/gifts/{created.Id}", created);
    }

    public static async Task<IResult> GetGiftsByWishlist(Guid wishlistId, IGiftService service, CancellationToken cancellationToken)
    {
        var gifts = await service.RetrieveGiftsByWishlistId(wishlistId, cancellationToken);

        return Results.Ok(gifts);
    }

    public static async Task<IResult> GetGiftById(Guid wishlistId, Guid id, IGiftService service, CancellationToken cancellationToken)
    {
        var gift = await service.RetrieveGiftById(wishlistId, id, cancellationToken);

        return gift is null ? Results.NotFound(id) : Results.Ok(gift);
    }

    public static async Task<IResult> PutGift(Guid wishlistId, Guid id, Gift gift, IGiftService service, CancellationToken cancellationToken)
    {
        var updatedGift = await service.UpdateGift(wishlistId, id, gift, cancellationToken);

        if (updatedGift is null)
        {
            return Results.NotFound(wishlistId);
        }

        return Results.Ok(updatedGift);
    }

    public static async Task<IResult> DeleteGift(Guid wishlistId, Guid id, IGiftService service, CancellationToken cancellationToken)
    {
        var result = await service.DeleteGift(wishlistId, id, cancellationToken);

        return result switch
        {
            null => Results.NotFound(wishlistId),
            false => Results.NotFound(id),
            true => Results.NoContent()
        };
    }
}
