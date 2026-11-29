using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>Turns the Parsoid HTML of a Wikipedia revision into plain prose text.</summary>
public static partial class WikipediaHtml
{
    /// <summary>
    ///     Keeps the text of each top-level <c>&lt;p&gt;</c> element and drops reference markers,
    ///     inline styles and all other markup, so infoboxes, tables and navigation boxes are left out.
    /// </summary>
    /// <returns>Paragraphs separated by blank lines; empty when the HTML has no paragraph text.</returns>
    public static string ToPlainText(string html)
    {
        // Infoboxes and data tables can hold <p> cells; remove tables innermost-first since they nest.
        string previous;
        do
        {
            previous = html;
            html = InnermostTablePattern().Replace(html, string.Empty);
        } while (html.Length != previous.Length);

        StringBuilder text = new();
        foreach (Match paragraph in ParagraphPattern().Matches(html))
        {
            string inner = ReferencePattern().Replace(paragraph.Groups["body"].Value, string.Empty);
            inner = StylePattern().Replace(inner, string.Empty);
            inner = TagPattern().Replace(inner, string.Empty);
            inner = WhitespacePattern().Replace(WebUtility.HtmlDecode(inner), " ").Trim();
            if (inner.Length == 0)
                continue;
            if (text.Length > 0)
                text.Append("\n\n");
            text.Append(inner);
        }
        return text.ToString();
    }

    [GeneratedRegex(
        @"<table\b[^>]*>(?:(?!<table\b).)*?</table>",
        RegexOptions.Singleline | RegexOptions.IgnoreCase
    )]
    private static partial Regex InnermostTablePattern();

    [GeneratedRegex(
        @"<p\b[^>]*>(?<body>.*?)</p>",
        RegexOptions.Singleline | RegexOptions.IgnoreCase
    )]
    private static partial Regex ParagraphPattern();

    [GeneratedRegex(
        @"<sup\b[^>]*class=""[^""]*\b(?:reference|noprint)\b[^""]*""[^>]*>.*?</sup>",
        RegexOptions.Singleline | RegexOptions.IgnoreCase
    )]
    private static partial Regex ReferencePattern();

    [GeneratedRegex(
        @"<style\b[^>]*>.*?</style>",
        RegexOptions.Singleline | RegexOptions.IgnoreCase
    )]
    private static partial Regex StylePattern();

    [GeneratedRegex(@"<[^>]+>")]
    private static partial Regex TagPattern();

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespacePattern();
}
