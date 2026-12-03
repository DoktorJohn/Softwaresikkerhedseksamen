using System;
using System.Text.RegularExpressions;

namespace WebGoatCore.Domain.Primitives
{
    public class Username
    {
        public int MinimumLength = 3;
        public int MaximumLength = 64;

        private Regex Regex = new(@"^[a-zA-Z0-9._@+\-]+$");

        public Username(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Username is required.", nameof(value));
            }

            if (value.Length < MinimumLength || value.Length > MaximumLength)
            {
                throw new ArgumentException(
                    $"Username must be between {MinimumLength} and {MaximumLength} characters.",
                    nameof(value));
            }

            if (!Regex.IsMatch(value))
            {
                throw new ArgumentException("Username contains invalid characters.", nameof(value));
            }

            Value = value;
        }

        public string Value { get; }

        public override string ToString() => Value;
    }
}
