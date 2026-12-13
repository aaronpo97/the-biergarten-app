using Biergarten.Api.Features.Beers.Commands.CreateBeerComment;
using FluentValidation.TestHelper;

namespace Biergarten.Api.Features.Tests.Beers.Commands;

public class CreateBeerCommentValidatorTests
{
    private readonly CreateBeerCommentValidator _validator = new();

    private static CreateBeerCommentCommand Command(string comment) =>
        new(Guid.NewGuid(), Guid.NewGuid(), comment);

    public static TheoryData<string> ValidComments =>
        ["a", new string('a', 250), $"  {new string('a', 250)}  "];

    [Theory]
    [MemberData(nameof(ValidComments))]
    public void Validate_ValidComment_HasNoValidationErrors(string comment)
    {
        _validator.TestValidate(Command(comment)).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void Validate_MissingText_HasErrorForComment(string? comment)
    {
        _validator
            .TestValidate(Command(comment!))
            .ShouldHaveValidationErrorFor(x => x.Comment)
            .WithErrorMessage("Comment is required.");
    }

    [Fact]
    public void Validate_CommentAboveMaxLength_HasErrorForComment()
    {
        _validator
            .TestValidate(Command(new string('a', 251)))
            .ShouldHaveValidationErrorFor(x => x.Comment)
            .WithErrorMessage("Comment cannot be longer than 250 characters.");
    }
}
