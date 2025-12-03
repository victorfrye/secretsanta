using VictorFrye.SecretSanta.Core;

namespace VictorFrye.SecretSanta.WebApi;

public static class WishlistEndpoints
{
    internal const string BaseRoute = "/api/wishlists";

    public static IEndpointRouteBuilder MapWishlistEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(BaseRoute, PostWishlist)
            .Produces<Wishlist>(StatusCodes.Status201Created);

        endpoints.MapGet($"{BaseRoute}/{{id:guid}}", GetWishlistById)
            .Produces<Wishlist>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .CacheOutput(p => p.Expire(TimeSpan.FromSeconds(10)));

        endpoints.MapPut($"{BaseRoute}/{{id:guid}}", PutWishlist)
            .Produces<Wishlist>();

        endpoints.MapDelete($"{BaseRoute}/{{id:guid}}", DeleteWishlist)
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return endpoints;
    }

    public static async Task<IResult> PostWishlist(Wishlist wishlist, IWishlistService service, CancellationToken cancellationToken)
    {
        var created = await service.CreateWishlist(wishlist, cancellationToken);

        return Results.Created($"{BaseRoute}/{created.Id}", created);
    }

    public static async Task<IResult> GetWishlistById(Guid id, bool includeGifts, IWishlistService service, CancellationToken cancellationToken)
    {
        var wishlist = await service.RetrieveWishlistById(id, includeGifts, cancellationToken);

        return wishlist is null ? Results.NotFound(id) : Results.Ok(wishlist);
    }

    public static async Task<IResult> PutWishlist(Guid id, Wishlist wishlist, IWishlistService service, CancellationToken cancellationToken)
    {
        var updatedWishlist = await service.UpdateWishlist(id, wishlist, cancellationToken);

        return Results.Ok(updatedWishlist);
    }

    public static async Task<IResult> DeleteWishlist(Guid id, IWishlistService service, CancellationToken cancellationToken)
    {
        var result = await service.DeleteWishlist(id, cancellationToken);

        return result ? Results.NoContent() : Results.NotFound(id);
    }
}
