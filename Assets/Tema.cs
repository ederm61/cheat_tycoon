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

    // Koyu Panel (#0F1A12 = 15,26,18) üzerine #1A2E1F (26,46,31) ve #2A4A32 (42,74,50) hedefleyen ColorBlock çarpanları
    private static readonly Color HoverCarpan   = new Color(26f / 15f, 46f / 26f, 31f / 18f, 1f);
    private static readonly Color PressedCarpan = new Color(42f / 15f, 74f / 26f, 50f / 18f, 1f);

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
    /// Buton gövdesini #0F1A12, kenarlık ve yazıyı role göre (Normal: yeşil, Vurgu: amber, Tehlike: kırmızı) ayarlar.
    /// </summary>
    public static void ButonStili(Button b, Rol rol = Rol.Normal)
    {
        if (b == null) return;

        Color rolRengi = rol == Rol.Vurgu ? VurguAmber : (rol == Rol.Tehlike ? Tehlike : AnaYazi);

        Image img = b.targetGraphic as Image;
        if (img == null) img = b.GetComponent<Image>();
        if (img != null)
        {
            img.color = Panel;
        }

        Outline ol = b.GetComponent<Outline>();
        if (ol == null) ol = b.gameObject.AddComponent<Outline>();
        ol.effectColor = rolRengi;
        ol.effectDistance = new Vector2(1.5f, -1.5f);
        ol.useGraphicAlpha = false;

        ColorBlock cb = b.colors;
        cb.normalColor      = Color.white;
        cb.highlightedColor = HoverCarpan;
        cb.pressedColor     = PressedCarpan;
        cb.selectedColor    = HoverCarpan;
        cb.disabledColor    = new Color(0.55f, 0.55f, 0.55f, 0.60f);
        cb.colorMultiplier  = 1f;
        b.colors = cb;

        TMP_Text tmp = b.GetComponentInChildren<TMP_Text>(true);
        if (tmp != null)
        {
            MetinStili(tmp, rol == Rol.Vurgu);
            tmp.color = rolRengi;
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
}
