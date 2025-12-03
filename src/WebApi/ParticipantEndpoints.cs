using VictorFrye.SecretSanta.Core;

namespace VictorFrye.SecretSanta.WebApi;

public static class ParticipantEndpoints
{
    internal const string BaseRoute = "/api/participants";

    public static IEndpointRouteBuilder MapParticipantEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(BaseRoute, PostParticipant)
            .Produces<Participant>(StatusCodes.Status201Created);

        endpoints.MapGet(BaseRoute, GetParticipants)
            .Produces<IEnumerable<Participant>>()
            .CacheOutput(p => p.Expire(TimeSpan.FromSeconds(10)));

        endpoints.MapGet($"{BaseRoute}/{{id:guid}}", GetParticipantById)
            .Produces<Participant>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .CacheOutput(p => p.Expire(TimeSpan.FromSeconds(10)));

        endpoints.MapGet($"{BaseRoute}/{{id:guid}}/wishlists", GetParticipantWishlists)
            .Produces<IEnumerable<Wishlist>>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .CacheOutput(p => p.Expire(TimeSpan.FromSeconds(10)));

        endpoints.MapGet($"{BaseRoute}/{{id:guid}}/assignments", GetParticipantAssignments)
            .Produces<Participant>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .CacheOutput(p => p.Expire(TimeSpan.FromSeconds(10)));

        endpoints.MapPut($"{BaseRoute}/{{id:guid}}", PutParticipant)
            .Produces<Participant>();

        endpoints.MapDelete($"{BaseRoute}/{{id:guid}}", DeleteParticipant)
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return endpoints;
    }

    public static async Task<IResult> PostParticipant(Participant participant, IParticipantService service, CancellationToken cancellationToken)
    {
        var created = await service.CreateParticipant(participant, cancellationToken);

        return Results.Created($"{BaseRoute}/{created.Id}", created);
    }

    public static async Task<IResult> GetParticipants(IParticipantService service, CancellationToken cancellationToken)
    {
        var participants = await service.RetrieveParticipants(cancellationToken: cancellationToken);

        return Results.Ok(participants);
    }

    public static async Task<IResult> GetParticipantById(Guid id, IParticipantService service, CancellationToken cancellationToken)
    {
        var participant = await service.RetrieveParticipantById(id, cancellationToken: cancellationToken);

        return participant is null ? Results.NotFound(id) : Results.Ok(participant);
    }

    public static async Task<IResult> GetParticipantWishlists(Guid id, IWishlistService wishlistService, IParticipantService participantService, CancellationToken cancellationToken)
    {
        var participant = await participantService.RetrieveParticipantById(id, cancellationToken: cancellationToken);
        if (participant is null)
        {
            return Results.NotFound(id);
        }

        var wishlists = await wishlistService.RetrieveWishlistsByParticipantId(id, cancellationToken: cancellationToken);

        return Results.Ok(wishlists);
    }

    public static async Task<IResult> GetParticipantAssignments(Guid id, IParticipantService service, CancellationToken cancellationToken)
    {
        var participant = await service.RetrieveParticipantById(id, includeAssignments: true, cancellationToken: cancellationToken);

        if (participant is null)
        {
            return Results.NotFound(id);
        }

        return Results.Ok(participant);
    }

    public static async Task<IResult> PutParticipant(Guid id, Participant participant, IParticipantService service, CancellationToken cancellationToken)
    {
        var updatedParticipant = await service.UpdateParticipant(id, participant, cancellationToken);

        return Results.Ok(updatedParticipant);
    }

    public static async Task<IResult> DeleteParticipant(Guid id, IParticipantService service, CancellationToken cancellationToken)
    {
        var result = await service.DeleteParticipant(id, cancellationToken);

        return result ? Results.NoContent() : Results.NotFound(id);
    }
}
