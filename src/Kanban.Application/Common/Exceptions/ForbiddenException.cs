namespace Kanban.Application.Common.Exceptions;

/// <summary>Đã xác thực nhưng không đủ quyền. Api trả về 403.</summary>
public sealed class ForbiddenException(string message) : Exception(message);
