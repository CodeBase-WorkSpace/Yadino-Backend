using Microsoft.EntityFrameworkCore;
using Yadino.Application.Common.Interfaces;
using Yadino.Application.Common.Models;

namespace Yadino.Application.Features.Notes.GetNotes;

internal sealed class GetNotesQueryHandler(IYadinoDbContext dbContext)
    : IQueryHandler<GetNotesQuery, PagedResult<NoteListItemDto>>
{
    public async Task<PagedResult<NoteListItemDto>> HandleAsync(GetNotesQuery query,
        CancellationToken cancellationToken = default)
    {
        var notesQuery = dbContext.Notes.AsNoTracking();

        if (query.IsPinned.HasValue)
        {
            notesQuery = notesQuery.Where(n => n.IsPinned == query.IsPinned.Value);
        }

        if (query.IsArchived.HasValue)
        {
            notesQuery = notesQuery.Where(n => n.IsArchived == query.IsArchived.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            notesQuery = notesQuery.Where(n =>
                n.Title.ToLower().Contains(term) || (n.Content != null && n.Content.ToLower().Contains(term)));
        }

        var totalCount = await notesQuery.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return PagedResult<NoteListItemDto>.Empty(query.Page, query.PageSize);
        }

        var items = await notesQuery.OrderByDescending(n => n.IsPinned)
            .ThenByDescending(n => n.UpdatedAtUtc).ThenByDescending(n => n.Id)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .Select(n => new NoteListItemDto(
                n.Id,
                n.Title,
                n.Content,
                n.Color,
                n.IsPinned,
                n.IsArchived,
                n.CreatedAtUtc,
                n.UpdatedAtUtc
            )).ToListAsync<NoteListItemDto>(cancellationToken);

        return new PagedResult<NoteListItemDto>(items, query.Page, query.PageSize, totalCount);
    }
}