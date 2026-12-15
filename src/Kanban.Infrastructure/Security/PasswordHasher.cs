using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Kanban.Infrastructure.Security;

/// <summary>PBKDF2-HMAC-SHA512 của ASP.NET Core Identity. Salt và số vòng lặp nằm sẵn trong chuỗi hash.</summary>
internal sealed class PasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<User> _inner =
        new(Options.Create(new PasswordHasherOptions { IterationCount = 210_000 }));

    // Implementation mặc định không dùng tới tham số user.
    public string Hash(string password) => _inner.HashPassword(null!, password);
}
