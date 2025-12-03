using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace VictorFrye.SecretSanta.Core;

public interface ISantaRepository : IAsyncDisposable
{
    // Participant operations
    IQueryable<Participant> GetParticipants();
    ValueTask<Participant?> FindParticipant(Guid id, CancellationToken cancellationToken = default);
    EntityEntry<Participant> AddParticipant(Participant participant);
    EntityEntry<Participant> UpdateParticipant(Participant participant);
    EntityEntry<Participant> RemoveParticipant(Participant participant);
    ValueTask LoadParticipantWishlists(Participant participant, CancellationToken cancellationToken = default);
    ValueTask LoadParticipantAssignments(Participant participant, CancellationToken cancellationToken = default);

    // Wishlist operations
    IQueryable<Wishlist> GetWishlists();
    ValueTask<Wishlist?> FindWishlist(Guid id, CancellationToken cancellationToken = default);
    EntityEntry<Wishlist> AddWishlist(Wishlist wishlist);
    EntityEntry<Wishlist> UpdateWishlist(Wishlist wishlist);
    EntityEntry<Wishlist> RemoveWishlist(Wishlist wishlist);
    ValueTask LoadWishlistGifts(Wishlist wishlist, CancellationToken cancellationToken = default);

    // Gift operations
    IQueryable<Gift> GetGifts();
    ValueTask<Gift?> FindGift(Guid id, CancellationToken cancellationToken = default);
    EntityEntry<Gift> AddGift(Gift gift);
    EntityEntry<Gift> UpdateGift(Gift gift);
    EntityEntry<Gift> RemoveGift(Gift gift);

    // Assignment operations
    IQueryable<Assignment> GetAssignments();
    ValueTask<Assignment?> FindAssignment(Guid id, CancellationToken cancellationToken = default);
    EntityEntry<Assignment> AddAssignment(Assignment assignment);
    EntityEntry<Assignment> UpdateAssignment(Assignment assignment);
    EntityEntry<Assignment> RemoveAssignment(Assignment assignment);

    // Save operations
    Task<int> SaveChanges(CancellationToken cancellationToken = default);
}

public class SantaRepository(SantaDbContext context) : ISantaRepository
{
    // Participant operations
    public IQueryable<Participant> GetParticipants()
    {
        return context.Participants.AsQueryable();
    }

    public async ValueTask<Participant?> FindParticipant(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Participants.FindAsync([id], cancellationToken);
    }

    public EntityEntry<Participant> AddParticipant(Participant participant)
    {
        return context.Participants.Add(participant);
    }

    public EntityEntry<Participant> UpdateParticipant(Participant participant)
    {
        return context.Participants.Update(participant);
    }

    public EntityEntry<Participant> RemoveParticipant(Participant participant)
    {
        return context.Participants.Remove(participant);
    }

    public async ValueTask LoadParticipantWishlists(Participant participant, CancellationToken cancellationToken = default)
    {
        await context.Entry(participant).Collection(p => p.Wishlists).LoadAsync(cancellationToken);
    }

    public async ValueTask LoadParticipantAssignments(Participant participant, CancellationToken cancellationToken = default)
    {
        var entry = context.Entry(participant);

        await Task.WhenAll(
            entry.Collection(p => p.ToAssignments).LoadAsync(cancellationToken),
            entry.Collection(p => p.FromAssignments).LoadAsync(cancellationToken)
        );
    }

    // Wishlist operations
    public IQueryable<Wishlist> GetWishlists()
    {
        return context.Wishlists.AsQueryable();
    }

    public async ValueTask<Wishlist?> FindWishlist(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Wishlists.FindAsync([id], cancellationToken);
    }

    public EntityEntry<Wishlist> AddWishlist(Wishlist wishlist)
    {
        return context.Wishlists.Add(wishlist);
    }

    public EntityEntry<Wishlist> UpdateWishlist(Wishlist wishlist)
    {
        return context.Wishlists.Update(wishlist);
    }

    public EntityEntry<Wishlist> RemoveWishlist(Wishlist wishlist)
    {
        return context.Wishlists.Remove(wishlist);
    }

    public async ValueTask LoadWishlistGifts(Wishlist wishlist, CancellationToken cancellationToken = default)
    {
        await context.Entry(wishlist).Collection(w => w.Gifts).LoadAsync(cancellationToken);
    }

    // Gift operations
    public IQueryable<Gift> GetGifts()
    {
        return context.Gifts.AsQueryable();
    }

    public async ValueTask<Gift?> FindGift(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Gifts.FindAsync([id], cancellationToken);
    }

    public EntityEntry<Gift> AddGift(Gift gift)
    {
        return context.Gifts.Add(gift);
    }

    public EntityEntry<Gift> UpdateGift(Gift gift)
    {
        return context.Gifts.Update(gift);
    }

    public EntityEntry<Gift> RemoveGift(Gift gift)
    {
        return context.Gifts.Remove(gift);
    }

    // Assignment operations
    public IQueryable<Assignment> GetAssignments()
    {
        return context.Assignments.AsQueryable();
    }

    public async ValueTask<Assignment?> FindAssignment(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Assignments.FindAsync([id], cancellationToken);
    }

    public EntityEntry<Assignment> AddAssignment(Assignment assignment)
    {
        return context.Assignments.Add(assignment);
    }

    public EntityEntry<Assignment> UpdateAssignment(Assignment assignment)
    {
        return context.Assignments.Update(assignment);
    }

    public EntityEntry<Assignment> RemoveAssignment(Assignment assignment)
    {
        return context.Assignments.Remove(assignment);
    }

    // Save operations
    public async Task<int> SaveChanges(CancellationToken cancellationToken = default)
    {
        return await context.SaveChangesAsync(cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (context.ChangeTracker.HasChanges())
        {
            await SaveChanges();
        }

        await context.DisposeAsync();

        GC.SuppressFinalize(this);
    }
}
