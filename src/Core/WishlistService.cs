using Microsoft.EntityFrameworkCore;

namespace VictorFrye.SecretSanta.Core;

public interface IWishlistService
{
    ValueTask<Wishlist> CreateWishlist(Wishlist wishlist, CancellationToken cancellationToken = default);
    ValueTask<Wishlist?> RetrieveWishlistById(Guid id, bool includeGifts = true, CancellationToken cancellationToken = default);
    ValueTask<IEnumerable<Wishlist>> RetrieveWishlistsByParticipantId(Guid participantId, bool includeGifts = true, CancellationToken cancellationToken = default);
    ValueTask<Wishlist?> UpdateWishlist(Guid id, Wishlist wishlist, CancellationToken cancellationToken = default);
    ValueTask<bool> DeleteWishlist(Guid id, CancellationToken cancellationToken = default);
}

public class WishlistService(ISantaRepository repository) : IWishlistService
{
    public async ValueTask<Wishlist> CreateWishlist(Wishlist wishlist, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        // Ensure gifts are empty by default
        var newWishlist = new Wishlist
        {
            Id = wishlist.Id == Guid.Empty ? Guid.CreateVersion7() : wishlist.Id,
            Name = wishlist.Name,
            Participant = wishlist.Participant,
            Gifts = []
        };

        var entry = repo.AddWishlist(newWishlist);
        await repo.SaveChanges(cancellationToken);

        return entry.Entity;
    }

    public async ValueTask<Wishlist?> RetrieveWishlistById(Guid id, bool includeGifts = true, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        var query = repo.GetWishlists();
        if (includeGifts)
        {
            query = query.Include(w => w.Gifts);
        }

        return await query.AsNoTracking()
                          .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }

    public async ValueTask<IEnumerable<Wishlist>> RetrieveWishlistsByParticipantId(Guid participantId, bool includeGifts = true, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        var query = repo.GetWishlists()
                        .Where(w => w.Participant != null && w.Participant.Id == participantId);

        if (includeGifts)
        {
            query = query.Include(w => w.Gifts);
        }

        return await query.AsNoTracking()
                          .ToHashSetAsync(cancellationToken);
    }

    public async ValueTask<Wishlist?> UpdateWishlist(Guid id, Wishlist wishlist, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        var existingWishlist = await repo.FindWishlist(id, cancellationToken);

        if (existingWishlist is null)
        {
            var newWishlist = new Wishlist
            {
                Id = id,
                Name = wishlist.Name,
                Participant = wishlist.Participant,
                Gifts = wishlist.Gifts
            };
            repo.AddWishlist(newWishlist);
            await repo.SaveChanges(cancellationToken);
            return newWishlist;
        }

        existingWishlist.Name = wishlist.Name;
        existingWishlist.Participant = wishlist.Participant;
        repo.UpdateWishlist(existingWishlist);
        await repo.SaveChanges(cancellationToken);

        await repo.LoadWishlistGifts(existingWishlist, cancellationToken);

        return existingWishlist;
    }

    public async ValueTask<bool> DeleteWishlist(Guid id, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        var wishlist = await repo.FindWishlist(id, cancellationToken);

        if (wishlist is null)
        {
            return false;
        }

        repo.RemoveWishlist(wishlist);
        await repo.SaveChanges(cancellationToken);

        return true;
    }
}
