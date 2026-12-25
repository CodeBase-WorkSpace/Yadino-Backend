using Yadino.Domain.Enums.Notes;

namespace Yadino.Application.Features.Notes.GetNoteById;

public sealed record GetNoteByIdQuery(Guid Id);

public sealed record NoteDetailDto(
    Guid Id,
    string Title,
    string? Content,
    NoteColor Color,
    bool IsPinned,
    bool IsArchived,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);