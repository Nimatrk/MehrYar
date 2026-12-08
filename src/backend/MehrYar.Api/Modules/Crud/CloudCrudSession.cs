using System.Buffers.Binary;
using System.Data;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MehrYar.Api.Modules.Organization.Endpoints;
using MehrYar.Api.Modules.Phase1Data;
using Microsoft.EntityFrameworkCore;

namespace MehrYar.Api.Modules.Crud;

// Deliberately single-operator CRUD edition. No claim of multi-user authorization.
internal static class CloudCrudSession
{
    private const string SessionClaim = "mehryar:session";
    private const string CredentialClaim = "mehryar:credential";
    private const string Issuer = "mehryar-local-bootstrap"; // reserved existing system actor
    private const string Subject = "bootstrap-admin";
    internal static Uri ValidateOrigin(string? input)
    {
        if (!Uri.TryCreate(input, UriKind.Absolute, out var uri) || uri.Scheme != "https" ||
            !uri.IsDefaultPort || uri.AbsolutePath != "/" || uri.Query.Length != 0 || uri.Fragment.Length != 0 || uri.UserInfo.Length != 0)
            throw new InvalidOperationException("Cloud:Origin must be the exact HTTPS application origin.");
        return uri;
    }
    internal static void ValidateSecrets(string hash, string? bankingKey)
    {
        // ASP.NET Identity V3: marker, network-order PRF, iteration count, salt length, salt, subkey.
        try {
            var bytes = Convert.FromBase64String(hash);
            if (bytes.Length != 61 || bytes[0] != 1 || BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(1,4)) != 2 ||
                BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(5,4)) != 600000 || BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(9,4)) != 16 ||
                Convert.FromBase64String(bankingKey ?? "").Length != 32)
                throw new FormatException();
        } catch (FormatException) { throw new InvalidOperationException("Generate the cloud operator hash and banking key with scripts/create-cloud-secrets.py."); }
    }
    private static string Fingerprint(string hash) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(hash)));
    internal static async Task<bool> CreateAsync(Phase1DbContext db, ClaimsIdentity identity, string hash, CancellationToken ct)
    {
        await OrganizationEndpoints.WriteGate.WaitAsync(ct);
        try {
            await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable,ct);
            var account = await db.Set<IdentityAccounts>().SingleOrDefaultAsync(x => x.Issuer == Issuer && x.Subject == Subject, ct);
            if (account is null) {
                var person = new PeoplePersons { FullName = "مدیر سامانه", IsActive = true };
                db.Add(person);
                account = new IdentityAccounts { PersonId = person.Id, Issuer = Issuer, Subject = Subject, Status = "active" };
                db.Add(account);
            }
            if (account.Status != "active" || account.RevokedAt != null) return false;
            var now = DateTimeOffset.UtcNow;
            var token = RandomNumberGenerator.GetBytes(32);
            var session = new IdentitySessions { AccountId = account.Id, SessionDigest = SHA256.HashData(token), ExpiresAt = now.AddMinutes(30), CreatedAtUtc = now };
            db.Add(session);
            account.LastLoginAt = now;
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            identity.AddClaim(new Claim(SessionClaim, Convert.ToHexString(token)));
            identity.AddClaim(new Claim(CredentialClaim, Fingerprint(hash)));
            return true;
        } finally { OrganizationEndpoints.WriteGate.Release(); }
    }
    private static byte[]? Digest(ClaimsPrincipal? user)
    {
        var text = user?.FindFirstValue(SessionClaim);
        if (text is null || text.Length != 64) return null;
        try { return SHA256.HashData(Convert.FromHexString(text)); } catch (FormatException) { return null; }
    }
    internal static async Task<bool> IsValidAsync(Phase1DbContext db, ClaimsPrincipal? user, string hash, CancellationToken ct)
    {
        var digest = Digest(user);
        if (digest is null || user?.FindFirstValue(CredentialClaim) != Fingerprint(hash)) return false;
        var now = DateTimeOffset.UtcNow;
        return await db.Set<IdentitySessions>().AsNoTracking().AnyAsync(s => s.SessionDigest == digest && s.RevokedAt == null && s.ExpiresAt > now &&
            db.Set<IdentityAccounts>().Any(a => a.Id == s.AccountId && a.Issuer == Issuer && a.Subject == Subject && a.Status == "active" && a.RevokedAt == null), ct);
    }
    internal static async Task RevokeAsync(Phase1DbContext db, ClaimsPrincipal user, CancellationToken ct)
    {
        var digest = Digest(user); if (digest is null) return;
        var session = await db.Set<IdentitySessions>().SingleOrDefaultAsync(s => s.SessionDigest == digest,ct);
        if (session is not null && session.RevokedAt is null) { session.RevokedAt = DateTimeOffset.UtcNow; await db.SaveChangesAsync(ct); }
    }
}
