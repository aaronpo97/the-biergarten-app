namespace Biergarten.Pipeline.Domain.Models.Cities;

/// <summary>An IEEE citation for a source that curated city data comes from: a dataset, a web page or a pinned Wikipedia revision.</summary>
/// <param name="Publisher">The publisher, or for a Wikipedia revision the site name of its language edition.</param>
/// <param name="Url">The source URL; for a Wikipedia revision, the <c>oldid</c> permalink of <paramref name="Revision" />.</param>
/// <param name="Accessed">The date the source was read.</param>
/// <param name="Ieee">The rendered IEEE reference.</param>
/// <param name="Revision">The pinned revision when the source is a Wikipedia article; <see langword="null" /> otherwise.</param>
public sealed record Citation(
    string Title,
    string Publisher,
    string Url,
    DateOnly Accessed,
    string Ieee,
    WikipediaRevision? Revision = null
);

/// <summary>One exact Wikipedia revision, so the fetched text matches the text the citation names.</summary>
/// <param name="Language">Wikipedia language edition, for example <c>en</c> or <c>zh-yue</c>; selects the API host.</param>
/// <param name="RevisionId">The revision ID, the <c>oldid</c> of the permalink.</param>
public sealed record WikipediaRevision(string Language, long RevisionId);
