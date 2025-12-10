namespace eNiwarn.Models.Comman
{
    public class CommonStaticMethod
    {
        public static string MaskEmail(string email)
        {
            int atIndex = email.IndexOf('@');
            string username = email.Substring(0, atIndex);
            string domain = email.Substring(atIndex);

            // Mask characters in username except the first two and in domain except the first three
            string maskedUsername = MaskCharacters(username, 2);
            string maskedDomain = MaskCharacters(domain, 3);

            return maskedUsername + maskedDomain;
        }

        public static string MaskMobileNumber(string mobileNumber)
        {
            // Mask characters in the middle except the first two and last two
            string firstTwo = mobileNumber.Substring(0, 2);
            string lastTwo = mobileNumber.Substring(mobileNumber.Length - 2);
            string middle = MaskCharacters(mobileNumber.Substring(2, mobileNumber.Length - 4), 0);

            return firstTwo + middle + lastTwo;
        }

        private static string MaskCharacters(string input, int keepFirst)
        {
            if (input.Length <= keepFirst)
            {
                return input;
            }
            else
            {
                string firstPart = input.Substring(0, keepFirst);
                string maskedPart = new string('*', input.Length - keepFirst);
                return firstPart + maskedPart;
            }
        }
    }
}
