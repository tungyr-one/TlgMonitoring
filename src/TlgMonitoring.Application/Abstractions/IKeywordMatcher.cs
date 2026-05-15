using TlgMonitoring.Application.Models;
using TlgMonitoring.Domain.Entities;

namespace TlgMonitoring.Application.Abstractions;

public interface IKeywordMatcher
{
    IReadOnlyCollection<KeywordMatch> Match(string text, IEnumerable<KeywordRule> rules);
}
