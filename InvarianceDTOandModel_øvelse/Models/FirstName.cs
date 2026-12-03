using System.Text.RegularExpressions;

public class FirstName
{
    private string firstName;

    public FirstName(string firstName)
    {
        Validate(firstName);
        this.firstName = firstName;
    }

    public void Validate(string firstName)
    {
        IsFirstNameBetweenTwoAndTwentyLetters(firstName);
        IsFirstNameOnlyLetters(firstName);
    }

    public void IsFirstNameBetweenTwoAndTwentyLetters(string firstName)
    {
        if (firstName.Length < 2 || firstName.Length > 20)
        {
            throw new ArgumentException("Firstname cannot be less than 2 or bigger than 20");
        }
    }

    public void IsFirstNameOnlyLetters(string firstName)
    {
        if (!Regex.IsMatch(firstName, "^[a-zA-Z]+$"))
        {
            throw new ArgumentException("FirstName can only be letters");
        }
    }

    public string GetValue() 
    {
        return firstName;
    }
}

