using System.Security.Claims;
using Spika.Application.Common.Exceptions;

namespace Spika.Api.Common;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (id == null || !Guid.TryParse(id, out var userId))
        {
            throw new AuthenticationException("Oturum geçersiz. Lütfen tekrar giriş yapın.");
        }

        return userId;
    }

    public static Guid? GetUserIdOrNull(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(id, out var userId) ? userId : null;
    }
}
