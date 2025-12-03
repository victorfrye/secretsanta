using VictorFrye.SecretSanta.Core;

namespace VictorFrye.SecretSanta.WebApi;

public static class AssignmentEndpoints
{
    internal const string BaseRoute = "/api/assignments";

    public static IEndpointRouteBuilder MapAssignmentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(BaseRoute, PostAssignments)
            .Produces(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status409Conflict);

        endpoints.MapGet(BaseRoute, GetAssignments)
            .Produces<IEnumerable<Assignment>>()
            .CacheOutput(p => p.Expire(TimeSpan.FromSeconds(10)));

        endpoints.MapDelete(BaseRoute, DeleteAssignments)
            .Produces(StatusCodes.Status204NoContent);

        return endpoints;
    }

    public static async Task<IResult> PostAssignments(IAssignmentService service, CancellationToken cancellationToken)
    {
        try
        {
            var created = await service.CreateAssignments(cancellationToken);

            if (!created)
            {
                return Results.Conflict("Assignments already exist. Clear them first before generating new ones.");
            }

            return Results.Created(BaseRoute, null);
        }
        catch (InvalidOperationException ex)
        {
            return Results.BadRequest(ex.Message);
        }
    }

    public static async Task<IResult> GetAssignments(IAssignmentService service, CancellationToken cancellationToken)
    {
        var assignments = await service.GetAssignments(cancellationToken);

        return Results.Ok(assignments);
    }

    public static async Task<IResult> DeleteAssignments(IAssignmentService service, CancellationToken cancellationToken)
    {
        await service.ClearAssignments(cancellationToken);

        return Results.NoContent();
    }
}
