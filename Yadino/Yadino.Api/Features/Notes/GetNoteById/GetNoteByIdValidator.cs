using FastEndpoints;
using FluentValidation;

namespace Yadino.Api.Features.Notes.GetNoteById;

public sealed class GetNoteByIdValidator:Validator<GetNoteByIdRequest>
{
    public GetNoteByIdValidator()
    {
        RuleFor(r => r.Id).NotEmpty().WithMessage("Note ID must be a valid non-empty GUID.");
    }
}