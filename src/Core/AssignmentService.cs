using Microsoft.EntityFrameworkCore;

namespace VictorFrye.SecretSanta.Core;

public interface IAssignmentService
{
    ValueTask<IEnumerable<Assignment>> GetAssignments(CancellationToken cancellationToken = default);
    ValueTask<bool> CreateAssignments(CancellationToken cancellationToken = default);
    ValueTask ClearAssignments(CancellationToken cancellationToken = default);
}

public class AssignmentService(ISantaRepository repository) : IAssignmentService
{
    public async ValueTask<IEnumerable<Assignment>> GetAssignments(CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        return await repo.GetAssignments()
                         .Include(a => a.Sender)
                         .Include(a => a.Recipient)
                         .AsNoTracking()
                         .ToHashSetAsync(cancellationToken);
    }

    public async ValueTask<bool> CreateAssignments(CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        // Check if assignments already exist
        var existingAssignments = await repo.GetAssignments().AnyAsync(cancellationToken);
        if (existingAssignments)
        {
            return false; // Conflict - assignments already exist
        }

        // Get all participants
        var participants = await repo.GetParticipants()
                                      .AsNoTracking()
                                      .ToListAsync(cancellationToken);

        if (participants.Count < 2)
        {
            throw new InvalidOperationException("At least 2 participants are required to generate assignments.");
        }

        // Generate random assignments with no reuse
        var senders = new List<Participant>(participants);
        var recipients = new List<Participant>(participants);

        // Shuffle recipients
        ShuffleList(recipients);

        // Ensure no participant gives to themselves
        while (HasSelfAssignment(senders, recipients))
        {
            ShuffleList(recipients);
        }

        // Create assignments
        for (int i = 0; i < senders.Count; i++)
        {
            var assignment = new Assignment
            {
                Id = Guid.CreateVersion7(),
                Sender = senders[i],
                Recipient = recipients[i]
            };
            repo.AddAssignment(assignment);
        }

        await repo.SaveChanges(cancellationToken);
        return true; // Created successfully
    }

    public async ValueTask ClearAssignments(CancellationToken cancellationToken = default)
    {
        await using var repo = repository;

        var assignments = await repo.GetAssignments().ToListAsync(cancellationToken);

        foreach (var assignment in assignments)
        {
            repo.RemoveAssignment(assignment);
        }

        await repo.SaveChanges(cancellationToken);
    }

    private static void ShuffleList<T>(List<T> list)
    {
        var random = new Random();
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = random.Next(i + 1);
            (list[i], list[randomIndex]) = (list[randomIndex], list[i]);
        }
    }

    private static bool HasSelfAssignment(List<Participant> senders, List<Participant> recipients)
    {
        for (int i = 0; i < senders.Count; i++)
        {
            if (senders[i].Id == recipients[i].Id)
            {
                return true;
            }
        }
        return false;
    }
}
