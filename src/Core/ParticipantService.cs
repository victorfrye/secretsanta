using Microsoft.EntityFrameworkCore;

namespace VictorFrye.SecretSanta.Core;

public interface IParticipantService
{
    ValueTask<Participant> CreateParticipant(Participant participant, CancellationToken cancellationToken = default);
    ValueTask<IEnumerable<Participant>> RetrieveParticipants(bool includeWishlists = false, bool includeGifts = false, bool includeAssignments = false, CancellationToken cancellationToken = default);
    ValueTask<Participant?> RetrieveParticipantById(Guid id, bool includeWishlists = false, bool includeGifts = false, bool includeAssignments = false, CancellationToken cancellationToken = default);
    ValueTask<Participant?> UpdateParticipant(Guid id, Participant participant, CancellationToken cancellationToken = default);
    ValueTask<bool> DeleteParticipant(Guid id, CancellationToken cancellationToken = default);
}

public class ParticipantService(ISantaRepository repository) : IParticipantService
{
    public async ValueTask<Participant> CreateParticipant(Participant participant, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        var newParticipant = new Participant
        {
            Id = participant.Id == Guid.Empty ? Guid.CreateVersion7() : participant.Id,
            Name = participant.Name,
            Email = participant.Email,
            Wishlists = [],
            ToAssignments = [],
            FromAssignments = []
        };

        var entry = repo.AddParticipant(newParticipant);
        await repo.SaveChanges(cancellationToken);

        return entry.Entity;
    }

    public async ValueTask<IEnumerable<Participant>> RetrieveParticipants(bool includeWishlists = false, bool includeGifts = false, bool includeAssignments = false, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        var query = repo.GetParticipants();

        if (includeWishlists && !includeGifts)
        {
            query = query.Include(p => p.Wishlists);
        }

        if (includeGifts)
        {
            query = query.Include(p => p.Wishlists).ThenInclude(w => w.Gifts);
        }

        if (includeAssignments)
        {
            query = query.Include(p => p.ToAssignments)
                         .Include(p => p.FromAssignments);
        }

        return await query.AsNoTracking()
                         .ToHashSetAsync(cancellationToken);
    }

    public async ValueTask<Participant?> RetrieveParticipantById(Guid id, bool includeWishlists = false, bool includeGifts = false, bool includeAssignments = false, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        var query = repo.GetParticipants();

        if (includeWishlists && !includeGifts)
        {
            query = query.Include(p => p.Wishlists);
        }

        if (includeGifts)
        {
            query = query.Include(p => p.Wishlists).ThenInclude(w => w.Gifts);
        }

        if (includeAssignments)
        {
            query = query.Include(p => p.ToAssignments);
        }

        return await query.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async ValueTask<Participant?> UpdateParticipant(Guid id, Participant participant, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        var existingParticipant = await repo.FindParticipant(id, cancellationToken);

        if (existingParticipant is null)
        {
            var newParticipant = new Participant
            {
                Id = id,
                Name = participant.Name,
                Email = participant.Email,
                Wishlists = [],
                ToAssignments = [],
                FromAssignments = []
            };
            repo.AddParticipant(newParticipant);
            await repo.SaveChanges(cancellationToken);
            return newParticipant;
        }

        existingParticipant.Name = participant.Name;
        existingParticipant.Email = participant.Email;
        repo.UpdateParticipant(existingParticipant);
        await repo.SaveChanges(cancellationToken);

        return existingParticipant;
    }

    public async ValueTask<bool> DeleteParticipant(Guid id, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        var participant = await repo.FindParticipant(id, cancellationToken);

        if (participant is null)
        {
            return false;
        }

        repo.RemoveParticipant(participant);
        await repo.SaveChanges(cancellationToken);

        return true;
    }
}
