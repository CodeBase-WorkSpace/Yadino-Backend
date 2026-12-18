namespace Yadino.Api.Features.Notes.GetNotes;

public sealed class GetNotesRequest
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? Search { get; init; }
    public bool? IsPinned { get; init; }
    public bool? IsArchived { get; init; }
}