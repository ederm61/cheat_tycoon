using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public partial class OyunYoneticisi
{
    private const string PREF_SES_ANA   = "ses_ana";
    private const string PREF_SES_MUZIK = "ses_muzik";
    private const string PREF_SES_EFEKT = "ses_efekt";
    private const string PREF_TAM_EKRAN = "tam_ekran";

    private const float VARSAYILAN_SES_ANA   = 0.8f;
    private const float VARSAYILAN_SES_MUZIK = 0.6f;
    private const float VARSAYILAN_SES_EFEKT = 0.8f;

    /// <summary>Ana ses seviyesi (0..1). AudioListener.volume ile senkron tutulur.</summary>
    public static float AnaSesSeviyesi { get; private set; } = VARSAYILAN_SES_ANA;

    /// <summary>Müzik ses seviyesi (0..1). İleride eklenecek AudioManager buradan okur.</summary>
    public static float MuzikSeviyesi { get; private set; } = VARSAYILAN_SES_MUZIK;

    /// <summary>Efekt ses seviyesi (0..1). İleride eklenecek AudioManager buradan okur.</summary>
    public static float EfektSeviyesi { get; private set; } = VARSAYILAN_SES_EFEKT;

    private bool oyunDuraklatildi = false;
    private bool ayarlarDuraklatmadanAcildi = false;
    private bool tamEkranAcik = false;

    private GameObject duraklatmaPaneli;
    private GameObject ayarlarCanvasObjesi;
    private GameObject ayarlarPaneli;
    private GameObject anaMenuAyarlarButonuObjesi;
    private GameObject anaMenuOyundanCikButonuObjesi;

    private Slider sliderAnaSes;
    private Slider sliderMuzik;
    private Slider sliderEfekt;
    private TMP_Text textAnaSesYuzde;
    private TMP_Text textMuzikYuzde;
    private TMP_Text textEfektYuzde;

    private Button btnAyarTamEkran;
    private TMP_Text textAyarTamEkranDurum;
    private Button btnAyarAtmosfer;
    private TMP_Text textAyarAtmosferDurum;
    private TMP_Text textAyarlarKapat;

    private void OnDisable()
    {
        if (oyunDuraklatildi || Time.timeScale != 1f)
        {
            oyunDuraklatildi = false;
            Time.timeScale = 1f;
            SesYoneticisi.MuzikDuraklatmaAyarla(false);
        }
    }

    /// <summary>
    /// Start() kancası: PlayerPrefs'ten ses/ekran ayarlarını okuyup uygular,
    /// Duraklatma_Paneli, Ayarlar_Paneli ve Ana Menü Ayarlar butonunu runtime'da kurar.
    /// </summary>
    private void AyarlarVeDuraklatmaHazirla()
    {
        AyarlariYukleVeUygula();
        DuraklatmaPaneliniOlustur();
        AyarlarPaneliniOlustur();
        AnaMenuAyarlarButonunuOlustur();
        AyarlarArayuzunuSenkronizeEt();
    }

    /// <summary>
    /// Update() kancası: Yeni Input System üzerinden Esc tuşunu yakalar ve duraklatma/ayarlar geçişlerini yönetir.
    /// </summary>
    private void AyarlarVeDuraklatmaGuncelle()
    {
        if (!EscBasildiMi()) return;

        // 1) Ayarlar paneli açıksa önce onu kapat
        if (ayarlarPaneli != null && ayarlarPaneli.activeSelf)
        {
            AyarlarPaneliniKapat();
            return;
        }

        // 2) Duraklatma paneli açıksa oyuna devam et
        if (oyunDuraklatildi || (duraklatmaPaneli != null && duraklatmaPaneli.activeSelf))
        {
            DuraklatmadanDevamEt();
            return;
        }

        // 3) Oyun ekranında ve oyun bitmemişse duraklatmayı aç
        if (DuraklatmaAcilabilirMi())
        {
            DuraklatmaAc();
        }
    }

    private static bool EscBasildiMi()
    {
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
    }

    private bool DuraklatmaAcilabilirMi()
    {
        if (oyunBittiMi) return false;
        if (oyunIciGrubu == null || !oyunIciGrubu.activeInHierarchy) return false;
        if (anaMenuGrubu != null && anaMenuGrubu.activeSelf) return false;
        if (rehberGrubu != null && rehberGrubu.activeSelf) return false;
        if (yakalandinPaneli != null && yakalandinPaneli.activeInHierarchy) return false;
        if (finalDefneSecimPaneli != null && finalDefneSecimPaneli.activeInHierarchy) return false;
        if (finalDefneKonusmaPaneli != null && finalDefneKonusmaPaneli.activeInHierarchy) return false;
        if (ersanSecilSonucPaneli != null && ersanSecilSonucPaneli.activeInHierarchy) return false;
        return true;
    }

    public void DuraklatmaAc()
    {
        if (!DuraklatmaAcilabilirMi()) return;
        if (duraklatmaPaneli == null) DuraklatmaPaneliniOlustur();
        if (duraklatmaPaneli == null) return;

        oyunDuraklatildi = true;
        Time.timeScale = 0f;
        SesYoneticisi.MuzikDuraklatmaAyarla(true);
        duraklatmaPaneli.SetActive(true);
        duraklatmaPaneli.transform.SetAsLastSibling();
    }

    public void DuraklatmadanDevamEt()
    {
        ayarlarDuraklatmadanAcildi = false;
        if (ayarlarPaneli != null) ayarlarPaneli.SetActive(false);
        if (duraklatmaPaneli != null) duraklatmaPaneli.SetActive(false);
        oyunDuraklatildi = false;
        Time.timeScale = 1f;
        SesYoneticisi.MuzikDuraklatmaAyarla(false);
    }

    /// <summary>
    /// AnaMenuyeDon / OyunBittiEkraniGoster kancası: duraklatma ve ayarları kapatıp timeScale'i 1'e döndürür.
    /// </summary>
    private void DuraklatmaVeAyarlariKapatSifirla()
    {
        ayarlarDuraklatmadanAcildi = false;
        if (ayarlarPaneli != null) ayarlarPaneli.SetActive(false);
        if (duraklatmaPaneli != null) duraklatmaPaneli.SetActive(false);
        oyunDuraklatildi = false;
        Time.timeScale = 1f;
        SesYoneticisi.MuzikDuraklatmaAyarla(false);
    }

    private void DuraklatmadanAnaMenuyeDon()
    {
        DuraklatmaVeAyarlariKapatSifirla();
        AnaMenuyeDon();
    }

    public void AyarlarPaneliniAc(bool duraklatmadan)
    {
        if (ayarlarPaneli == null) AyarlarPaneliniOlustur();
        if (ayarlarPaneli == null) return;

        ayarlarDuraklatmadanAcildi = duraklatmadan;
        AyarlarArayuzunuSenkronizeEt();
        if (textAyarlarKapat != null)
            textAyarlarKapat.text = duraklatmadan ? "Geri" : "Kapat";

        ayarlarPaneli.SetActive(true);
        ayarlarPaneli.transform.SetAsLastSibling();
    }

    public void AyarlarPaneliniKapat()
    {
        if (ayarlarPaneli != null) ayarlarPaneli.SetActive(false);

        if (ayarlarDuraklatmadanAcildi && oyunDuraklatildi && duraklatmaPaneli != null)
        {
            duraklatmaPaneli.SetActive(true);
            duraklatmaPaneli.transform.SetAsLastSibling();
        }
        ayarlarDuraklatmadanAcildi = false;
    }

    private void AyarlariYukleVeUygula()
    {
        AnaSesSeviyesi = Mathf.Clamp01(PlayerPrefs.GetFloat(PREF_SES_ANA, VARSAYILAN_SES_ANA));
        MuzikSeviyesi  = Mathf.Clamp01(PlayerPrefs.GetFloat(PREF_SES_MUZIK, VARSAYILAN_SES_MUZIK));
        EfektSeviyesi  = Mathf.Clamp01(PlayerPrefs.GetFloat(PREF_SES_EFEKT, VARSAYILAN_SES_EFEKT));

        AudioListener.volume = AnaSesSeviyesi;

        if (PlayerPrefs.HasKey(PREF_TAM_EKRAN))
        {
            tamEkranAcik = PlayerPrefs.GetInt(PREF_TAM_EKRAN, 0) == 1;
            TamEkranModunuUygula(tamEkranAcik);
        }
        else
        {
            tamEkranAcik = Screen.fullScreenMode == FullScreenMode.FullScreenWindow || Screen.fullScreen;
        }
    }

    private void AnaSesDegisti(float deger)
    {
        AnaSesSeviyesi = Mathf.Clamp01(deger);
        AudioListener.volume = AnaSesSeviyesi;
        PlayerPrefs.SetFloat(PREF_SES_ANA, AnaSesSeviyesi);
        PlayerPrefs.Save();
        if (textAnaSesYuzde != null)
            textAnaSesYuzde.text = "%" + Mathf.RoundToInt(AnaSesSeviyesi * 100f);
    }

    private void MuzikSesiDegisti(float deger)
    {
        MuzikSeviyesi = Mathf.Clamp01(deger);
        SesYoneticisi.MuzikSeviyesiniGuncelle();
        PlayerPrefs.SetFloat(PREF_SES_MUZIK, MuzikSeviyesi);
        PlayerPrefs.Save();
        if (textMuzikYuzde != null)
            textMuzikYuzde.text = "%" + Mathf.RoundToInt(MuzikSeviyesi * 100f);
    }

    private void EfektSesiDegisti(float deger)
    {
        EfektSeviyesi = Mathf.Clamp01(deger);
        PlayerPrefs.SetFloat(PREF_SES_EFEKT, EfektSeviyesi);
        PlayerPrefs.Save();
        if (textEfektYuzde != null)
            textEfektYuzde.text = "%" + Mathf.RoundToInt(EfektSeviyesi * 100f);
    }

    private void TamEkranDegistir()
    {
        tamEkranAcik = !tamEkranAcik;
        TamEkranModunuUygula(tamEkranAcik);
        PlayerPrefs.SetInt(PREF_TAM_EKRAN, tamEkranAcik ? 1 : 0);
        PlayerPrefs.Save();
        AyarToggleGorunumunuGuncelle(btnAyarTamEkran, textAyarTamEkranDurum, tamEkranAcik);
    }

    private static void TamEkranModunuUygula(bool tamEkran)
    {
        Screen.fullScreenMode = tamEkran ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        Screen.fullScreen = tamEkran;
    }

    private void AtmosferDegistir()
    {
        AtmosferDurumunuAyarla(!atmosferAcik);
        AyarToggleGorunumunuGuncelle(btnAyarAtmosfer, textAyarAtmosferDurum, atmosferAcik);
    }

    private void AyarlarArayuzunuSenkronizeEt()
    {
        if (sliderAnaSes != null) sliderAnaSes.SetValueWithoutNotify(AnaSesSeviyesi);
        if (sliderMuzik != null)  sliderMuzik.SetValueWithoutNotify(MuzikSeviyesi);
        if (sliderEfekt != null)  sliderEfekt.SetValueWithoutNotify(EfektSeviyesi);

        if (textAnaSesYuzde != null) textAnaSesYuzde.text = "%" + Mathf.RoundToInt(AnaSesSeviyesi * 100f);
        if (textMuzikYuzde != null)  textMuzikYuzde.text  = "%" + Mathf.RoundToInt(MuzikSeviyesi * 100f);
        if (textEfektYuzde != null)  textEfektYuzde.text  = "%" + Mathf.RoundToInt(EfektSeviyesi * 100f);

        AyarToggleGorunumunuGuncelle(btnAyarTamEkran, textAyarTamEkranDurum, tamEkranAcik);
        AyarToggleGorunumunuGuncelle(btnAyarAtmosfer, textAyarAtmosferDurum, atmosferAcik);
    }

    private static void AyarToggleGorunumunuGuncelle(Button btn, TMP_Text txt, bool acik)
    {
        if (txt != null) txt.text = acik ? "AÇIK" : "KAPALI";
        if (btn != null) Tema.ButonStili2(btn, acik ? Tema.Rol.Vurgu : Tema.Rol.Normal);
    }

    // ==================== RUNTIME UI KURULUMU ====================

    private void DuraklatmaPaneliniOlustur()
    {
        if (oyunIciGrubu == null) return;

        Transform mevcut = oyunIciGrubu.transform.Find("Duraklatma_Paneli");
        if (mevcut != null)
        {
            duraklatmaPaneli = mevcut.gameObject;
            duraklatmaPaneli.SetActive(false);
            return;
        }

        // Tam ekran karartma + overrideSorting=1000 (Atmosfer_Katmani ve tüm oyun içi panellerin üstünde)
        duraklatmaPaneli = new GameObject("Duraklatma_Paneli",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Canvas), typeof(GraphicRaycaster));
        duraklatmaPaneli.transform.SetParent(oyunIciGrubu.transform, false);

        Canvas c = duraklatmaPaneli.GetComponent<Canvas>();
        c.overrideSorting = true;
        c.sortingOrder = 1000;

        RectTransform bgRt = duraklatmaPaneli.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;

        Image bgImg = duraklatmaPaneli.GetComponent<Image>();
        bgImg.color = new Color(0f, 0f, 0f, 0.72f);
        bgImg.raycastTarget = true;

        // Orta kutu (340 x 260)
        GameObject kutu = new GameObject("Duraklatma_Kutu", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        kutu.transform.SetParent(duraklatmaPaneli.transform, false);
        RectTransform kRt = kutu.GetComponent<RectTransform>();
        kRt.anchorMin = new Vector2(0.5f, 0.5f);
        kRt.anchorMax = new Vector2(0.5f, 0.5f);
        kRt.pivot = new Vector2(0.5f, 0.5f);
        kRt.anchoredPosition = Vector2.zero;
        kRt.sizeDelta = new Vector2(340f, 260f);
        Tema.PanelStili2(kutu, Tema.Kenarlik);

        AyarMetinOlustur(kutu.transform, "Duraklatma_Baslik_Text", "DURAKLATILDI",
            new Vector2(0f, 94f), new Vector2(300f, 32f), true, 16f, 20f, TextAlignmentOptions.Center, Tema.AnaYazi);

        AyarMetinOlustur(kutu.transform, "Duraklatma_Alt_Text", "// OYUN DURAKLATILDI",
            new Vector2(0f, 66f), new Vector2(300f, 18f), false, 8f, 10f, TextAlignmentOptions.Center, Tema.SolukYazi);

        Button btnDevam = AyarButonOlustur(kutu.transform, "Btn_DuraklatmaDevam", "Devam Et",
            new Vector2(0f, 24f), new Vector2(240f, 38f), Tema.Rol.Vurgu, out _);
        btnDevam.onClick.AddListener(DuraklatmadanDevamEt);

        Button btnAyar = AyarButonOlustur(kutu.transform, "Btn_DuraklatmaAyarlar", "Ayarlar",
            new Vector2(0f, -26f), new Vector2(240f, 38f), Tema.Rol.Normal, out _);
        btnAyar.onClick.AddListener(() => AyarlarPaneliniAc(true));

        Button btnMenu = AyarButonOlustur(kutu.transform, "Btn_DuraklatmaAnaMenu", "Ana Menüye Dön",
            new Vector2(0f, -76f), new Vector2(240f, 38f), Tema.Rol.Tehlike, out _);
        btnMenu.onClick.AddListener(DuraklatmadanAnaMenuyeDon);

        duraklatmaPaneli.SetActive(false);
    }

    private void AyarlarPaneliniOlustur()
    {
        if (ayarlarPaneli != null)
        {
            ayarlarPaneli.SetActive(false);
            return;
        }

        // Hem Ana Menüden hem Duraklatmadan bağımsız çalışması için kendi üst Canvas'ı (sortingOrder=1010)
        Transform mevcutCanvas = transform.Find("Ayarlar_Canvas");
        if (mevcutCanvas != null)
        {
            ayarlarCanvasObjesi = mevcutCanvas.gameObject;
        }
        else
        {
            ayarlarCanvasObjesi = new GameObject("Ayarlar_Canvas",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            ayarlarCanvasObjesi.transform.SetParent(transform, false);

            Canvas c = ayarlarCanvasObjesi.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 1010;

            CanvasScaler cs = ayarlarCanvasObjesi.GetComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(800f, 600f);
            cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            cs.matchWidthOrHeight = 0.5f;
        }

        Transform mevcutPanel = ayarlarCanvasObjesi.transform.Find("Ayarlar_Paneli");
        if (mevcutPanel != null)
        {
            ayarlarPaneli = mevcutPanel.gameObject;
            ayarlarPaneli.SetActive(false);
            return;
        }

        ayarlarPaneli = new GameObject("Ayarlar_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        ayarlarPaneli.transform.SetParent(ayarlarCanvasObjesi.transform, false);
        RectTransform bgRt = ayarlarPaneli.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;

        Image bgImg = ayarlarPaneli.GetComponent<Image>();
        bgImg.color = new Color(0f, 0f, 0f, 0.72f);
        bgImg.raycastTarget = true;

        // Orta kutu (460 x 390)
        GameObject kutu = new GameObject("Ayarlar_Kutu", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        kutu.transform.SetParent(ayarlarPaneli.transform, false);
        RectTransform kRt = kutu.GetComponent<RectTransform>();
        kRt.anchorMin = new Vector2(0.5f, 0.5f);
        kRt.anchorMax = new Vector2(0.5f, 0.5f);
        kRt.pivot = new Vector2(0.5f, 0.5f);
        kRt.anchoredPosition = Vector2.zero;
        kRt.sizeDelta = new Vector2(460f, 390f);
        Tema.PanelStili2(kutu, Tema.Kenarlik);

        AyarMetinOlustur(kutu.transform, "Ayarlar_Baslik_Text", "AYARLAR",
            new Vector2(0f, 162f), new Vector2(420f, 30f), true, 16f, 20f, TextAlignmentOptions.Center, Tema.AnaYazi);

        // Ses kaydırıcıları (3 satır)
        sliderAnaSes = AyarSliderSatiriOlustur(kutu.transform, "AnaSes", "Ana Ses", 112f, out textAnaSesYuzde);
        sliderAnaSes.onValueChanged.AddListener(AnaSesDegisti);

        sliderMuzik = AyarSliderSatiriOlustur(kutu.transform, "Muzik", "Müzik", 66f, out textMuzikYuzde);
        sliderMuzik.onValueChanged.AddListener(MuzikSesiDegisti);

        sliderEfekt = AyarSliderSatiriOlustur(kutu.transform, "Efekt", "Efekt", 20f, out textEfektYuzde);
        sliderEfekt.onValueChanged.AddListener(EfektSesiDegisti);
        SesYoneticisi.EfektSliderOnizlemeBagla(sliderEfekt);

        // Tam Ekran aç/kapa
        AyarMetinOlustur(kutu.transform, "Ayar_TamEkran_Etiket", "Tam Ekran",
            new Vector2(-100f, -36f), new Vector2(220f, 28f), false, 11f, 14f, TextAlignmentOptions.Left, Tema.AnaYazi);
        btnAyarTamEkran = AyarButonOlustur(kutu.transform, "Btn_AyarTamEkran", "KAPALI",
            new Vector2(125f, -36f), new Vector2(170f, 34f), Tema.Rol.Normal, out textAyarTamEkranDurum);
        btnAyarTamEkran.onClick.AddListener(TamEkranDegistir);

        // Tarama Çizgileri / Atmosfer aç/kapa
        AyarMetinOlustur(kutu.transform, "Ayar_Atmosfer_Etiket", "Tarama Çizgileri",
            new Vector2(-100f, -88f), new Vector2(220f, 28f), false, 11f, 14f, TextAlignmentOptions.Left, Tema.AnaYazi);
        btnAyarAtmosfer = AyarButonOlustur(kutu.transform, "Btn_AyarAtmosfer", "AÇIK",
            new Vector2(125f, -88f), new Vector2(170f, 34f), Tema.Rol.Vurgu, out textAyarAtmosferDurum);
        btnAyarAtmosfer.onClick.AddListener(AtmosferDegistir);

        // Kapat / Geri butonu
        Button btnKapat = AyarButonOlustur(kutu.transform, "Btn_AyarlarKapat", "Kapat",
            new Vector2(0f, -152f), new Vector2(200f, 38f), Tema.Rol.Normal, out textAyarlarKapat);
        btnKapat.onClick.AddListener(AyarlarPaneliniKapat);

        ayarlarPaneli.SetActive(false);
    }

    private void AnaMenuAyarlarButonunuOlustur()
    {
        if (anaMenuGrubu == null) return;

        Transform hedefParent = null;
        RectTransform rehberRt = null;
        Button[] menuButonlar = anaMenuGrubu.GetComponentsInChildren<Button>(true);
        for (int i = 0; i < menuButonlar.Length; i++)
        {
            if (menuButonlar[i] == null) continue;
            if (menuButonlar[i].name == "Rehber_Button")
            {
                hedefParent = menuButonlar[i].transform.parent;
                rehberRt = menuButonlar[i].GetComponent<RectTransform>();
                break;
            }
        }
        if (hedefParent == null && anaMenuOynaButonu != null)
            hedefParent = anaMenuOynaButonu.transform.parent;
        if (hedefParent == null)
        {
            Canvas c = anaMenuGrubu.GetComponentInChildren<Canvas>(true);
            if (c != null) hedefParent = c.transform;
        }
        if (hedefParent == null) return;

        Transform mevcut = hedefParent.Find("Button_AnaMenuAyarlar");
        if (mevcut != null)
        {
            anaMenuAyarlarButonuObjesi = mevcut.gameObject;
            Button mevcutBtn = anaMenuAyarlarButonuObjesi.GetComponent<Button>();
            if (mevcutBtn != null)
            {
                Tema.ButonStili2(mevcutBtn, Tema.Rol.Normal);
                mevcutBtn.onClick = new Button.ButtonClickedEvent();
                mevcutBtn.onClick.AddListener(() => AyarlarPaneliniAc(false));
            }
            return;
        }

        Vector2 pos = new Vector2(-28f, -57f);
        Vector2 size = new Vector2(160f, 30f);
        if (rehberRt != null)
        {
            float h = rehberRt.sizeDelta.y > 0f ? rehberRt.sizeDelta.y : 30f;
            float w = rehberRt.sizeDelta.x > 0f ? rehberRt.sizeDelta.x : 160f;
            pos = new Vector2(rehberRt.anchoredPosition.x, rehberRt.anchoredPosition.y - h - 12f);
            size = new Vector2(w, h);
        }

        Button btn = AyarButonOlustur(hedefParent, "Button_AnaMenuAyarlar", "Ayarlar",
            pos, size, Tema.Rol.Normal, out _);
        btn.onClick.AddListener(() => AyarlarPaneliniAc(false));
        anaMenuAyarlarButonuObjesi = btn.gameObject;

        // Oyundan Çık butonu (Ayarlar butonunun 12 px altında)
        Transform mevcutCik = hedefParent.Find("Button_AnaMenuOyundanCik");
        if (mevcutCik != null)
        {
            anaMenuOyundanCikButonuObjesi = mevcutCik.gameObject;
            Button cikBtnMevcut = anaMenuOyundanCikButonuObjesi.GetComponent<Button>();
            if (cikBtnMevcut != null)
            {
                Tema.ButonStili2(cikBtnMevcut, Tema.Rol.Tehlike);
                cikBtnMevcut.onClick = new Button.ButtonClickedEvent();
                cikBtnMevcut.onClick.AddListener(OyundanCik);
            }
        }
        else
        {
            Vector2 cikPos = new Vector2(pos.x, pos.y - size.y - 12f);
            Button cikBtn = AyarButonOlustur(hedefParent, "Button_AnaMenuOyundanCik", "Oyundan Çık",
                cikPos, size, Tema.Rol.Tehlike, out _);
            cikBtn.onClick.AddListener(OyundanCik);
            anaMenuOyundanCikButonuObjesi = cikBtn.gameObject;
        }
    }

    public void OyundanCik()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private Slider AyarSliderSatiriOlustur(Transform parent, string adEk, string etiket, float yPos, out TMP_Text yuzdeText)
    {
        AyarMetinOlustur(parent, "Ayar_" + adEk + "_Etiket", etiket,
            new Vector2(-148f, yPos), new Vector2(124f, 28f), false, 11f, 14f, TextAlignmentOptions.Left, Tema.AnaYazi);

        GameObject slGo = new GameObject("Slider_" + adEk, typeof(RectTransform), typeof(Slider));
        slGo.transform.SetParent(parent, false);
        RectTransform slRt = slGo.GetComponent<RectTransform>();
        slRt.anchorMin = new Vector2(0.5f, 0.5f);
        slRt.anchorMax = new Vector2(0.5f, 0.5f);
        slRt.pivot = new Vector2(0.5f, 0.5f);
        slRt.anchoredPosition = new Vector2(30f, yPos);
        slRt.sizeDelta = new Vector2(208f, 22f);

        // Background
        GameObject bgGo = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bgGo.transform.SetParent(slGo.transform, false);
        RectTransform bgRt = bgGo.GetComponent<RectTransform>();
        bgRt.anchorMin = new Vector2(0f, 0.15f);
        bgRt.anchorMax = new Vector2(1f, 0.85f);
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        Image bgImg = bgGo.GetComponent<Image>();
        bgImg.color = Tema.Zemin;
        bgImg.raycastTarget = true;
        Tema.KenarlikEkle(bgGo, Tema.Kenarlik);

        // Fill Area + Fill (segmentli TemaSprite.SegmentSprite)
        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(slGo.transform, false);
        RectTransform faRt = fillArea.GetComponent<RectTransform>();
        faRt.anchorMin = new Vector2(0f, 0.2f);
        faRt.anchorMax = new Vector2(1f, 0.8f);
        faRt.offsetMin = new Vector2(2f, 0f);
        faRt.offsetMax = new Vector2(-2f, 0f);

        GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        fillGo.transform.SetParent(fillArea.transform, false);
        RectTransform fillRt = fillGo.GetComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = Vector2.zero;
        fillRt.offsetMax = Vector2.zero;
        Image fillImg = fillGo.GetComponent<Image>();
        fillImg.sprite = TemaSprite.SegmentSprite;
        fillImg.type = Image.Type.Tiled;
        fillImg.color = Tema.AnaYazi;
        fillImg.raycastTarget = false;

        // Handle Slide Area + Handle
        GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleArea.transform.SetParent(slGo.transform, false);
        RectTransform haRt = handleArea.GetComponent<RectTransform>();
        haRt.anchorMin = Vector2.zero;
        haRt.anchorMax = Vector2.one;
        haRt.offsetMin = new Vector2(6f, 0f);
        haRt.offsetMax = new Vector2(-6f, 0f);

        GameObject handleGo = new GameObject("Handle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        handleGo.transform.SetParent(handleArea.transform, false);
        RectTransform hRt = handleGo.GetComponent<RectTransform>();
        hRt.anchorMin = new Vector2(0f, 0f);
        hRt.anchorMax = new Vector2(0f, 1f);
        hRt.sizeDelta = new Vector2(12f, 2f);
        Image hImg = handleGo.GetComponent<Image>();
        hImg.color = Tema.AnaYazi;
        hImg.raycastTarget = true;

        Slider sl = slGo.GetComponent<Slider>();
        sl.direction = Slider.Direction.LeftToRight;
        sl.minValue = 0f;
        sl.maxValue = 1f;
        sl.wholeNumbers = false;
        sl.fillRect = fillRt;
        sl.handleRect = hRt;
        sl.targetGraphic = hImg;

        yuzdeText = AyarMetinOlustur(parent, "Ayar_" + adEk + "_Yuzde", "%80",
            new Vector2(176f, yPos), new Vector2(68f, 28f), false, 11f, 14f, TextAlignmentOptions.Right, Tema.AnaYazi);

        return sl;
    }

    private static TMP_Text AyarMetinOlustur(
        Transform parent, string ad, string metin,
        Vector2 pos, Vector2 size, bool kalin, float minPt, float maxPt,
        TextAlignmentOptions hiza, Color renk)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        Tema.MetinStili(tmp, kalin);
        tmp.color = renk;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = minPt;
        tmp.fontSizeMax = maxPt;
        tmp.alignment = hiza;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.overflowMode = TextOverflowModes.Truncate;
        tmp.raycastTarget = false;
        tmp.text = metin;
        return tmp;
    }

    private static Button AyarButonOlustur(
        Transform parent, string ad, string metin,
        Vector2 pos, Vector2 size, Tema.Rol rol, out TMP_Text labelTmp)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        GameObject txtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        txtGo.transform.SetParent(go.transform, false);
        RectTransform tRt = txtGo.GetComponent<RectTransform>();
        tRt.anchorMin = Vector2.zero;
        tRt.anchorMax = Vector2.one;
        tRt.offsetMin = new Vector2(6f, 2f);
        tRt.offsetMax = new Vector2(-6f, -2f);

        TextMeshProUGUI tmp = txtGo.GetComponent<TextMeshProUGUI>();
        Tema.MetinStili(tmp, false);
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 10f;
        tmp.fontSizeMax = 15f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.overflowMode = TextOverflowModes.Truncate;
        tmp.raycastTarget = false;
        tmp.text = metin;
        labelTmp = tmp;

        Button btn = go.GetComponent<Button>();
        Tema.ButonStili2(btn, rol);
        return btn;
    }
}
