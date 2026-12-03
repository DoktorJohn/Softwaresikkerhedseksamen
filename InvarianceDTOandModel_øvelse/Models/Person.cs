using System.Text.RegularExpressions;

namespace ValidateTheNameModelBinding.Models
{
    public class Person
    {
        private FirstName firstName;
        private LastName lastName;

        public string GetFirstName()
        {
            return firstName.GetValue();
        }

        public string GetLastName()
        {
            return lastName.GetValue();
        }

        public Person(FirstName firstName, LastName lastName)
        {
            this.firstName = firstName; 
            this.lastName = lastName;
        }

        private void isFirstNameValid(string name)
        {
            if (name.Length > 20 || name.Length < 3) throw new Exception("Navn skal være mellem 3 og 20 tegn");

            var regexPattern = @"^[a-zA-Z]+$";
            var result = Regex.IsMatch(name, regexPattern);

            if (!result) throw new Exception("Navn må kun være bostaver");
        }
        private void isLastNameValid(string name)
        {
            if (name.Length > 20 || name.Length < 3) throw new Exception("Navn skal være mellem 3 og 20 tegn");

            var regexPattern = @"^[a-zA-Z]+$";
            var result = Regex.IsMatch(name, regexPattern);

            if (!result) throw new Exception("Navn må kun være bostaver");
        }
    }
}
