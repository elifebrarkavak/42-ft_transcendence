namespace TeamFlow.Api.Services;

// ILIKE araması için desen. %, _ ve \ LIKE'ta özel karakter: kullanıcının yazdığı düz metin olarak aranır.
// Kaçış karakteri ILike'a ayrıca verilmeli: EF.Functions.ILike(x, pattern, LikePattern.Escape).
// Verilmezse Npgsql "ESCAPE ''" üretir, \ düz karakter olur ve "50%" araması hiçbir şey bulmaz.
public static class LikePattern
{
    public const string Escape = @"\";

    // "50%" → "%50\%%" (içinde "50%" geçen).
    public static string Contains(string text)
    {
        var escaped = text.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
        return $"%{escaped}%";
    }
}
