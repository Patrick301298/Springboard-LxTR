namespace Kanban.Application.Common.Exceptions;

/// <summary>Không xác thực được người gọi. Api trả về 401.</summary>
public sealed class UnauthorizedException(string message) : Exception(message);
