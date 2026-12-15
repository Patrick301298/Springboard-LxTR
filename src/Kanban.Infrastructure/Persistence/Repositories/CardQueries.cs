using Kanban.Application.Cards;
using Kanban.Domain.Boards;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence.Repositories;

internal static class CardQueries
{
    /// <summary>
    /// Dùng split query: assignee và label là hai tập độc lập, gộp vào một câu JOIN thì mỗi card sẽ lặp
    /// lại (số assignee × số label) dòng, kèm cả mô tả dài.
    /// </summary>
    public static IQueryable<CardDto> SelectDto(this IQueryable<Card> cards, KanbanDbContext db) =>
        cards.AsSplitQuery().Select(card => new CardDto(
            card.Id,
            card.ListId,
            card.Title,
            card.Description,
            card.Position,
            card.DueDate,
            card.Version,
            (from assignee in db.CardAssignees
             join user in db.Users on assignee.UserId equals user.Id
             where assignee.CardId == card.Id
             orderby user.DisplayName, user.Id
             select new AssigneeDto(user.Id, user.DisplayName)).ToList(),
            db.CardLabels
                .Where(x => x.CardId == card.Id)
                .OrderBy(x => x.LabelId)
                .Select(x => x.LabelId)
                .ToList()));
}
