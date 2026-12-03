using System.Text.RegularExpressions;

public class LastName
{
    private string lastName;

    public LastName(string lastName)
    {
        IsLastNameBetweenTwoAndTwentyLetters(lastName);
        IsLastNameOnlyLetters(lastName);
        this.lastName = lastName;
    }

    public void Validate(string lastName)
    {
        IsLastNameBetweenTwoAndTwentyLetters(lastName);
        IsLastNameOnlyLetters(lastName);
    }
    public void IsLastNameBetweenTwoAndTwentyLetters(string lastName)
    {
        if (lastName.Length < 2 || lastName.Length > 20)
        {
            throw new ArgumentException("lastName cannot be less than 2 or bigger than 20");
        }
    }

    public void IsLastNameOnlyLetters(string lastName)
    {
        if (!Regex.IsMatch(lastName, "^[a-zA-Z]+$"))
        {
            throw new ArgumentException("lastName can only be letters");
        }
    }

    public string GetValue() 
    {
        return lastName;
    }
}