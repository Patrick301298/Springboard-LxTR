namespace Kanban.Application.Common.Exceptions;

/// <summary>Không tìm thấy, hoặc người gọi không được phép biết là có tồn tại. Api trả về 404.</summary>
public sealed class NotFoundException(string message) : Exception(message);
