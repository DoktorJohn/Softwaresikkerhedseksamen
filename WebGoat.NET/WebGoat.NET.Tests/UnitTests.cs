using System.ComponentModel.DataAnnotations;
using WebGoatCore.Domain.Primitives;
using WebGoatCore.ViewModels;
using Xunit;

namespace WebGoat.NET.Tests;

public class UnitTests
{
    [Fact]
    public void ValidUsernameCanBeCreated()
    {
        // Arrange
        var value = "test.Username";

        // Act
        var username = new Username(value);

        // Assert
        Assert.Equal(value, username.Value);
    }

    [Fact]
    public void EmptyUsernameThrowsArgumentException()
    {
        // Arrange
        var value = "";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Username(value));
    }

    [Fact]
    public void UsernameWithInvalidLengthThrowsArgumentException()
    {
        // Arrange
        var tooShort = "ab";
        var tooLong = new string('a', 65);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Username(tooShort));
        Assert.Throws<ArgumentException>(() => new Username(tooLong));
    }

    [Fact]
    public void UsernameWithInvalidCharactersThrowsArgumentException()
    {
        // Arrange
        var value = "test'user";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Username(value));
    }

    [Fact]
    public void ValidNewPasswordCanBeCreated()
    {
        // Arrange
        var value = "password123";

        // Act
        var password = new NewPassword(value);

        // Assert
        Assert.Equal(value, password.Value);
    }

    [Fact]
    public void EmptyNewPasswordThrowsArgumentException()
    {
        // Arrange
        var value = "";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new NewPassword(value));
    }

    [Fact]
    public void NewPasswordWithInvalidLengthThrowsArgumentException()
    {
        // Arrange
        var tooShort = "short";
        var tooLong = new string('a', 129);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new NewPassword(tooShort));
        Assert.Throws<ArgumentException>(() => new NewPassword(tooLong));
    }

    [Fact]
    public void InvalidLoginViewModelFailsValidation()
    {
        // Arrange
        var model = new LoginViewModel
        {
            Username = "a",
            Password = ""
        };

        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(model, context, results, true);

        // Assert
        Assert.False(isValid);
    }

    [Fact]
    public void RegisterViewModelWithInvalidEmailFailsValidation()
    {
        // Arrange
        var model = new RegisterViewModel
        {
            Username = "test.user",
            Email = "invalid-email",
            CompanyName = "Test Company",
            Password = "password123",
            ConfirmedPassword = "password123"
        };
        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(model, context, results, true);

        // Assert
        Assert.False(isValid);
    }

    [Fact]
    public void RegisterViewModelWithDifferentPasswordsFailsValidation()
    {
        // Arrange
        var model = new RegisterViewModel
        {
            Username = "test.user",
            Email = "test@example.com",
            CompanyName = "Test Company",
            Password = "password123",
            ConfirmedPassword = "different123"
        };
        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(model, context, results, true);

        // Assert
        Assert.False(isValid);
    }
}
