using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Yadino.Application.Common.Exceptions;
using Yadino.Application.Common.Interfaces;

namespace Yadino.Application.Features.Notes.GetNoteById;

internal sealed class GetNoteByIdQueryHandler(IYadinoDbContext dbContext)
    : IQueryHandler<GetNoteByIdQuery, NoteDetailDto>
{
    public async Task<NoteDetailDto> HandleAsync(GetNoteByIdQuery query, CancellationToken cancellationToken = default)
    {
        var note = await dbContext.Notes.AsNoTracking().Where(n => n.Id == query.Id).Select(n => new NoteDetailDto(
            Id: n.Id,
            Title: n.Title,
            Content: n.Content,
            Color: n.Color,
            IsPinned:n.IsPinned,
            IsArchived: n.IsArchived,
            CreatedAtUtc: n.CreatedAtUtc,
            UpdatedAtUtc: n.UpdatedAtUtc
            )).FirstOrDefaultAsync(cancellationToken);

        return note ?? throw new NotFoundException("Note", query.Id);
    }
}