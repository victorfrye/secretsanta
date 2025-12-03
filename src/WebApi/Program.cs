using System.Net.Mime;
using System.Text.Json;

using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

using Scalar.AspNetCore;

using VictorFrye.SecretSanta.Core;
using VictorFrye.SecretSanta.Extensions.ServiceDefaults;
using VictorFrye.SecretSanta.WebApi;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddRedisOutputCache("cache");
builder.AddNpgsqlDbContext<SantaDbContext>("db");

// Add services to the container.
builder.Services.AddDbContext<SantaDbContext>();
builder.Services.AddScoped<ISantaRepository, SantaRepository>();
builder.Services.AddScoped<IParticipantService, ParticipantService>();
builder.Services.AddScoped<IWishlistService, WishlistService>();
builder.Services.AddScoped<IGiftService, GiftService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();

builder.Services.AddProblemDetails();

builder.Services.ConfigureHttpJsonOptions(static options =>
{
    options.SerializerOptions.ReadCommentHandling = JsonCommentHandling.Skip;
    options.SerializerOptions.AllowTrailingCommas = true;
});


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(openApiOptions =>
        {
            openApiOptions.AddDocumentTransformer(async (document, _, cancellationToken) => document.Info = new()
            {
                Title = "Secret Santa API",
                Version = "v1",
                Description = "API for managing Secret Santa participants and assignments"
            });

            openApiOptions.AddOperationTransformer(static async (operation, context, cancellationToken) =>
                {
                    var problemSchema = await context.GetOrCreateSchemaAsync(typeof(ProblemDetails), null, cancellationToken);
                    context.Document?.AddComponent(nameof(ProblemDetails), problemSchema);

                    operation.Responses ??= [];
                    operation.Responses.Add(StatusCodes.Status400BadRequest.ToString(), new OpenApiResponse
                    {
                        Description = "Bad Request",
                        Content = new Dictionary<string, OpenApiMediaType>
                        {
                            [MediaTypeNames.Application.ProblemJson] = new()
                            {
                                Schema = new OpenApiSchemaReference(nameof(ProblemDetails), context.Document)
                            }
                        }
                    });
                    operation.Responses.Add(StatusCodes.Status500InternalServerError.ToString(), new OpenApiResponse
                    {
                        Description = "Internal Server Error",
                        Content = new Dictionary<string, OpenApiMediaType>
                        {
                            [MediaTypeNames.Application.ProblemJson] = new()
                            {
                                Schema = new OpenApiSchemaReference(nameof(ProblemDetails), context.Document)
                            }
                        }
                    });
                });
        });

var app = builder.Build();

// Map endpoints
app.MapDefaultEndpoints();
app.MapParticipantEndpoints();
app.MapWishlistEndpoints();
app.MapGiftEndpoints();
app.MapAssignmentEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().CacheOutput(p => p.Expire(TimeSpan.FromDays(1)));
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

await app.RunAsync();
