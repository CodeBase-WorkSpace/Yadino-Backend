namespace Yadino.Api.Features.Notes.GetNoteById;

public sealed record GetNoteByIdResponse(
    Guid Id,
    string Title,
    string? Content,
    string Color,
    bool IsPinned,
    bool IsArchived,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);