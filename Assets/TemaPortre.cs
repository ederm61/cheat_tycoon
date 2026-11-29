using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
/// Kurban ve karakter portrelerini Resources/Portreler/ klasöründen deterministik olarak çözer ve cache'ler.
/// Dosya bulunamazsa null döner (çağıran kod TemaSprite.SiluetSprite fallback'ini kullanır).
/// </summary>
public static class TemaPortre
{
    public const string RESOURCES_KLASOR = "Portreler/";

    /// <summary>Beklenen tüm 14 çekirdek portre anahtarı (Resources/Portreler/*.png).</summary>
    public static readonly string[] TumAnahtarlar = new string[]
    {
        "erkek_genc_01", "erkek_genc_02",
        "erkek_orta_01", "erkek_orta_02",
        "erkek_yasli_01", "erkek_yasli_02",
        "kadin_genc_01", "kadin_genc_02",
        "kadin_orta_01", "kadin_orta_02",
        "kadin_yasli_01", "kadin_yasli_02",
        "ozel_defne",
        "ozel_servet"
    };

    // Özel isim -> sabit anahtar eşleme tablosu
    private static readonly (string AnahtarKelime, string PortreAnahtari)[] OzelEslemeler = new[]
    {
        ("Defne",      "ozel_defne"),
        ("Servet Bey", "ozel_servet")
    };

    // "Hanım" geçmeyen sabit kadın isimleri
    private static readonly string[] EkKadinIsimleri = new string[]
    {
        "Hanım", "Melis", "Çağla", "Defne"
    };

    private static readonly Regex YasRegex = new Regex(@"\((\d{2})\)", RegexOptions.Compiled);
    private static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>(StringComparer.Ordinal);

    /// <summary>
    /// Verilen kurbanTanimi / karakter adına karşılık gelen portre anahtarını deterministik olarak döner.
    /// </summary>
    public static string AnahtarBul(string kurbanTanimi)
    {
        if (string.IsNullOrWhiteSpace(kurbanTanimi)) return null;

        // 1) Özel karakter eşlemesi
        for (int i = 0; i < OzelEslemeler.Length; i++)
        {
            if (kurbanTanimi.IndexOf(OzelEslemeler[i].AnahtarKelime, StringComparison.OrdinalIgnoreCase) >= 0)
                return OzelEslemeler[i].PortreAnahtari;
        }

        // 2) Cinsiyet çıkarımı
        bool kadin = false;
        for (int i = 0; i < EkKadinIsimleri.Length; i++)
        {
            if (kurbanTanimi.IndexOf(EkKadinIsimleri[i], StringComparison.OrdinalIgnoreCase) >= 0)
            {
                kadin = true;
                break;
            }
        }
        string cinsiyet = kadin ? "kadin" : "erkek";

        // 3) Yaş grubu çıkarımı (<35 genc, 35-54 orta, 55+ yasli; yoksa orta)
        string yasGrubu = "orta";
        Match m = YasRegex.Match(kurbanTanimi);
        if (m.Success && int.TryParse(m.Groups[1].Value, out int yas))
        {
            if (yas < 35) yasGrubu = "genc";
            else if (yas <= 54) yasGrubu = "orta";
            else yasGrubu = "yasli";
        }

        // 4) Deterministik FNV-1a 32-bit hash ile 01 / 02 varyasyonu
        uint h = Fnv1a32(kurbanTanimi);
        string varyasyon = (h % 2u) == 0u ? "01" : "02";

        return cinsiyet + "_" + yasGrubu + "_" + varyasyon;
    }

    /// <summary>
    /// Kurban tanımına karşılık gelen Sprite'ı Resources/Portreler altından yükler (cache'li). Bulunamazsa null döner.
    /// </summary>
    public static Sprite PortreGetir(string kurbanTanimi)
    {
        string anahtar = AnahtarBul(kurbanTanimi);
        return AnahtardanYukle(anahtar);
    }

    /// <summary>Doğrudan anahtar adıyla Resources/Portreler/<anahtar> yükler (cache'li).</summary>
    public static Sprite AnahtardanYukle(string anahtar)
    {
        if (string.IsNullOrEmpty(anahtar)) return null;

        if (_cache.TryGetValue(anahtar, out Sprite cached))
            return cached;

        Sprite sp = Resources.Load<Sprite>(RESOURCES_KLASOR + anahtar);
        _cache[anahtar] = sp;
        return sp;
    }

    /// <summary>Oturumlar arası sabit, deterministik FNV-1a 32-bit hash (string.GetHashCode kullanmaz).</summary>
    private static uint Fnv1a32(string s)
    {
        unchecked
        {
            uint hash = 2166136261u;
            for (int i = 0; i < s.Length; i++)
            {
                hash ^= s[i];
                hash *= 16777619u;
            }
            return hash;
        }
    }
}
