namespace Yadino.Api.Features.Notes.GetNotes;

public sealed record GetNotesResponse(
    IReadOnlyList<NoteListItemResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    bool HasPreviousPage,
    bool HasNextPage);

public sealed record NoteListItemResponse(
    Guid Id,
    string Title,
    string? Content,
    string? Color,
    bool IsPinned,
    bool IsArchived,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);