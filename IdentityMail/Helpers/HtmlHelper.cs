namespace IdentityMail.Helpers
{
    public static class HtmlHelper
    {
        public static string StripHtml(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            return System.Text.RegularExpressions.Regex.Replace(input, "<.*?>", " ").Trim();
        }
    }
}