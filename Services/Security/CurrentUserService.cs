using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Api.Data;

namespace SupportDesk.Api.Services.Security;

public class CurrentUserService
{
    private readonly SupportDeskDbContext _context;

    public CurrentUserService(SupportDeskDbContext context)
    {
        _context = context;
    }

    public async Task<CurrentUser?> GetAsync(
        ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var userIdClaim = principal
            .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out int userId)
            || userId <= 0)
        {
            return null;
        }

        var user = await _context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new CurrentUser(
                u.Id,
                u.CompanyId,
                u.Role))
            .SingleOrDefaultAsync();

        var tokenRole = principal
            .FindFirst(ClaimTypes.Role)?.Value;

        if (user == null ||
            user.CompanyId <= 0 ||
            user.Role != tokenRole)
        {
            return null;
        }

        return user;
    }
}