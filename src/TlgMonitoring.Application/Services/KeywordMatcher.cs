using System.Text.RegularExpressions;
using TlgMonitoring.Application.Abstractions;
using TlgMonitoring.Application.Models;
using TlgMonitoring.Domain.Entities;

namespace TlgMonitoring.Application.Services;

public sealed class KeywordMatcher : IKeywordMatcher
{
    public IReadOnlyCollection<KeywordMatch> Match(string text, IEnumerable<KeywordRule> rules)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        var matches = new List<KeywordMatch>();

        foreach (var rule in rules.Where(rule => rule.IsEnabled && !string.IsNullOrWhiteSpace(rule.Keyword)))
        {
            if (IsMatch(text, rule))
            {
                matches.Add(new KeywordMatch(rule, rule.Keyword));
            }
        }

        return matches;
    }

    private static bool IsMatch(string text, KeywordRule rule)
    {
        var comparison = rule.CaseSensitive
            ? StringComparison.Ordinal
            : StringComparison.OrdinalIgnoreCase;

        if (!rule.WholeWord)
        {
            return text.Contains(rule.Keyword, comparison);
        }

        var options = rule.CaseSensitive
            ? RegexOptions.CultureInvariant
            : RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;

        var pattern = $@"\b{Regex.Escape(rule.Keyword)}\b";
        return Regex.IsMatch(text, pattern, options, TimeSpan.FromMilliseconds(100));
    }
}
