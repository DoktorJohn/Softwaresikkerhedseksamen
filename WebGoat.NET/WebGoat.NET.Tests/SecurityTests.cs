using System.ComponentModel.DataAnnotations;
using WebGoatCore.Domain.Primitives;
using WebGoatCore.ViewModels;
using Xunit;

namespace WebGoat.NET.Tests;

public class SecurityTests
{
    [Fact]
    public void ValidUsernameCanBeCreated()
    {
        var username = new Username("test.user");

        Assert.Equal("test.user", username.Value);
    }

    [Fact]
    public void EmptyUsernameThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Username(""));
    }

    [Fact]
    public void UsernameWithInvalidLengthThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Username("ab"));
        Assert.Throws<ArgumentException>(() => new Username(new string('a', 65)));
    }

    [Fact]
    public void UsernameWithInvalidCharactersThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Username("test'user"));
    }

    [Fact]
    public void ValidNewPasswordCanBeCreated()
    {
        var password = new NewPassword("password123");

        Assert.Equal("password123", password.Value);
    }

    [Fact]
    public void EmptyNewPasswordThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new NewPassword(""));
    }

    [Fact]
    public void NewPasswordWithInvalidLengthThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new NewPassword("short"));
        Assert.Throws<ArgumentException>(() => new NewPassword(new string('a', 129)));
    }

    [Fact]
    public void InvalidLoginViewModelFailsValidation()
    {
        var model = new LoginViewModel
        {
            Username = "a",
            Password = ""
        };

        Assert.False(IsValid(model));
    }

    [Fact]
    public void RegisterViewModelWithInvalidEmailFailsValidation()
    {
        var model = ValidRegisterViewModel();
        model.Email = "invalid-email";

        Assert.False(IsValid(model));
    }

    [Fact]
    public void RegisterViewModelWithDifferentPasswordsFailsValidation()
    {
        var model = ValidRegisterViewModel();
        model.ConfirmedPassword = "different123";

        Assert.False(IsValid(model));
    }

    private static bool IsValid(object model)
    {
        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();

        return Validator.TryValidateObject(model, context, results, true);
    }

    private static RegisterViewModel ValidRegisterViewModel()
    {
        return new RegisterViewModel
        {
            Username = "test.user",
            Email = "test@example.com",
            CompanyName = "Test Company",
            Password = "password123",
            ConfirmedPassword = "password123"
        };
    }
}
