using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Merkezi ses ve muzik yoneticisi. Resources/Ses altindaki klipleri cache'leyerek calar.
/// Efekt sesleri OyunYoneticisi.EfektSeviyesi, muzik ise OyunYoneticisi.MuzikSeviyesi * duraklatma carpani
/// ile calinir; ana ses AudioListener.volume uzerinden uygulandigi icin cift carpma yapilmaz.
/// </summary>
public static class SesYoneticisi
{
    public const string RESOURCES_KLASOR = "Ses/";
    public const float DURAKLATMA_MUZIK_CARPANI = 0.4f;
    public const float VARSAYILAN_GECIS_SURESI = 1f;

    private static GameObject _kokObje;
    private static AudioSource _efektKaynak;
    private static AudioSource _muzikKaynak;
    private static SesMuzikYoneticisi _muzikGecis;
    private static string _aktifMuzikAdi;
    private static bool _muzikDuraklatildi;
    private static float _muzikGecisOrani = 1f;
    private static bool _listenerKontrolEdildi;
    private static bool _listenerVar;

    private static readonly Dictionary<string, AudioClip> _cache = new Dictionary<string, AudioClip>(StringComparer.Ordinal);
    private static readonly HashSet<string> _uyarilanlar = new HashSet<string>(StringComparer.Ordinal);

    /// <summary>
    /// OyunYoneticisi.Start() icinden cagirilir. Sahneye bagli (DontDestroyOnLoad olmayan)
    /// gizli GameObject ve ses bilesenlerini olusturur.
    /// </summary>
    public static void Baslat(Transform parent)
    {
        if (_efektKaynak != null && _kokObje != null) return;

        Transform mevcut = parent != null ? parent.Find("Ses_Yoneticisi") : null;
        if (mevcut != null)
        {
            _kokObje = mevcut.gameObject;
        }
        else
        {
            _kokObje = new GameObject("Ses_Yoneticisi");
            _kokObje.hideFlags = HideFlags.HideInHierarchy;
            if (parent != null) _kokObje.transform.SetParent(parent, false);
        }

        _efektKaynak = _kokObje.GetComponent<AudioSource>();
        if (_efektKaynak == null) _efektKaynak = _kokObje.AddComponent<AudioSource>();
        _efektKaynak.playOnAwake = false;
        _efektKaynak.loop = false;
        _efektKaynak.spatialBlend = 0f;
        _efektKaynak.volume = 1f;
        _efektKaynak.ignoreListenerPause = true;

        _muzikGecis = _kokObje.GetComponent<SesMuzikYoneticisi>();
        if (_muzikGecis == null) _muzikGecis = _kokObje.AddComponent<SesMuzikYoneticisi>();

        _listenerKontrolEdildi = false;
    }

    private static bool AudioListenerVarMi()
    {
        if (!_listenerKontrolEdildi || !_listenerVar)
        {
            _listenerVar = UnityEngine.Object.FindAnyObjectByType<AudioListener>() != null;
            _listenerKontrolEdildi = true;
        }
        return _listenerVar;
    }

    private static void MuzikKaynaginiHazirla()
    {
        if (_efektKaynak == null || _kokObje == null) Baslat(null);
        if (_kokObje == null) return;

        if (_muzikKaynak == null)
        {
            _muzikKaynak = _kokObje.AddComponent<AudioSource>();
            _muzikKaynak.playOnAwake = false;
            _muzikKaynak.loop = true;
            _muzikKaynak.spatialBlend = 0f;
            _muzikKaynak.ignoreListenerPause = true;
        }

        if (_muzikGecis == null)
        {
            _muzikGecis = _kokObje.GetComponent<SesMuzikYoneticisi>();
            if (_muzikGecis == null) _muzikGecis = _kokObje.AddComponent<SesMuzikYoneticisi>();
        }
    }

    private static AudioClip KlipGetir(string ad)
    {
        if (string.IsNullOrEmpty(ad)) return null;

        if (_cache.TryGetValue(ad, out AudioClip cached))
            return cached;

        AudioClip klip = Resources.Load<AudioClip>(RESOURCES_KLASOR + ad);
        if (klip == null)
        {
            // Cift uzantili dosyalar icin guvenli geri dusus (orn. ui_tik.ogg.ogg)
            klip = Resources.Load<AudioClip>(RESOURCES_KLASOR + ad + ".ogg");
        }
        if (klip == null)
        {
            klip = Resources.Load<AudioClip>(RESOURCES_KLASOR + ad + ".mp3");
        }

        _cache[ad] = klip;
        if (klip == null && _uyarilanlar.Add(ad))
        {
            Debug.LogWarning("[SesYoneticisi] Ses dosyasi bulunamadi: Resources/" + RESOURCES_KLASOR + ad);
        }
        return klip;
    }

    /// <summary>
    /// Tek seferlik efekt sesi calar (PlayOneShot). Time.timeScale = 0 iken de calar.
    /// Seviye yalnizca EfektSeviyesi'dir; ana ses AudioListener.volume tarafindan uygulanir.
    /// </summary>
    public static void Cal(string ad)
    {
        if (!AudioListenerVarMi()) return;

        AudioClip klip = KlipGetir(ad);
        if (klip == null) return;

        if (_efektKaynak == null) Baslat(null);
        if (_efektKaynak == null) return;

        float seviye = Mathf.Clamp01(OyunYoneticisi.EfektSeviyesi);
        if (seviye <= 0.0001f) return;

        _efektKaynak.PlayOneShot(klip, seviye);
    }

    /// <summary>
    /// Arka plan muzigini dogrudan calar. Dosya yoksa sessizce gecer.
    /// </summary>
    public static void CalMuzik(string ad, bool dongu = true)
    {
        if (!AudioListenerVarMi()) return;

        AudioClip klip = KlipGetir(ad);
        if (klip == null) return;

        MuzikKaynaginiHazirla();
        if (_muzikKaynak == null) return;

        if (_muzikGecis != null) _muzikGecis.GecisiIptalEt();

        _aktifMuzikAdi = ad;
        _muzikGecisOrani = 1f;
        _muzikKaynak.clip = klip;
        _muzikKaynak.loop = dongu;
        MuzikSeviyesiniGuncelle();
        _muzikKaynak.Play();
    }

    /// <summary>
    /// Mevcut muzikten yeni muzige yumusak gecis yapar (1 sn kis, 1 sn ac, unscaled zaman).
    /// Ayni muzik zaten caliyorsa hicbir sey yapmaz. Dosya yoksa sessizce gecer.
    /// </summary>
    public static void MuzikGecis(string ad, float sure = VARSAYILAN_GECIS_SURESI)
    {
        if (!AudioListenerVarMi()) return;

        AudioClip yeniKlip = KlipGetir(ad);
        if (yeniKlip == null) return;

        MuzikKaynaginiHazirla();
        if (_muzikKaynak == null || _muzikGecis == null) return;

        // Ayni muzik zaten aktif ve kapanmiyorsa dokunma
        if (_aktifMuzikAdi == ad && _muzikKaynak.isPlaying && !_muzikGecis.KapaniyorMu)
            return;

        float guvenliSure = Mathf.Max(0.05f, sure);
        _muzikGecis.GecisBaslat(ad, yeniKlip, guvenliSure);
    }

    /// <summary>
    /// Calan muzigi belirtilen surede (varsayilan 1 sn, unscaled zaman) yumusakca kisip durdurur.
    /// </summary>
    public static void MuzikDurdur(float sure = VARSAYILAN_GECIS_SURESI)
    {
        if (_muzikKaynak == null || !_muzikKaynak.isPlaying)
        {
            _aktifMuzikAdi = null;
            _muzikGecisOrani = 0f;
            if (_muzikGecis != null) _muzikGecis.GecisiIptalEt();
            return;
        }

        if (_muzikGecis == null)
        {
            _muzikKaynak.Stop();
            _muzikKaynak.clip = null;
            _aktifMuzikAdi = null;
            _muzikGecisOrani = 0f;
            return;
        }

        _muzikGecis.DurdurBaslat(Mathf.Max(0.05f, sure));
    }

    /// <summary>
    /// Duraklatmada muzik sesini %40'a indirir, devam edince %100'e geri alir.
    /// Ayarlar'daki muzik kaydiricisiyla carpan olarak birlesir, cakismaz.
    /// </summary>
    public static void MuzikDuraklatmaAyarla(bool duraklatildi)
    {
        _muzikDuraklatildi = duraklatildi;
        MuzikSeviyesiniGuncelle();
    }

    /// <summary>
    /// Ayarlar'daki muzik kaydiricisi degistiginde veya gecis/duraklatma aninda muzigin sesini aninda gunceller.
    /// </summary>
    public static void MuzikSeviyesiniGuncelle()
    {
        if (_muzikKaynak != null)
        {
            float hedef = Mathf.Clamp01(OyunYoneticisi.MuzikSeviyesi) * (_muzikDuraklatildi ? DURAKLATMA_MUZIK_CARPANI : 1f);
            _muzikKaynak.volume = hedef * Mathf.Clamp01(_muzikGecisOrani);
        }
    }

    internal static void DahiliGecisOraniUygula(float oran)
    {
        _muzikGecisOrani = Mathf.Clamp01(oran);
        MuzikSeviyesiniGuncelle();
    }

    internal static void DahiliKlipCal(string ad, AudioClip klip)
    {
        if (_muzikKaynak == null) return;
        _aktifMuzikAdi = ad;
        _muzikKaynak.clip = klip;
        _muzikKaynak.loop = true;
        _muzikGecisOrani = 0f;
        MuzikSeviyesiniGuncelle();
        _muzikKaynak.Play();
    }

    internal static void DahiliMuzikDurdurTamamla()
    {
        if (_muzikKaynak != null)
        {
            _muzikKaynak.Stop();
            _muzikKaynak.clip = null;
        }
        _aktifMuzikAdi = null;
        _muzikGecisOrani = 0f;
    }

    internal static bool DahiliMuzikCaliyorMu => _muzikKaynak != null && _muzikKaynak.isPlaying;
    internal static float DahiliMevcutGecisOrani => _muzikGecisOrani;

    /// <summary>
    /// Butona yalnizca bir kez tik sesi isaretleyici bileseni (SesliButon) baglar.
    /// Test_*_Button objeleri haric tutulur.
    /// </summary>
    public static void ButonaTikSesiBagla(Button b)
    {
        if (b == null) return;
        if (!string.IsNullOrEmpty(b.name) && b.name.StartsWith("Test_", StringComparison.Ordinal))
            return;

        if (b.GetComponent<SesliButon>() == null)
        {
            b.gameObject.AddComponent<SesliButon>();
        }
    }

    /// <summary>
    /// Efekt kaydiricisi birakildiginda tek bir tik sesi calmak icin isaretleyici baglar.
    /// </summary>
    public static void EfektSliderOnizlemeBagla(Slider s)
    {
        if (s == null) return;
        if (s.GetComponent<SesSliderBirakma>() == null)
        {
            s.gameObject.AddComponent<SesSliderBirakma>();
        }
    }
}

/// <summary>
/// Unscaled zaman tabanli muzik gecis (fade-out / fade-in) yardimci bileseni.
/// OyunYoneticisi.StopAllCoroutines() cagrilarindan etkilenmez ve Time.timeScale = 0 iken de calisir.
/// </summary>
public class SesMuzikYoneticisi : MonoBehaviour
{
    private enum GecisDurumu
    {
        Bosta,
        KapanipGec,
        Aciliyor,
        Kapaniyor
    }

    private GecisDurumu _durum = GecisDurumu.Bosta;
    private float _sure = 1f;
    private string _siradakiAd;
    private AudioClip _siradakiKlip;

    public bool KapaniyorMu => _durum == GecisDurumu.Kapaniyor || _durum == GecisDurumu.KapanipGec;

    public void GecisiIptalEt()
    {
        _durum = GecisDurumu.Bosta;
        _siradakiAd = null;
        _siradakiKlip = null;
    }

    public void GecisBaslat(string yeniAd, AudioClip yeniKlip, float sure)
    {
        _sure = Mathf.Max(0.05f, sure);
        _siradakiAd = yeniAd;
        _siradakiKlip = yeniKlip;

        if (SesYoneticisi.DahiliMuzikCaliyorMu && SesYoneticisi.DahiliMevcutGecisOrani > 0.001f)
        {
            _durum = GecisDurumu.KapanipGec;
        }
        else
        {
            SesYoneticisi.DahiliKlipCal(_siradakiAd, _siradakiKlip);
            _siradakiAd = null;
            _siradakiKlip = null;
            _durum = GecisDurumu.Aciliyor;
        }
    }

    public void DurdurBaslat(float sure)
    {
        _sure = Mathf.Max(0.05f, sure);
        _siradakiAd = null;
        _siradakiKlip = null;
        _durum = GecisDurumu.Kapaniyor;
    }

    private void Update()
    {
        if (_durum == GecisDurumu.Bosta) return;

        float adim = Time.unscaledDeltaTime / _sure;
        float oran = SesYoneticisi.DahiliMevcutGecisOrani;

        if (_durum == GecisDurumu.KapanipGec)
        {
            oran -= adim;
            if (oran <= 0f)
            {
                SesYoneticisi.DahiliKlipCal(_siradakiAd, _siradakiKlip);
                _siradakiAd = null;
                _siradakiKlip = null;
                _durum = GecisDurumu.Aciliyor;
            }
            else
            {
                SesYoneticisi.DahiliGecisOraniUygula(oran);
            }
        }
        else if (_durum == GecisDurumu.Aciliyor)
        {
            oran += adim;
            if (oran >= 1f)
            {
                SesYoneticisi.DahiliGecisOraniUygula(1f);
                _durum = GecisDurumu.Bosta;
            }
            else
            {
                SesYoneticisi.DahiliGecisOraniUygula(oran);
            }
        }
        else if (_durum == GecisDurumu.Kapaniyor)
        {
            oran -= adim;
            if (oran <= 0f)
            {
                SesYoneticisi.DahiliMuzikDurdurTamamla();
                _durum = GecisDurumu.Bosta;
            }
            else
            {
                SesYoneticisi.DahiliGecisOraniUygula(oran);
            }
        }
    }
}

/// <summary>
/// Butona bir kez eklenir; onClick degistirilse bile tik sesi kaybolmaz ve cift eklenmez.
/// </summary>
public class SesliButon : MonoBehaviour, IPointerClickHandler
{
    private Button _buton;

    private void Awake()
    {
        _buton = GetComponent<Button>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_buton == null) _buton = GetComponent<Button>();
        if (_buton != null && _buton.interactable)
        {
            SesYoneticisi.Cal("ui_tik");
        }
    }
}

/// <summary>
/// Ayarlar'da efekt ses kaydiricisi birakildiginda onizleme tik sesi calar.
/// </summary>
public class SesSliderBirakma : MonoBehaviour, IPointerUpHandler
{
    public void OnPointerUp(PointerEventData eventData)
    {
        SesYoneticisi.Cal("ui_tik");
    }
}
