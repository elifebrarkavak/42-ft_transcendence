using Microsoft.EntityFrameworkCore;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;

namespace TeamFlow.Api.Services;

// Kullanıcıyı siler ve org'larını sahipsiz bırakmaz (admin silme; ileride GDPR hesap silme de kullanır):
// - Tek üyesi olduğu org'lar onunla birlikte silinir.
// - Tek ADMIN'i olduğu ama başka üyesi olan org'da biri ADMIN'e terfi eder:
//   en eski MANAGER, MANAGER yoksa en eski MEMBER (JoinedAt; eşitlikte UserId).
// Hepsi tek SaveChangesAsync: EF bunu tek transaction'da yazar, yarım kalan silme olmaz.
// Bilinen sınır: aynı org'da eşzamanlı rol değişikliği / silme ile yarış (satır kilidi yok).
public class UserDeletionService
{
    private readonly AppDbContext _db;

    public UserDeletionService(AppDbContext db)
    {
        _db = db;
    }

    // Kullanıcı yoksa false.
    public async Task<bool> DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
            return false;

        // Kullanıcının üye olduğu org'lar, tüm üyeleriyle.
        var organizations = await _db.Organizations
            .Include(o => o.Members)
            .Where(o => o.Members.Any(m => m.UserId == userId))
            .ToListAsync(cancellationToken);

        foreach (var organization in organizations)
        {
            var others = organization.Members.Where(m => m.UserId != userId).ToList();

            if (others.Count == 0)
            {
                _db.Organizations.Remove(organization);
                continue;
            }

            var leavingIsAdmin = organization.Members
                .Any(m => m.UserId == userId && m.Role == OrganizationRole.ADMIN);
            var otherAdminExists = others.Any(m => m.Role == OrganizationRole.ADMIN);

            if (leavingIsAdmin && !otherAdminExists)
                PickSuccessor(others).Role = OrganizationRole.ADMIN;
        }

        // Üyelik, arkadaşlık ve avatar satırları FK cascade ile; Organization.OwnerId SetNull ile.
        _db.Users.Remove(user);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static OrganizationMember PickSuccessor(List<OrganizationMember> others)
    {
        var managers = others.Where(m => m.Role == OrganizationRole.MANAGER).ToList();
        var candidates = managers.Count > 0 ? managers : others;

        return candidates
            .OrderBy(m => m.JoinedAt)
            .ThenBy(m => m.UserId)
            .First();
    }
}
