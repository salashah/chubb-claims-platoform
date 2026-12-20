using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Domain.Entities
{
    public class Claimant
    {
        public Guid Id { get; private set; }
        public string FullName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string MarketCode { get; private set; } = string.Empty;
        private Claimant() { }
        public Claimant(
            string fullName,
            string email,
            string marketCode)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Name is required.");

            if (string.IsNullOrWhiteSpace(email) ||
                !email.Contains('@'))
                throw new ArgumentException("Valid email is required.");

            if (string.IsNullOrWhiteSpace(marketCode) ||
                marketCode.Length != 2)
                throw new ArgumentException(
                    "Market code must contain two characters.");

            Id = Guid.NewGuid();
            FullName = fullName.Trim();
            Email = email.Trim().ToLowerInvariant();
            MarketCode = marketCode.Trim().ToUpperInvariant();
        }
    }
}
