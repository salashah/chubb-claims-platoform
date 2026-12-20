using Claims.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Domain.Entities
{
    public class Claim
    {
        public Guid Id { get; private set; }
        public string ClaimNumber { get; private set; } = string.Empty;
        public Guid ClaimantId { get; private set; }
        public Claimant Claimant { get; private set; } = null!;
        public string PolicyNumber { get; private set; } = string.Empty;
        public ClaimType ClaimType { get; private set; }
        public string Description { get; private set; } = string.Empty;
        public DateTime IncidentDate { get; private set; }
        public decimal EstimatedAmount { get; private set; }
        public string CurrencyCode { get; private set; } = string.Empty;
        public decimal? ApprovedAmount { get; private set; }
        public ClaimStatus Status { get; private set; }
        public Guid? AssignedOfficerId { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }
        public DateTime UpdatedAtUtc { get; private set; }
        public ICollection<ClaimStatusHistory> StatusHistory { get; private set; } = new List<ClaimStatusHistory>();
        private Claim() { }
        public static Claim Create(
            string claimNumber,
            Guid claimantId,
            string policyNumber,
            ClaimType claimType,
            string description,
            DateTime incidentDate,
            decimal estimatedAmount,
            string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(claimNumber))
                throw new ArgumentException("Claim number is required.");

            if (claimantId == Guid.Empty)
                throw new ArgumentException("Claimant is required.");

            if (string.IsNullOrWhiteSpace(policyNumber))
                throw new ArgumentException("Policy number is required.");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description is required.");

            if (incidentDate > DateTime.UtcNow)
                throw new ArgumentException(
                    "Incident date cannot be in the future.");

            if (estimatedAmount <= 0)
                throw new ArgumentException(
                    "Estimated amount must be greater than zero.");

            if (string.IsNullOrWhiteSpace(currencyCode) ||
                currencyCode.Trim().Length != 3)
                throw new ArgumentException(
                    "Currency must be a three-character code.");

            if (!Enum.IsDefined(claimType))
                throw new ArgumentException("Invalid claim type.");

            var claim = new Claim
            {
                Id = Guid.NewGuid(),
                ClaimNumber = claimNumber.Trim(),
                ClaimantId = claimantId,
                PolicyNumber = policyNumber.Trim(),
                ClaimType = claimType,
                Description = description.Trim(),
                IncidentDate = incidentDate,
                EstimatedAmount = estimatedAmount,
                CurrencyCode = currencyCode.Trim().ToUpperInvariant(),
                Status = ClaimStatus.Submitted,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            };

            claim.AddHistory(
                null,
                ClaimStatus.Submitted,
                claimantId,
                "Claim submitted");

            return claim;
        }
        public void AssignTo(Guid officerId)
        {
            if (officerId == Guid.Empty)
                throw new ArgumentException("Officer ID is required.");

            if (Status != ClaimStatus.Submitted)
                throw new InvalidOperationException("Only submitted claims can be assigned.");

            AssignedOfficerId = officerId;

            ChangeStatus(
                ClaimStatus.UnderReview,
                officerId,
                "Claim assigned to officer");
        }

        public void RequestInformation(
            Guid officerId,
            string notes)
        {
            if (string.IsNullOrWhiteSpace(notes))
                throw new ArgumentException(
                    "Information request details are required.");

            EnsureAssignedOfficer(officerId);

            ChangeStatus(
                ClaimStatus.AwaitingInformation,
                officerId,
                notes);
        }

        public void ProvideInformation(
            Guid claimantId,
            string notes)
        {
            if (claimantId != ClaimantId)
                throw new InvalidOperationException(
                    "Only the claimant can provide information.");

            if (Status != ClaimStatus.AwaitingInformation)
                throw new InvalidOperationException(
                    "Claim is not awaiting information.");

            if (string.IsNullOrWhiteSpace(notes))
                throw new ArgumentException(
                    "Additional information is required.");

            ChangeStatus(
                ClaimStatus.UnderReview,
                claimantId,
                "Additional information provided: " + notes);
        }
        public void Approve(
            Guid officerId,
            decimal approvedAmount,
            string notes)
        {
            EnsureAssignedOfficer(officerId);

            if (Status != ClaimStatus.UnderReview)
                throw new InvalidOperationException(
                    "Only claims under review can be approved.");

            if (approvedAmount <= 0 ||
                approvedAmount > EstimatedAmount)
                throw new ArgumentException(
                    "Approved amount must be positive and cannot exceed estimated amount.");

            if (string.IsNullOrWhiteSpace(notes))
                throw new ArgumentException(
                    "Approval notes are required.");

            ApprovedAmount = approvedAmount;

            ChangeStatus(
                ClaimStatus.Approved,
                officerId,
                notes);
        }
        public void Reject(Guid officerId, string reason)
        {
            EnsureAssignedOfficer(officerId);

            if (Status != ClaimStatus.UnderReview)
                throw new InvalidOperationException(
                    "Only claims under review can be rejected.");

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException(
                    "Rejection reason is required.");

            ChangeStatus(
                ClaimStatus.Rejected,
                officerId,
                reason);
        }
        public void Settle(Guid officerId, string notes)
        {
            EnsureAssignedOfficer(officerId);

            if (ApprovedAmount is null || ApprovedAmount <= 0)
                throw new InvalidOperationException(
                    "An approved amount is required before settlement.");

            if (string.IsNullOrWhiteSpace(notes))
                throw new ArgumentException(
                    "Settlement notes are required.");

            ChangeStatus(
                ClaimStatus.Settled,
                officerId,
                notes);
        }
        private void EnsureAssignedOfficer(Guid officerId)
        {
            if (AssignedOfficerId != officerId)
                throw new InvalidOperationException(
                    "Only the assigned officer can perform this action.");
        }
        private void ChangeStatus(
            ClaimStatus newStatus,
            Guid changedByUserId,
            string? notes)
        {
            var previousStatus = Status;

            Status = newStatus;
            UpdatedAtUtc = DateTime.UtcNow;

            AddHistory(
                previousStatus,
                newStatus,
                changedByUserId,
                notes);
        }


    private void AddHistory(
        ClaimStatus? previousStatus,
        ClaimStatus newStatus,
        Guid? changedByUserId,
        string? notes)
        {
            var history = new ClaimStatusHistory(
                Id,
                previousStatus,
                newStatus,
                changedByUserId,
                notes);

            StatusHistory.Add(history);
        }
    }
}