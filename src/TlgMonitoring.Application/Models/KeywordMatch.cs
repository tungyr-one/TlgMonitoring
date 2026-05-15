using TlgMonitoring.Domain.Entities;

namespace TlgMonitoring.Application.Models;

public sealed record KeywordMatch(KeywordRule Rule, string MatchedKeyword);
