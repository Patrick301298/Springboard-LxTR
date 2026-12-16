using System.Text.Json;

namespace Kanban.Application.Activities;

/// <param name="Payload">Một trong các record kế thừa <see cref="ActivityDetails"/>, tùy theo Type.</param>
public sealed record ActivityDto(
    long Id, Guid ActorId, string ActorName, string Type, JsonElement Payload, DateTimeOffset CreatedAt);

/// <param name="Items">Mới nhất đứng đầu.</param>
public sealed record ActivityPageDto(IReadOnlyList<ActivityDto> Items, bool HasMore);
