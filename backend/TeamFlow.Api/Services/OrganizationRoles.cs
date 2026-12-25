using Microsoft.EntityFrameworkCore;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;

namespace TeamFlow.Api.Services;

// Org rolü her istekte OrganizationMembers tablosundan okunur (JWT'den değil: rol org'a göre değişir
// ve değişince hemen geçerli olmalı). Faz 3'teki policy handler'ları da bunu kullanır.
public static class OrganizationRoles
{
    // Kullanıcının org'daki rolü; üye değilse (ya da org yoksa) null.
    public static async Task<OrganizationRole?> GetOrganizationRoleAsync(
        this AppDbContext db, Guid organizationId, Guid userId, CancellationToken cancellationToken = default)
    {
        var member = await db.OrganizationMembers
            .AsNoTracking()
            .Where(m => m.OrganizationId == organizationId && m.UserId == userId)
            .Select(m => new { m.Role })
            .FirstOrDefaultAsync(cancellationToken);

        return member?.Role;
    }
}
