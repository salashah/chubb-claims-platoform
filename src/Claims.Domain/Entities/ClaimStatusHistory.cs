using Claims.Domain.Enums;

namespace Claims.Domain.Entities
{
    public class ClaimStatusHistory
    {
        public Guid Id { get; private set; }
        public Guid ClaimId { get; private set; }
        public ClaimStatus? PreviousStatus { get; private set; }
        public ClaimStatus NewStatus { get; private set; }
        public Guid? ChangedByUserId { get; private set; }
        public string? Notes { get; private set; }
        public DateTime ChangedAtUtc { get; private set; }
        private ClaimStatusHistory() { }
        public ClaimStatusHistory(
            Guid claimId,
            ClaimStatus? previousStatus,
            ClaimStatus newStatus,
            Guid? changedByUserId,
            string? notes)
        {
            Id = Guid.NewGuid();
            ClaimId = claimId;
            PreviousStatus = previousStatus;
            NewStatus = newStatus;
            ChangedByUserId = changedByUserId;
            Notes = notes;
            ChangedAtUtc = DateTime.UtcNow;
        }
    }
}
