using System.Text.RegularExpressions;
using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;

namespace Biergarten.Api.Features.Tests.Architecture;

/// <summary>
///     Makes sure that <c>apps/api</c> creates only exceptions from
///     <c>Biergarten.Api.Domain.Exceptions</c>.
/// </summary>
/// <remarks>NetArchTest does not find <c>throw</c>, so these tests read the source files.</remarks>
public partial class ExceptionBoundaryTests
{
    /// <summary>The names of the domain types without their namespace.</summary>
    /// <remarks>
    ///     <c>ValidationException</c> is also the name of the FluentValidation type, which
    ///     <c>GlobalExceptionFilter</c> maps.
    /// </remarks>
    private static readonly HashSet<string> Allowed = typeof(NotFoundException)
        .Assembly.GetTypes()
        .Where(type => type.Namespace == typeof(NotFoundException).Namespace)
        .Select(type => type.Name)
        .ToHashSet();

    [Fact]
    public void ApiSource_CreatesOnlyDomainExceptions()
    {
        string source = FindSourceDirectory();
        string[] files = Directory
            .EnumerateFiles(source, "*.cs", SearchOption.AllDirectories)
            .Where(file =>
                !Path.GetRelativePath(source, file)
                    .Split(Path.DirectorySeparatorChar)
                    .Any(part => part is "bin" or "obj")
            )
            .ToArray();
        files.Should().NotBeEmpty("an empty file set would pass without checking anything");

        List<string> violations = files
            .SelectMany(file =>
                Violations(File.ReadAllText(file))
                    .Select(match => $"{Path.GetRelativePath(source, file)}: {match}")
            )
            .ToList();

        violations.Should().BeEmpty("failures use Biergarten.Api.Domain.Exceptions types");
    }

    [Theory]
    [InlineData("throw new InvalidOperationException(\"x\");")]
    [InlineData("throw new System.ArgumentException(\"x\");")]
    [InlineData("ArgumentOutOfRangeException.ThrowIfNegative(days);")]
    [InlineData("ObjectDisposedException.ThrowIf(disposed, this);")]
    [InlineData("throw new(\"x\");")]
    public void Scan_FlagsForeignException(string code) =>
        Violations(code).Should().ContainSingle();

    [Theory]
    [InlineData("throw new NotFoundException(\"x\");")]
    [InlineData("throw new ValidationException(failures);")]
    [InlineData("throw domainException;")]
    [InlineData("catch (InvalidOperationException ex) { throw; }")]
    public void Scan_AcceptsDomainExceptionsAndRethrows(string code) =>
        Violations(code).Should().BeEmpty();

    private static IEnumerable<string> Violations(string code) =>
        ExceptionCreation()
            .Matches(code)
            .Where(match => !Allowed.Contains(match.Groups["type"].Value))
            .Select(match => match.Value);

    private static string FindSourceDirectory()
    {
        for (
            DirectoryInfo? directory = new(AppContext.BaseDirectory);
            directory is not null;
            directory = directory.Parent
        )
        {
            string candidate = Path.Combine(directory.FullName, "apps", "api", "src");
            if (Directory.Exists(candidate))
                return candidate;
        }

        throw new DirectoryNotFoundException(
            $"apps/api/src was not found above '{AppContext.BaseDirectory}'."
        );
    }

    [GeneratedRegex(
        @"\bnew\s+(?:\w+\.)*(?<type>\w*Exception)\s*[({]"
            + @"|\b(?<type>\w*Exception)\.ThrowIf\w*\s*\("
            + @"|\bthrow\s+new\s*\("
    )]
    private static partial Regex ExceptionCreation();
}
