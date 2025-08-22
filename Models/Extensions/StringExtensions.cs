using Microsoft.AspNetCore.Html;

namespace WebBlogMVC.Models.Extensions
{
    public class StringExtensions
    {
        public IHtmlContent Truncate(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text))
                return new HtmlString(text ?? "");

            if (text.Length <= maxLength)
                return new HtmlString(text);

            string truncated = text.Substring(0, maxLength);
            return new HtmlString($"{truncated}<span class=\"text-secondary fw-bold\"> Читать далее…</span>");
        }
    }
}
