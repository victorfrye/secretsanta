using Microsoft.Extensions.DependencyInjection;

namespace VictorFrye.SecretSanta.Core;

public static class ResourceServicesExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddResourceServices() =>
             services.AddScoped<ISantaRepository, SantaRepository>()
                     .AddScoped<IParticipantService, ParticipantService>()
                     .AddScoped<IWishlistService, WishlistService>()
                     .AddScoped<IGiftService, GiftService>()
                     .AddScoped<IAssignmentService, AssignmentService>();
    }
}
