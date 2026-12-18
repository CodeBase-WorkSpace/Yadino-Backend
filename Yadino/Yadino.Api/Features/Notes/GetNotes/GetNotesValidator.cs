namespace Yadino.Api.Features.Notes.GetNotes;

using FastEndpoints;
using FluentValidation;

public sealed class GetNotesValidator : Validator<GetNotesRequest>
{
    public GetNotesValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("PageSize must be between 1 and 100.");

        RuleFor(x => x.Search)
            .MaximumLength(100)
            .When(x => x.Search is not null)
            .WithMessage("Search term cannot exceed 100 characters.");
    }
}