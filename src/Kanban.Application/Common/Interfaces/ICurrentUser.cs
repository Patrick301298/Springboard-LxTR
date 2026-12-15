namespace Kanban.Application.Common.Interfaces;

/// <summary>User của request hiện tại, lấy từ access token.</summary>
public interface ICurrentUser
{
    Guid Id { get; }
}
