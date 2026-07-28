using System.Text.RegularExpressions;

internal static class Validator
{
    // only letters or digits, range 4-15
    public static bool IsValidLog(string log) =>
       !string.IsNullOrWhiteSpace(log) && Regex.IsMatch(log, @"^[A-Za-z0-9]{4,15}$");


    // min 1 big let, range 4-10
    public static bool IsValidPass(string pass) =>
    !string.IsNullOrWhiteSpace(pass) && Regex.IsMatch(pass, @"^(?=.*[A-Z])[A-Za-z\d]{4,10}$");

    // max 100 years
    public static bool IsValidBirthday(DateTime date) =>
    date >= DateTime.Now.AddYears(-100) && date <= DateTime.Now.AddSeconds(1);
}