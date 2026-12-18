using FastEndpoints;
using Yadino.Application.Common.Interfaces;
using Yadino.Application.Common.Models;
using Yadino.Application.Features.Notes.GetNotes;

namespace Yadino.Api.Features.Notes.GetNotes;

public class GetNotesEndpoint(IQueryHandler<GetNotesQuery, PagedResult<NoteListItemDto>> handler)
    : Endpoint<GetNotesRequest, GetNotesResponse>
{
    public override void Configure()
    {
        Get("");
        Group<NotesGroup>();
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get a paginated list of notes";
            s.Description =
                "Returns notes ordered with pinned items first, supporting pagination, search, and status filters.";
            s.Responses[200] = "Paginated list of notes retrieved successfully.";
            s.Responses[400] = "One or more query parameters are invalid.";
        });
    }

    public override async Task HandleAsync(GetNotesRequest req, CancellationToken ct)
    {
        var query = new GetNotesQuery(
            req.Page,
            req.PageSize,
            req.Search,
            req.IsPinned,
            req.IsArchived
        );

        var result = await handler.HandleAsync(query, ct);
        var response = new GetNotesResponse(
            Items: result.Items
                .Select(n => new NoteListItemResponse(
                    n.Id,
                    n.Title,
                    n.Content,
                    n.Color.ToString(),
                    n.IsPinned,
                    n.IsArchived,
                    n.CreatedAtUtc,
                    n.UpdatedAtUtc))
                .ToList(),
            Page: result.Page,
            PageSize: result.PageSize,
            TotalCount: result.TotalCount,
            TotalPages: result.TotalPages,
            HasPreviousPage: result.HasPreviousPage,
            HasNextPage: result.HasNextPage);

        await Send.OkAsync(response, ct);
        
    }
}