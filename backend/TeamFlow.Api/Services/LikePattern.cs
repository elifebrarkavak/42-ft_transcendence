namespace TeamFlow.Api.Services;

// ILIKE araması için desen. %, _ ve \ LIKE'ta özel karakter: kullanıcının yazdığı düz metin olarak aranır.
public static class LikePattern
{
    // "50%" → "%50\%%" (içinde "50%" geçen).
    public static string Contains(string text)
    {
        var escaped = text.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
        return $"%{escaped}%";
    }
}
