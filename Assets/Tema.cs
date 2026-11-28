using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Retro terminal teması için merkezi renk paleti, font yükleyici ve UI stil yardımcıları.
/// </summary>
public static class Tema
{
    public enum Rol
    {
        Normal,
        Vurgu,
        Tehlike
    }

    // Hedef Palet (Color sabitleri)
    public static readonly Color Zemin          = new Color(0.0392f, 0.0588f, 0.0392f, 1f); // #0A0F0A
    public static readonly Color Panel          = new Color(0.0588f, 0.1020f, 0.0706f, 1f); // #0F1A12
    public static readonly Color AnaYazi        = new Color(0.2000f, 1.0000f, 0.4000f, 1f); // #33FF66
    public static readonly Color SolukYazi      = new Color(0.1804f, 0.6196f, 0.3098f, 1f); // #2E9E4F
    public static readonly Color VurguAmber     = new Color(1.0000f, 0.6902f, 0.0000f, 1f); // #FFB000
    public static readonly Color Tehlike        = new Color(1.0000f, 0.3020f, 0.3020f, 1f); // #FF4D4D
    public static readonly Color BilgiCamgobegi = new Color(0.2000f, 0.8784f, 0.8784f, 1f); // #33E0E0
    public static readonly Color Kenarlik       = new Color(0.2000f, 1.0000f, 0.4000f, 1f); // #33FF66
    public static readonly Color DefnePembe     = new Color(1.0000f, 0.5333f, 0.8000f, 1f); // #FF88CC

    // Rich-text hex sabitleri
    public const string HEX_ANA     = "#33FF66";
    public const string HEX_SOLUK   = "#2E9E4F";
    public const string HEX_AMBER   = "#FFB000";
    public const string HEX_TEHLIKE = "#FF4D4D";
    public const string HEX_BILGI   = "#33E0E0";
    public const string HEX_DEFNE   = "#FF88CC";

    private const string FONT_REGULAR_AD = "IBMPlexMono-Regular SDF";
    private const string FONT_BOLD_AD    = "IBMPlexMono-Bold SDF";

    private static TMP_FontAsset _regularFont;
    private static TMP_FontAsset _boldFont;
    private static bool _regularArandi;
    private static bool _boldArandi;

    // Doğrudan ColorBlock hedefleri (Image.color = Color.white iken net renkler)
    public static readonly Color ButonHover    = new Color(0.1020f, 0.1804f, 0.1216f, 1f); // #1A2E1F
    public static readonly Color ButonPressed  = new Color(0.1647f, 0.2902f, 0.1961f, 1f); // #2A4A32
    public static readonly Color ButonDisabled = new Color(0.0588f, 0.1020f, 0.0706f, 0.5f); // #0F1A12 a=0.5

    /// <summary>
    /// Standalone build'de sahnedeki bir bileşenden font asset referanslarını önceden bağlamak için opsiyonel yardımcı.
    /// </summary>
    public static void FontAta(TMP_FontAsset regular, TMP_FontAsset bold)
    {
        if (regular != null) { _regularFont = regular; _regularArandi = true; }
        if (bold != null)    { _boldFont = bold;       _boldArandi = true; }
    }

    /// <summary>
    /// Assets/Fonts altındaki IBMPlexMono SDF font asset'ini yükler; bulunamazsa uyarı basıp null döner (LiberationSans ile devam edilir).
    /// </summary>
    public static TMP_FontAsset FontGetir(bool kalin = false)
    {
        if (kalin)
        {
            if (_boldArandi) return _boldFont;
            _boldArandi = true;
            _boldFont = FontAssetBul(FONT_BOLD_AD);
            return _boldFont;
        }
        else
        {
            if (_regularArandi) return _regularFont;
            _regularArandi = true;
            _regularFont = FontAssetBul(FONT_REGULAR_AD);
            return _regularFont;
        }
    }

    private static TMP_FontAsset FontAssetBul(string assetAdi)
    {
        // 1) Bellekte/sahnede halihazırda yüklü TMP_FontAsset'ler arasında ara
        TMP_FontAsset[] yukluler = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
        for (int i = 0; i < yukluler.Length; i++)
        {
            if (yukluler[i] != null && yukluler[i].name == assetAdi)
                return yukluler[i];
        }

#if UNITY_EDITOR
        // 2) Editor'de Assets/Fonts/ altından doğrudan yükle
        string yol = "Assets/Fonts/" + assetAdi + ".asset";
        TMP_FontAsset edFont = UnityEditor.AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(yol);
        if (edFont != null) return edFont;
#endif

        Debug.LogWarning("[Tema] Font asset bulunamadı: Assets/Fonts/" + assetAdi + ".asset (LiberationSans ile devam ediliyor).");
        return null;
    }

    /// <summary>
    /// Panel Image rengini opak Panel (#0F1A12) yapar ve ince Kenarlık (#33FF66) Outline ekler/günceller.
    /// </summary>
    public static void PanelStili(GameObject go)
    {
        if (go == null) return;

        Image img = go.GetComponent<Image>();
        if (img != null)
        {
            img.color = Panel;
        }

        Outline ol = go.GetComponent<Outline>();
        if (ol == null) ol = go.AddComponent<Outline>();
        ol.effectColor = Kenarlik;
        ol.effectDistance = new Vector2(1.5f, -1.5f);
        ol.useGraphicAlpha = false;
    }

    /// <summary>
    /// Buton Image rengini beyaz bırakır, koyu zemin (#0F1A12) ve hover/pressed (#1A2E1F / #2A4A32) renklerini ColorBlock'tan uygular.
    /// Kenarlık (Outline) ve yazı rengini role göre (Normal: yeşil, Vurgu: amber, Tehlike: kırmızı) ayarlar.
    /// </summary>
    public static void ButonStili(Button b, Rol rol = Rol.Normal)
    {
        if (b == null) return;

        Color rolRengi = rol == Rol.Vurgu ? VurguAmber : (rol == Rol.Tehlike ? Tehlike : AnaYazi);

        Image img = b.targetGraphic as Image;
        if (img == null) img = b.GetComponent<Image>();
        if (img != null)
        {
            img.color = Color.white;
        }

        Outline ol = b.GetComponent<Outline>();
        if (ol == null) ol = b.gameObject.AddComponent<Outline>();
        ol.effectColor = rolRengi;
        ol.effectDistance = new Vector2(1.5f, -1.5f);
        ol.useGraphicAlpha = false;

        ColorBlock cb = b.colors;
        cb.normalColor      = Panel;
        cb.highlightedColor = ButonHover;
        cb.pressedColor     = ButonPressed;
        cb.selectedColor    = ButonHover;
        cb.disabledColor    = ButonDisabled;
        cb.colorMultiplier  = 1f;
        b.colors = cb;

        TMP_Text tmp = b.GetComponentInChildren<TMP_Text>(true);
        if (tmp != null)
        {
            float mevcutMax = tmp.enableAutoSizing && tmp.fontSizeMax > 0f
                ? tmp.fontSizeMax
                : (tmp.fontSize > 0f ? tmp.fontSize : 13f);
            MetinStili(tmp, rol == Rol.Vurgu);
            tmp.color = rolRengi;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = Mathf.Min(8f, mevcutMax);
            tmp.fontSizeMax = Mathf.Max(8f, mevcutMax);
            tmp.overflowMode = TextOverflowModes.Truncate;
        }
    }

    /// <summary>
    /// TMP_Text bileşenine retro terminal fontunu, kalınlık stilini ve ana yazı rengini uygular.
    /// </summary>
    public static void MetinStili(TMP_Text t, bool kalin = false)
    {
        if (t == null) return;

        TMP_FontAsset font = FontGetir(kalin);
        if (font != null) t.font = font;

        if (kalin)
            t.fontStyle |= FontStyles.Bold;
        else
            t.fontStyle &= ~FontStyles.Bold;

        t.color = AnaYazi;
    }

    /// <summary>
    /// Bir UI objesine (varsa güncelleyerek, yoksa ekleyerek) ince Outline kenarlık uygular.
    /// </summary>
    public static void KenarlikEkle(GameObject go, Color renk)
    {
        if (go == null) return;
        Outline ol = go.GetComponent<Outline>();
        if (ol == null) ol = go.AddComponent<Outline>();
        ol.effectColor = renk;
        ol.effectDistance = new Vector2(1.5f, -1.5f);
        ol.useGraphicAlpha = false;
    }

    /// <summary>
    /// Risk Slider görsel stilini uygular: Background Zemin+Kenarlık, Fill risk eşiğine göre (0-40 yeşil, 40-70 amber, 70+ kırmızı), Handle yeşil.
    /// </summary>
    public static void SliderStili(Slider s, float risk)
    {
        if (s == null) return;

        Transform bgT = s.transform.Find("Background");
        if (bgT != null)
        {
            Image bgImg = bgT.GetComponent<Image>();
            if (bgImg != null) bgImg.color = Zemin;
            KenarlikEkle(bgT.gameObject, Kenarlik);
        }

        if (s.fillRect != null)
        {
            Image fillImg = s.fillRect.GetComponent<Image>();
            if (fillImg != null)
            {
                fillImg.color = risk >= 70f ? Tehlike : (risk >= 40f ? VurguAmber : AnaYazi);
            }
        }

        if (s.handleRect != null)
        {
            Image handleImg = s.handleRect.GetComponent<Image>();
            if (handleImg != null) handleImg.color = AnaYazi;
        }
    }

    /// <summary>
    /// Sahnedeki statik ana butonlara ve statik panellere runtime'da ince Outline kenarlık ekler (çift eklemez).
    /// Slider, Yakalandin_Paneli, Test_*_Button ve anlam rengi taşıyan butonlar hariç tutulur.
    /// </summary>
    public static void SahneyeKenarlikEkle(GameObject anaMenu, GameObject oyunIci, GameObject rehber)
    {
        if (anaMenu != null)
        {
            ButonKenarlikBulVeEkle(anaMenu.transform, "Oyna_Button", Kenarlik);
            ButonKenarlikBulVeEkle(anaMenu.transform, "Button_DevamEt", VurguAmber);
            ButonKenarlikBulVeEkle(anaMenu.transform, "Rehber_Button", Kenarlik);
        }

        if (oyunIci != null)
        {
            // Statik paneller
            PanelKenarlikBulVeEkle(oyunIci.transform, "Kurban_Paneli", Kenarlik);
            PanelKenarlikBulVeEkle(oyunIci.transform, "Market_Paneli", Kenarlik);

            // Statik ana butonlar (anlam rengi taşıyan Button_AnaMenuCikis vb. hariç)
            string[] yesilButonlar = {
                "Button_Hediye", "Button_Banka", "Button_Polis",
                "Market", "Rüsvet_Ver", "Bagıs_Yap", "Operasyona_Basla_Button",
                "Esya_1", "Esya_2", "Esya_Spor", "Esya_EnerjiIcecegi"
            };
            for (int i = 0; i < yesilButonlar.Length; i++)
            {
                ButonKenarlikBulVeEkle(oyunIci.transform, yesilButonlar[i], Kenarlik);
            }

            ButonKenarlikBulVeEkle(oyunIci.transform, "Devam_Et_Button", VurguAmber);
            ButonKenarlikBulVeEkle(oyunIci.transform, "Esya_Ev", VurguAmber);
            ButonKenarlikBulVeEkle(oyunIci.transform, "Esya_Araba", VurguAmber);
            ButonKenarlikBulVeEkle(oyunIci.transform, "Çıkış_Butonu", Tehlike);
        }

        if (rehber != null)
        {
            // Bilgi_Panel arka planı (Canvas'ın doğrudan altındaki Image objesi) ve Geri butonu
            Transform icPanel = rehber.transform.Find("Bilgi_Panel");
            if (icPanel != null && icPanel.GetComponent<Image>() != null)
                KenarlikEkle(icPanel.gameObject, Kenarlik);
            ButonKenarlikBulVeEkle(rehber.transform, "Button", Kenarlik);
        }
    }

    /// <summary>
    /// Sahnede kayıtlı kalan tema dışı butonlara runtime'da Tema.ButonStili (ColorBlock + Outline + Autosize) uygular.
    /// Yakalandin_Paneli ve Test_*_Button hariç tutulur.
    /// </summary>
    public static void SahneyeButonStiliUygula(GameObject anaMenu, GameObject oyunIci, GameObject rehber)
    {
        if (anaMenu != null)
        {
            ButonStiliBulVeUygula(anaMenu.transform, "Oyna_Button", Rol.Normal);
            ButonStiliBulVeUygula(anaMenu.transform, "Button_DevamEt", Rol.Vurgu);
            ButonStiliBulVeUygula(anaMenu.transform, "Rehber_Button", Rol.Normal);
        }

        if (oyunIci != null)
        {
            string[] normalButonlar = {
                "Button_Hediye", "Button_Banka", "Button_Polis",
                "Market", "Rüsvet_Ver", "Bagıs_Yap", "Operasyona_Basla_Button",
                "Esya_1", "Esya_2", "Esya_Spor", "Esya_EnerjiIcecegi",
                "Button_KacakBahis", "Button_Envanter", "Button_GizemliListe",
                "Button_YatirimFonu", "Button_KizArkadas",
                "SlotBtn_0", "SlotBtn_1", "SlotBtn_2",
                "Btn_DefneEtkinlik_0", "Btn_DefneEtkinlik_1", "Btn_DefneEtkinlik_2",
                "Button_BahaddinKabul", "Button_FonYatir"
            };
            for (int i = 0; i < normalButonlar.Length; i++)
                ButonStiliBulVeUygula(oyunIci.transform, normalButonlar[i], Rol.Normal);

            string[] vurguButonlar = {
                "Devam_Et_Button", "Btn_HedefDegistir", "Esya_Ev", "Esya_Araba"
            };
            for (int i = 0; i < vurguButonlar.Length; i++)
                ButonStiliBulVeUygula(oyunIci.transform, vurguButonlar[i], Rol.Vurgu);

            string[] tehlikeButonlar = {
                "Button_AnaMenuCikis", "Button_SantajOde",
                "Button_BahaddinReddet", "Button_FonKapat",
                "Button_TezcanReddet", "Button_Reddet",
                "Button_KizArkadasKapat", "Çıkış_Butonu"
            };
            for (int i = 0; i < tehlikeButonlar.Length; i++)
                ButonStiliBulVeUygula(oyunIci.transform, tehlikeButonlar[i], Rol.Tehlike);
        }

        if (rehber != null)
        {
            ButonStiliBulVeUygula(rehber.transform, "Button", Rol.Normal);
        }
    }

    private static void ButonStiliBulVeUygula(Transform kok, string ad, Rol rol)
    {
        Transform hedef = DerinBul(kok, ad);
        if (hedef == null) return;
        Button btn = hedef.GetComponent<Button>();
        if (btn != null) ButonStili(btn, rol);
    }

    private static void PanelKenarlikBulVeEkle(Transform kok, string ad, Color renk)
    {
        Transform hedef = DerinBul(kok, ad);
        if (hedef != null && hedef.GetComponent<Image>() != null)
            KenarlikEkle(hedef.gameObject, renk);
    }

    private static void ButonKenarlikBulVeEkle(Transform kok, string ad, Color renk)
    {
        Transform hedef = DerinBul(kok, ad);
        if (hedef != null && hedef.GetComponent<Button>() != null)
            KenarlikEkle(hedef.gameObject, renk);
    }

    private static Transform DerinBul(Transform kok, string ad)
    {
        if (kok == null) return null;
        for (int i = 0; i < kok.childCount; i++)
        {
            Transform ch = kok.GetChild(i);
            if (ch.name == ad) return ch;
            Transform alt = DerinBul(ch, ad);
            if (alt != null) return alt;
        }
        return null;
    }
}
