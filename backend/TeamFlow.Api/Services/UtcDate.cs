namespace TeamFlow.Api.Services;

// Gelen tarihleri UTC'ye çevirir. Npgsql timestamptz kolonuna sadece Kind = Utc yazar.
// "2026-12-30T10:00:00Z" → Utc (dokunulmaz), "+03:00" ofsetli → Local (UTC'ye çevrilir),
// ofsetsiz "2026-12-30T10:00:00" → Unspecified: API sözleşmesi gereği UTC kabul edilir.
public static class UtcDate
{
    public static DateTime ToUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };

    public static DateTime? ToUtc(DateTime? value) => value is null ? null : ToUtc(value.Value);
}
