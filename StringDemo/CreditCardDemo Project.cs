using System;
using System.Text.RegularExpressions;

namespace MaskSensitiveData
{
    class Program
    {
        static void Main(string[] args)
        {
            // Test inputs
            string input1 = "My credit card number is 1234-5678-9012-3456";
            string input2 = "My social security number is 123-45-6789";
            string input3 = "My credit card number is 1234-5678-9012-3456 and my social security number is 123-45-6789";

            // Test the masking methods
            Console.WriteLine(MaskData(input1));
            Console.WriteLine(MaskData(input2));
            Console.WriteLine(MaskData(input3));
        }

        // Method to mask all credit card numbers in the input string.
        // Only last 4 digits are preserved. Format assumed: XXXX-XXXX-XXXX-XXXX
        public static string MaskCreditCard(string input)
        {
            return Regex.Replace(input, @"\b(\d{4})-(\d{4})-(\d{4})-(\d{4})\b", match =>
            {
                // Keep the last 4 digits, replace the rest with "XXXX"
                return $"XXXX-XXXX-XXXX-{match.Groups[4].Value}";
            });
        }

        // Method to mask all social security numbers in the input string.
        // Only the middle 2 digits are preserved. Format assumed: XXX-XX-XXXX
        public static string MaskSocialSecurity(string input)
        {
            return Regex.Replace(input, @"\b(\d{3})-(\d{2})-(\d{4})\b", match =>
            {
                // Keep only the middle two digits
                return $"XXX-{match.Groups[2].Value}-XXXX";
            });
        }

        // Method to mask both credit card and social security numbers
        public static string MaskData(string input)
        {
            // First mask credit card numbers
            string maskedCreditCard = MaskCreditCard(input);

            // Then mask social security numbers in the already masked string
            string maskedSSN = MaskSocialSecurity(maskedCreditCard);

            return maskedSSN;
        }
    }
}

