using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Chubb.ClaimTracker.Business.Rules
{
    public static class CustomerContactRules
    {
        public static bool IsValidEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            email = email.Trim();

            return MailAddress.TryCreate(
                email, out var address)
                && address.Address == email;
        }

        public static bool IsValidPhoneNumber(
            string? phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return false;
            }

            return Regex.IsMatch(
                phoneNumber.Trim(),
                @"^\+[1-9][0-9]{1,14}$");
        }
    }
}