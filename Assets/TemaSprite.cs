using UnityEngine;

/// <summary>
/// Retro terminal / sci-fi HUD teması için çalışma zamanında prosedürel 9-slice ve tiled Sprite üretici.
/// Tüm dokular tek seferlik statik cache'te tutulur; harici PNG/asset dosyasına gerek yoktur (Standalone uyumlu).
/// </summary>
public static class TemaSprite
{
    private static Sprite _panelDolgu;
    private static Sprite _panelCerceve;
    private static Sprite _butonDolgu;
    private static Sprite _butonCerceve;
    private static Sprite _segment;
    private static Sprite _taramaCizgisi;
    private static Sprite _vinyet;
    private static Sprite _siluet;

    /// <summary>64x64 beyaz dolgu sprite'ı (border 16). Image.color ile koyu panel rengi verilir.</summary>
    public static Sprite PanelDolguSprite
    {
        get
        {
            if (_panelDolgu == null)
                _panelDolgu = DuzDolguUret(64, 64, 16f, "Tema_PanelDolgu");
            return _panelDolgu;
        }
    }

    /// <summary>64x64 şeffaf içli, 2px ince kenar çizgili, hafif iç parlamalı ve 4 köşede 10x4px "L" köşe işaretli çerçeve (border 16).</summary>
    public static Sprite PanelCerceveSprite
    {
        get
        {
            if (_panelCerceve == null)
                _panelCerceve = CerceveUret(64, 64, 16f, 2, 10, 4, 0.14f, "Tema_PanelCerceve");
            return _panelCerceve;
        }
    }

    /// <summary>48x48 beyaz dolgu sprite'ı (border 12). Button Image + ColorBlock ile kullanılır.</summary>
    public static Sprite ButonDolguSprite
    {
        get
        {
            if (_butonDolgu == null)
                _butonDolgu = DuzDolguUret(48, 48, 12f, "Tema_ButonDolgu");
            return _butonDolgu;
        }
    }

    /// <summary>48x48 şeffaf içli, 2px kenarlı ve 4 köşede 6px kısa köşe vurgulu buton çerçevesi (border 12).</summary>
    public static Sprite ButonCerceveSprite
    {
        get
        {
            if (_butonCerceve == null)
                _butonCerceve = CerceveUret(48, 48, 12f, 2, 6, 3, 0.10f, "Tema_ButonCerceve");
            return _butonCerceve;
        }
    }

    /// <summary>8x16 tek kare segment dokusu (yatay 1px boşluklu). Image.Type.Tiled ile segmentli bar için kullanılır.</summary>
    public static Sprite SegmentSprite
    {
        get
        {
            if (_segment == null)
                _segment = SegmentUret(8, 16, "Tema_Segment");
            return _segment;
        }
    }

    /// <summary>1x6 piksel CRT tarama çizgisi dokusu (1px çizgi, 5px boşluk; Image.Type.Tiled ile kullanılır).</summary>
    public static Sprite TaramaCizgisiSprite
    {
        get
        {
            if (_taramaCizgisi == null)
                _taramaCizgisi = TaramaCizgisiUret("Tema_TaramaCizgisi");
            return _taramaCizgisi;
        }
    }

    /// <summary>128x128 radial/kenar koyulaştırma vinyet dokusu (maksimum alfa 0.35, merkez tamamen şeffaf).</summary>
    public static Sprite VinyetSprite
    {
        get
        {
            if (_vinyet == null)
                _vinyet = VinyetUret(128, 128, 0.35f, "Tema_Vinyet");
            return _vinyet;
        }
    }

    /// <summary>96x96 genel insan silueti (daire kafa + omuz yayı + 4 köşe tarama işareti, beyaz/alfa).</summary>
    public static Sprite SiluetSprite
    {
        get
        {
            if (_siluet == null)
                _siluet = SiluetUret(96, 96, "Tema_Siluet");
            return _siluet;
        }
    }

    private static Sprite DuzDolguUret(int w, int h, float border, string ad)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.name = ad;
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
#if UNITY_EDITOR
        tex.alphaIsTransparency = true;
#endif

        Color[] px = new Color[w * h];
        for (int i = 0; i < px.Length; i++)
            px[i] = Color.white;

        tex.SetPixels(px);
        tex.Apply(false, true);

        Sprite sp = Sprite.Create(
            tex,
            new Rect(0, 0, w, h),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            new Vector4(border, border, border, border)
        );
        sp.name = ad;
        return sp;
    }

    private static Sprite CerceveUret(int w, int h, float border, int kenarKalinlik, int koseUzunluk, int koseKalinlik, float icParlamaAlpha, string ad)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.name = ad;
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
#if UNITY_EDITOR
        tex.alphaIsTransparency = true;
#endif

        Color[] px = new Color[w * h];
        Color seffaf = new Color(1f, 1f, 1f, 0f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int dx = Mathf.Min(x, w - 1 - x);
                int dy = Mathf.Min(y, h - 1 - y);
                int kenarMesafe = Mathf.Min(dx, dy);

                // Köşe "L" işareti kontrolü (koseUzunluk x koseKalinlik)
                bool koseL =
                    (dx < koseUzunluk && dy < koseKalinlik) ||
                    (dy < koseUzunluk && dx < koseKalinlik);

                float alpha = 0f;
                if (koseL)
                {
                    alpha = 1f;
                }
                else if (kenarMesafe < kenarKalinlik)
                {
                    alpha = 0.85f;
                }
                else if (kenarMesafe < kenarKalinlik + 3)
                {
                    // İnce iç parlama (kenardan içeri doğru sönümlenir)
                    float t = 1f - ((kenarMesafe - kenarKalinlik) / 3f);
                    alpha = icParlamaAlpha * t;
                }

                px[y * w + x] = alpha > 0f ? new Color(1f, 1f, 1f, alpha) : seffaf;
            }
        }

        tex.SetPixels(px);
        tex.Apply(false, true);

        Sprite sp = Sprite.Create(
            tex,
            new Rect(0, 0, w, h),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            new Vector4(border, border, border, border)
        );
        sp.name = ad;
        return sp;
    }

    private static Sprite SegmentUret(int w, int h, string ad)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.name = ad;
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Repeat;
#if UNITY_EDITOR
        tex.alphaIsTransparency = true;
#endif

        Color[] px = new Color[w * h];
        Color seffaf = new Color(1f, 1f, 1f, 0f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // Yatayda sağda 1px boşluk (x == w - 1), dikeyde üst/altta 2px iç pay
                bool dolu = (x < w - 1) && (y >= 2 && y < h - 2);
                px[y * w + x] = dolu ? Color.white : seffaf;
            }
        }

        tex.SetPixels(px);
        tex.Apply(false, true);

        Sprite sp = Sprite.Create(
            tex,
            new Rect(0, 0, w, h),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            Vector4.zero
        );
        sp.name = ad;
        return sp;
    }

    private static Sprite TaramaCizgisiUret(string ad)
    {
        Texture2D tex = new Texture2D(1, 6, TextureFormat.RGBA32, false);
        tex.name = ad;
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Repeat;
#if UNITY_EDITOR
        tex.alphaIsTransparency = true;
#endif
        Color seffaf = new Color(1f, 1f, 1f, 0f);
        tex.SetPixels(new Color[] { Color.white, seffaf, seffaf, seffaf, seffaf, seffaf });
        tex.Apply(false, true);

        Sprite sp = Sprite.Create(tex, new Rect(0, 0, 1, 6), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, Vector4.zero);
        sp.name = ad;
        return sp;
    }

    private static Sprite VinyetUret(int w, int h, float maxAlpha, string ad)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.name = ad;
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
#if UNITY_EDITOR
        tex.alphaIsTransparency = true;
#endif
        Color[] px = new Color[w * h];
        for (int y = 0; y < h; y++)
        {
            float ny = ((y + 0.5f) / h) * 2f - 1f;
            for (int x = 0; x < w; x++)
            {
                float nx = ((x + 0.5f) / w) * 2f - 1f;
                float r = Mathf.Sqrt(nx * nx + ny * ny); // merkez 0, kenar 1, köşe 1.414
                float t = Mathf.Clamp01((r - 0.55f) / 0.864f);
                float a = t * t * maxAlpha;
                px[y * w + x] = new Color(0.02f, 0.04f, 0.02f, a);
            }
        }
        tex.SetPixels(px);
        tex.Apply(false, true);

        Sprite sp = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, Vector4.zero);
        sp.name = ad;
        return sp;
    }

    private static Sprite SiluetUret(int w, int h, string ad)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.name = ad;
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
#if UNITY_EDITOR
        tex.alphaIsTransparency = true;
#endif
        Color[] px = new Color[w * h];
        Color seffaf = new Color(1f, 1f, 1f, 0f);

        float cx = w * 0.5f;
        float kafaY = h * 0.66f;
        float kafaR = w * 0.17f;
        float omuzY = h * 0.16f;
        float omuzRx = w * 0.34f;
        float omuzRy = h * 0.28f;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float alpha = 0f;

                // Kafa (yumuşak kenarlı daire)
                float dk = Mathf.Sqrt((x - cx) * (x - cx) + (y - kafaY) * (y - kafaY));
                if (dk <= kafaR)
                    alpha = Mathf.Max(alpha, Mathf.Clamp01((kafaR - dk) * 0.9f));

                // Omuz yayı (elips üst yarısı)
                if (y >= 8 && y <= h * 0.46f)
                {
                    float ex = (x - cx) / omuzRx;
                    float ey = (y - omuzY) / omuzRy;
                    float de = Mathf.Sqrt(ex * ex + ey * ey);
                    if (de <= 1f)
                        alpha = Mathf.Max(alpha, Mathf.Clamp01((1f - de) * 14f));
                }

                // 4 köşede tarama işareti (inset 4..14px, 2px kalınlık)
                int dx = Mathf.Min(x, w - 1 - x);
                int dy = Mathf.Min(y, h - 1 - y);
                bool koseIsaret =
                    (dx >= 4 && dx < 14 && dy >= 4 && dy < 6) ||
                    (dy >= 4 && dy < 14 && dx >= 4 && dx < 6);
                if (koseIsaret)
                    alpha = 1f;

                px[y * w + x] = alpha > 0f ? new Color(1f, 1f, 1f, alpha) : seffaf;
            }
        }

        tex.SetPixels(px);
        tex.Apply(false, true);

        Sprite sp = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, Vector4.zero);
        sp.name = ad;
        return sp;
    }
}
