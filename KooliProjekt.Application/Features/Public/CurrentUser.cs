using KooliProjekt.Application.Infrastructure;

namespace KooliProjekt.Application.Features.Public;

internal static class CurrentUser
{
    public static int? GetId(IUserProvider userProvider) => userProvider.UserId();
}
