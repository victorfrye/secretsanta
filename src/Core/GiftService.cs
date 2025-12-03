using Microsoft.EntityFrameworkCore;

namespace VictorFrye.SecretSanta.Core;

public interface IGiftService
{
    ValueTask<Gift?> CreateGift(Guid wishlistId, Gift gift, CancellationToken cancellationToken = default);
    ValueTask<IEnumerable<Gift>> RetrieveGiftsByWishlistId(Guid wishlistId, CancellationToken cancellationToken = default);
    ValueTask<Gift?> RetrieveGiftById(Guid wishlistId, Guid id, CancellationToken cancellationToken = default);
    ValueTask<Gift?> UpdateGift(Guid wishlistId, Guid id, Gift gift, CancellationToken cancellationToken = default);
    ValueTask<bool?> DeleteGift(Guid wishlistId, Guid id, CancellationToken cancellationToken = default);
}

public class GiftService(ISantaRepository repository) : IGiftService
{
    public async ValueTask<Gift?> CreateGift(Guid wishlistId, Gift gift, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        var wishlist = await repo.FindWishlist(wishlistId, cancellationToken);
        if (wishlist is null)
        {
            return null;
        }

        var newGift = new Gift
        {
            Id = gift.Id == Guid.Empty ? Guid.CreateVersion7() : gift.Id,
            Name = gift.Name,
            Wishlist = wishlist
        };

        var entry = repo.AddGift(newGift);
        await repo.SaveChanges(cancellationToken);

        return entry.Entity;
    }

    public async ValueTask<IEnumerable<Gift>> RetrieveGiftsByWishlistId(Guid wishlistId, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        return await repo.GetGifts()
                         .Where(g => g.Wishlist != null && g.Wishlist.Id == wishlistId)
                         .AsNoTracking()
                         .ToHashSetAsync(cancellationToken);
    }

    public async ValueTask<Gift?> RetrieveGiftById(Guid wishlistId, Guid id, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        return await repo.GetGifts()
                         .Where(g => g.Id == id && g.Wishlist != null && g.Wishlist.Id == wishlistId)
                         .AsNoTracking()
                         .FirstOrDefaultAsync(cancellationToken);
    }

    public async ValueTask<Gift?> UpdateGift(Guid wishlistId, Guid id, Gift gift, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        var wishlist = await repo.FindWishlist(wishlistId, cancellationToken);
        if (wishlist is null)
        {
            return null;
        }

        var existingGift = await repo.GetGifts()
                                     .Where(g => g.Id == id && g.Wishlist != null && g.Wishlist.Id == wishlistId)
                                     .FirstOrDefaultAsync(cancellationToken);

        if (existingGift is null)
        {
            var newGift = new Gift
            {
                Id = id,
                Name = gift.Name,
                Wishlist = wishlist
            };
            repo.AddGift(newGift);
            await repo.SaveChanges(cancellationToken);
            return newGift;
        }

        existingGift.Name = gift.Name;
        repo.UpdateGift(existingGift);
        await repo.SaveChanges(cancellationToken);

        return existingGift;
    }

    public async ValueTask<bool?> DeleteGift(Guid wishlistId, Guid id, CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        var gift = await repo.GetGifts()
                             .Where(g => g.Id == id && g.Wishlist != null && g.Wishlist.Id == wishlistId)
                             .FirstOrDefaultAsync(cancellationToken);

        if (gift is null)
        {
            // Check if wishlist exists to differentiate 404 reasons
            var wishlist = await repo.FindWishlist(wishlistId, cancellationToken);
            if (wishlist is null)
            {
                return null; // Wishlist not found
            }
            return false; // Gift not found on this wishlist
        }

        repo.RemoveGift(gift);
        await repo.SaveChanges(cancellationToken);

        return true;
    }
}
