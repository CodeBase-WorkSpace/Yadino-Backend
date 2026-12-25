using System.Runtime.CompilerServices;
using FastEndpoints;
using Yadino.Application.Common.Interfaces;
using Yadino.Application.Features.Notes.GetNoteById;

namespace Yadino.Api.Features.Notes.GetNoteById;

public sealed class GetNoteByIdEndpoint(IQueryHandler<GetNoteByIdQuery, NoteDetailDto> handler)
    : Endpoint<GetNoteByIdRequest, GetNoteByIdResponse>
{
    public override void Configure()
    {
        Get("{id}");
        Group<NotesGroup>();
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get a note by ID";
            s.Description = "Retrieves the full details of a single note by its unique identifier.";
            s.Responses[200] = "Note retrieved successfully.";
            s.Responses[400] = "The provided note ID is not a valid non-empty GUID.";
            s.Responses[404] = "No note was found with the specified ID.";
        });
    }

    public override async Task HandleAsync(GetNoteByIdRequest req, CancellationToken ct)
    {
        var result = await handler.HandleAsync(new GetNoteByIdQuery(req.Id), ct);
        var response = new GetNoteByIdResponse(
            Id: result.Id,
            Title: result.Title,
            Content: result.Content,
            Color: result.Color.ToString(),
            IsPinned: result.IsPinned,
            IsArchived: result.IsArchived,
            CreatedAtUtc: result.CreatedAtUtc,
            UpdatedAtUtc: result.UpdatedAtUtc
        );

        await Send.OkAsync(response, ct);
    }
}