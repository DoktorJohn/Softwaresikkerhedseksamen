using System;

namespace WebGoatCore.Domain.Primitives
{
    public class NewPassword
    {
        public int MinimumLength = 8;
        public int MaximumLength = 128;

        public NewPassword(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Password is required.", nameof(value));
            }

            if (value.Length < MinimumLength || value.Length > MaximumLength)
            {
                throw new ArgumentException(
                    $"Password must be between {MinimumLength} and {MaximumLength} characters.",
                    nameof(value));
            }

            Value = value;
        }

        public string Value { get; }

        public override string ToString() => Value;
    }
}
