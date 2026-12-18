using Yadino.Domain.Enums.Notes;

namespace Yadino.Application.Features.Notes.GetNotes;

public sealed record GetNotesQuery(
    int Page,
    int PageSize,
    string? Search,
    bool? IsPinned,
    bool? IsArchived);

public sealed record NoteListItemDto(
    Guid Id,
    string Title,
    string? Content,
    NoteColor? Color,
    bool IsPinned,
    bool IsArchived,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);