namespace Biergarten.Pipeline.Domain.Models.Cities;

/// <summary>An IEEE citation for a source of curated city data.</summary>
/// <remarks>The source is a dataset, a web page or one Wikipedia revision.</remarks>
/// <param name="Publisher">
///     The publisher. For a Wikipedia revision, this is the site name of the language edition.
/// </param>
/// <param name="Url">
///     The source URL. For a Wikipedia revision, this is the <c>oldid</c> permalink of
///     <paramref name="Revision" />.
/// </param>
/// <param name="Accessed">The date the source was read.</param>
/// <param name="Ieee">The rendered IEEE reference.</param>
/// <param name="Revision">
///     The exact revision of a Wikipedia article, or <see langword="null" /> for other sources.
/// </param>
public sealed record Citation(
    string Title,
    string Publisher,
    string Url,
    DateOnly Accessed,
    string Ieee,
    WikipediaRevision? Revision = null
);

/// <summary>
///     One exact Wikipedia revision, so that the text from the API is the text that the citation
///     names.
/// </summary>
/// <param name="Language">
///     The Wikipedia language edition, for example <c>en</c> or <c>zh-yue</c>. The value selects
///     the API host.
/// </param>
/// <param name="RevisionId">The revision ID, which is the <c>oldid</c> of the permalink.</param>
public sealed record WikipediaRevision(string Language, long RevisionId);
