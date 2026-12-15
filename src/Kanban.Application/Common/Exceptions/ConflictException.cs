namespace Kanban.Application.Common.Exceptions;

/// <summary>Yêu cầu hợp lệ nhưng xung đột với trạng thái hiện tại. Api trả về 409.</summary>
public sealed class ConflictException(string message) : Exception(message);
