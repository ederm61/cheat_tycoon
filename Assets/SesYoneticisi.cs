using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Merkezi ses yoneticisi. Resources/Ses altindaki klipleri cache'leyerek calar.
/// Efekt sesleri OyunYoneticisi.EfektSeviyesi ile calinir; ana ses AudioListener.volume uzerinden
/// uygulandigi icin cift carpma yapilmaz.
/// </summary>
public static class SesYoneticisi
{
    public const string RESOURCES_KLASOR = "Ses/";

    private static GameObject _kokObje;
    private static AudioSource _efektKaynak;
    private static AudioSource _muzikKaynak;
    private static readonly Dictionary<string, AudioClip> _cache = new Dictionary<string, AudioClip>(StringComparer.Ordinal);
    private static readonly HashSet<string> _uyarilanlar = new HashSet<string>(StringComparer.Ordinal);

    /// <summary>
    /// OyunYoneticisi.Start() icinden cagirilir. Sahneye bagli (DontDestroyOnLoad olmayan)
    /// tek AudioSource'lu gizli bir GameObject olusturur.
    /// </summary>
    public static void Baslat(Transform parent)
    {
        if (_efektKaynak != null) return;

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
        AudioClip klip = KlipGetir(ad);
        if (klip == null) return;

        if (_efektKaynak == null) Baslat(null);
        if (_efektKaynak == null) return;

        float seviye = Mathf.Clamp01(OyunYoneticisi.EfektSeviyesi);
        if (seviye <= 0.0001f) return;

        _efektKaynak.PlayOneShot(klip, seviye);
    }

    /// <summary>
    /// Arka plan muzigi calar. Dosya yoksa sessizce gecer.
    /// </summary>
    public static void CalMuzik(string ad, bool dongu = true)
    {
        AudioClip klip = KlipGetir(ad);
        if (klip == null) return;

        if (_efektKaynak == null) Baslat(null);
        if (_kokObje == null) return;

        if (_muzikKaynak == null)
        {
            _muzikKaynak = _kokObje.AddComponent<AudioSource>();
            _muzikKaynak.playOnAwake = false;
            _muzikKaynak.spatialBlend = 0f;
            _muzikKaynak.ignoreListenerPause = true;
        }

        _muzikKaynak.clip = klip;
        _muzikKaynak.loop = dongu;
        _muzikKaynak.volume = Mathf.Clamp01(OyunYoneticisi.MuzikSeviyesi);
        _muzikKaynak.Play();
    }

    /// <summary>
    /// Ayarlar'daki muzik kaydiricisi degistiginde calan muzigin sesini aninda gunceller.
    /// </summary>
    public static void MuzikSeviyesiniGuncelle()
    {
        if (_muzikKaynak != null)
        {
            _muzikKaynak.volume = Mathf.Clamp01(OyunYoneticisi.MuzikSeviyesi);
        }
    }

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
