using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public partial class OyunYoneticisi : MonoBehaviour
{
    [Header("İstatistikler")]
    public float para = 0;
    public float mutluluk = 100;
    public float riskSeviyesi = 0;
    public int rusvetSayisi = 0;
    public const int GUNLUK_BAGIS_LIMITI = 2;
    public int gunIcindeBagisSayisi = 0;
    private int bagisSifirlamaKurbanSayaci = 0;

    [Header("UI Elemanları")]
    public TMP_Text paraText;
    public TMP_Text mutlulukText;
    public TMP_Text diyalogText;
    public TMP_Text rusvetText;
    public TMP_Text ekipmanDurumText; // VPN ve Ses Değiştirici kalan haklarını gösterir
    public Slider riskSlideri;
    private TextMeshProUGUI riskEtiketText;
    private TextMeshProUGUI riskYuzdeText;
    private Slider mutlulukBari;
    private TextMeshProUGUI mutlulukYuzdeText;
    private TextMeshProUGUI gunAltEtiketText;
    [Header("Tema 2.0 Atmosfer")]
    public bool atmosferAcik = true;
    public Sprite portreSpriteOverride;
    private const string PREF_ATMOSFER_ACIK = "atmosfer_acik";
    private GameObject diyalogCerceveObjesi;
    private TextMeshProUGUI diyalogSekmeText;
    private TextMeshProUGUI diyalogImlecText;
    private GameObject portreCerceveObjesi;
    private Button portreButonu;
    private const float PORTRE_TARAMA_ALFA = 0.06f;
    private Image portreSiluetImage;
    private TextMeshProUGUI portreAdText;
    private TextMeshProUGUI portreDetayText;
    private GameObject atmosferKatmaniObjesi;
    private GameObject atmosferMenuObjesi;
    private int sonImlecFazi = -1;
    private int sonSekmeId = -1;
    private string sonPortreAd = null;

    [Header("Paneller")]
    public GameObject kurbanPaneli;
    public GameObject marketPaneli;
    public GameObject yakalandinPaneli;
    public GameObject kurbanSecimPaneli; // 5. kurban seçim paneli
    public GameObject gizemliAdamPaneli; // Servet Bey sonrası teklif paneli

    [Header("Kurban Havuzu")]
    public KurbanVerisi[] kurbanlar;
    private KurbanVerisi suankiKurban;

    [Header("5. Kurban Adayları")]
    public KurbanVerisi[] adayKurbanlar; // 5. kurbanda seçilecek adaylar

    [Header("6. Kurban (Çok Adımlı Kurban)")]
    public CokAdimliKurban altinciKurban;
    public int cokAdimliAsamaIndex = 0;
    public bool altinciKurbandaMiyiz = false;
    private string orjHediyeYazi = "Sahte hediye smsi at";
    private string orjBankaYazi = "Bankadan arıyorum de";
    private string orjPolisYazi = "Polisim rolü yap.";

    [Header("Lüks Market")]
    public bool luksMarketAcildi = false;
    public bool evAlindi = false;
    public bool arabaAlindi = false;
    public int sonLuksMutlulukGunu = 1; // Ev (+%10) ve Spor Araba (+%20) her 3 günde 1 mutluluk artışı sağlar
    public GameObject luksEvButonu;
    public GameObject luksArabaButonu;

    [Header("Gizemli Adam & 10 Kolay Kurban")]
    public bool gizemliAdamAnlasmasiYapildi = false;
    public float komisyonOrani = 0.20f;
    public bool kolayKurbanlarModu = false;
    public KurbanVerisi[] kolayKurbanlar;
    public bool[] kolayKurbanTamamlandi = new bool[10];
    public int seciliKolayKurbanIndex = -1;

    [Header("Envanter & Gizemli Liste")]
    public bool envanterAcildi = false;
    public GameObject envanterButonuObjesi;
    public GameObject envanterPaneli;
    public TMP_Text envanterIcerikText;
    public GameObject gizemliListePaneli;
    public TMP_Text gizemliListeText;
    public Button[] kolayKurbanListeButonlari;

    [Header("2. Seviye Geçiş Ekranı & Çoklu Hedef (Yorgunluk)")]
    public GameObject seviyeGecisPaneli;
    public CanvasGroup seviyeGecisCanvasGroup;
    public TMP_Text seviyeGecisText;
    public bool ikinciSeviyeGosterildi = false;
    public bool ikinciSeviyeAktif = false;
    public float yorgunluk = 0f; // %0 - %100 arası (Her aktif hedef +%33.3 yorgunluk yükler, maks 3 kişi)
    public const int MAX_ESZAMANLI_HEDEF = 3;
    public AktifHedefSlotu[] aktifSlotlar = new AktifHedefSlotu[3];
    public int suankiSeciliSlot = -1;
    public GameObject cokluSlotBarObjesi;
    public Button[] slotSecimButonlari = new Button[3];
    public TMP_Text yorgunlukDurumText;

    [Header("Şehrin Eşkiyası: Vurduran Tezcan")]
    public GameObject vurduranTezcanPaneli;
    public TMP_Text vurduranTezcanAciklamaText;
    public bool vurduranTezcanOlayiYasandi = false;

    [Header("Kaçak Bahis Sitesi Kurma & Pasif Gelir")]
    public bool kacakBahisOzelligiAcildi = false;
    public bool bahisSunucuAlindi = false;
    public bool bahisEkipmanAlindi = false;
    public bool bahisReklamAlindi = false;
    public bool kacakBahisSitesiKuruldu = false;
    public const float BAHIS_SUNUCU_FIYAT = 25000f;
    public const float BAHIS_EKIPMAN_FIYAT = 50000f;
    public const float BAHIS_REKLAM_FIYAT = 100000f;
    public float bahisPasifGelirMiktari = 5000f;
    public GameObject kacakBahisButonuObjesi;
    public GameObject kacakBahisPaneli;
    public TMP_Text kacakBahisDurumText;
    public Button bahisSunucuBtn;
    public Button bahisEkipmanBtn;
    public Button bahisReklamBtn;

    [Header("Hedefler Arası Durum Hafızası (Kaldığı Yerden Devam Etme)")]
    public AktifHedefSlotu[] hedefHafizasi = new AktifHedefSlotu[10];

    [Header("Vurduran Tezcan Sonrası: Kurban Listesi (20 Kurban) & 3. Seviye")]
    public bool kurbanListesiModuAktif = false; // Tezcan sonrası "Gizemli Adamın Listesi" yerine "Kurban Listesi" olur
    public KurbanVerisi[] kurbanListesiIlk10;
    public KurbanVerisi[] kurbanListesiYedek10;
    public bool[] kurbanListesiYedekGeldi = new bool[10]; // Her slotta 1. kurban bitince yerine 1 defa yedek gelir
    public int tamamlananKurbanListesiSayisi = 0; // Toplam 20 kurban dolandırılınca 3. Seviye ekrana gelir
    public const int TOPLAM_KURBAN_LISTESI_HEDEFI = 20;
    public bool ucuncuSeviyeGosterildi = false;
    public bool ucuncuSeviyeAktif = false;

    [Header("3. Seviye: Gün Sistemi, İkili Seçim & Mafya Babası Bahaddin Uman")]
    // 2. Seviye sonu teorik maksimum servet eşiği: 750.000 TL (Kurban 1-6 + 10 Gizemli Liste + Tezcan %50 + 20 Kurban Listesi + Bahis Sitesi)
    public const float BAHADDIN_UMAN_PARA_ESIGI = 750000f;
    public int suankiGun = 1;
    public int gunIcindeTamamlananKurban = 0; // Her günde 3 kurban bitince "GÜN X BİTTİ" geçişi olur
    public const int GUNLUK_KURBAN_LIMITI = 3;
    public bool bahaddinUmanAradi = false;
    public bool bahaddinUmanAnlasmali = false;
    public int sonMafyaGorusmeGunu = 0; // İlk görüşmeden sonra her 4 günde bir yeni görüşme
    public bool mafyaGoreviAktif = false;
    public KurbanVerisi mafyaHedefKurban;
    public float mafyaHedefTutar = 0f;
    public int mafyaPazarlikYuzdesi = 50; // Oyuncunun istediği pay yüzdesi (%30 - %80 arası pazarlık)
    public int mafyaPazarlikDenemeSayisi = 0;
    public KurbanVerisi[] ikiliSecenekAdaylari = new KurbanVerisi[2];
    public int ucuncuSeviyeKurbanAdimIndex = 0;
    public bool ucuncuSeviyeTekliHedefAktif = false;
    public GameObject ikiliSecimPaneli;
    public GameObject bahaddinTelefonPaneli;
    public GameObject bahaddinGorusmePaneli;
    public TMP_Text bahaddinGorusmeText;
    public TMP_Text bahaddinPazarlikDurumText;
    public TMP_InputField bahaddinTutarInput;
    public TMP_InputField bahaddinYuzdeInput;
    public GameObject kurbanFotoButonuObjesi; // Kurbanın fotoğraf/profil kartı butonu (tıklayınca detaylı dosya açılır)
    public GameObject kurbanProfilPaneli;     // Kurbanın detaylı istihbarat dosyasını gösteren pencere
    public TMP_Text kurbanProfilDetayText;
    private System.Collections.Generic.HashSet<string> kullanilmisKurbanIsimleri = new System.Collections.Generic.HashSet<string>();
    private int benzersizKurbanSayaci = 0;

    [Header("4. Seviye: Bahaddin Uman'ın Ölümü & Ersan Seçil 10 Adımlı Yatırım Fonu")]
    public const float DORDUNCU_SEVIYE_PARA_ESIGI = 1500000f;
    public bool dorduncuSeviyeGosterildi = false;
    public bool dorduncuSeviyeAktif = false;
    public bool bahaddinUmanOldu = false;
    public bool kacakBahisCoktu = false;
    public bool yatirimFonuAcildi = false;
    public int yatirimFonuAdimIndex = 0; // 0..10 (10 maddelik yatırım fonu görevi)
    public float fonaYatirilanToplamPara = 0f;
    public bool dorduncuSeviyeBitti = false;
    public bool besinciSeviyeAktif = false;
    public bool besinciSeviyeToparlanmaTamamlandi = false;
    public CanvasGroup ersanSecilSonucCanvasGroup;

    [Header("5. Seviye: Aşk & 7 Diyalog Tavlama + Kız Arkadaş Bilgi Paneli")]
    public bool askTanismaGosterildi = false;
    public bool kizArkadasTavlamaAktif = false;
    public bool kizArkadasTavlandi = false;
    public int kizArkadasAsamaIndex = 0; // 0..6 (7 diyalog)
    public KurbanVerisi kizArkadasVerisi;
    public GameObject askTanismaPaneli;
    public GameObject kizArkadasButonuObjesi;
    public GameObject kizArkadasBilgiPaneli;
    public TMP_Text kizArkadasBilgiText;
    public float defneMutluluk = 70f;
    public float defneSuphe = 15f;
    public Image defneMutlulukBarFill;
    public TMP_Text defneMutlulukBarText;
    public Image defneSupheBarFill;
    public TMP_Text defneSupheBarText;

    [Header("Sol Üst Gün Sayacı & İsimsiz Numara Şantajı (Defne + 7 Gün)")]
    public GameObject gunSayaciObjesi;
    public TMP_Text gunSayaciText;
    public int defneBaslangicGunu = -1; // Defne sevgili olduğu gün
    public bool isimsizSantajBasladi = false;
    public bool isimsizSantajOdendi = false;
    public int santajSonGun = 0; // Şantaj başladığında suankiGun + 20
    public float santajIstenenMiktar = 0f; // Kullanıcının sahip olduğu paranın 1.55 katı
    public GameObject isimsizSantajPaneli;
    public TMP_Text isimsizSantajText;
    public GameObject santajOdeButonuObjesi;
    public bool altinciSeviyeAktif = false;

    [Header("6. Seviye: Emniyet Sorgusu (1. Sefer 4 Diyalog, 2. Sefer 6 Diyalog, 3. Sefer Direkt Tutuklanma)")]
    public int sorguGecirmeSayisi = 0; // 0 -> 1. sorgu (4 diyalog), 1 -> 2. sorgu (6 diyalog), 2+ -> direkt tutuklanma
    public bool sorguAktif = false;
    public int sorguAdimIndex = 0;
    public int aktifSorguNo = 1;
    private CokAdimliAsama[] aktifSorguAsamalari;
    public GameObject sorguPaneli;
    public TMP_Text sorguBaslikText;
    public TMP_Text sorguSoruText;
    public Button[] sorguSecenekButonlari = new Button[3];

    [Header("6. Seviye Market: Spor & Enerji İçeceği (Günlük Defne Event Kapasitesi)")]
    public int toplamSporSayisi = 0; // Her 4 sporda günlük Defne etkinlik hakkı +1 artar (0->1, 4->2, 8->3, 12->4...)
    public int bugunEnerjiIcecegiBonusEvent = 0; // Sadece o gün için +1 etkinlik hakkı (ertesi gün 0'a döner)
    public int bugunYapilanDefneEventSayisi = 0; // Bugün yapılan Defne etkinlik sayısı
    public GameObject sporButonuObjesi;
    public GameObject enerjiIcecegiButonuObjesi;

    [Header("7. Seviye: 3 Çaylak Profili Seçimi & 3 Farklı Oyun Senaryosu")]
    public int altinciSeviyeTamamlananKurban = 0; // 6. seviyede 6 kurban tamamlanınca 7. seviye başlar
    public bool yedinciSeviyeGosterildi = false;
    public bool yedinciSeviyeAktif = false;
    public int secilenCaylakIndex = 0; // 0: Yok, 1: Kerem (Gölge/Siber), 2: Tarık (Tatlı Dil/İkna), 3: Emre (Hızlı/Operasyon)
    public GameObject caylakSecimPaneli;
    public GameObject bahaddinOlumHaberPaneli;
    public GameObject ersanSecilTanitimPaneli;
    public GameObject yatirimFonuButonuObjesi;
    public GameObject yatirimFonuPaneli;
    public TMP_Text yatirimFonuDurumText;
    public TMP_Text yatirimFonuAdimListesiText;
    public Button yatirimFonuYatirBtn;
    public GameObject ersanSecilSonucPaneli;
    public TMP_Text ersanSecilSonucText;

    [Header("Geliştirmeler")]
    public bool vpnAlindi = false;
    public bool sesDegistiriciAlindi = false;
    public bool vpnKilidiAcildi = false;       // 5. kurbanla beraber açılır
    public int vpnKalanKurban = 0;             // En fazla 3 kurbanlık kullanım hakkı
    public int sesDegistiriciKalanKurban = 0;  // En fazla 3 kurbanlık kullanım hakkı
    public const int MAX_GELISTIRME_HAKKI = 3;
    private string sonGelistirmeBildirimi = "";
    private GameObject yetersizBakiyeUyariObjesi;
    private TMP_Text yetersizBakiyeUyariText;
    private Coroutine yetersizBakiyeCoroutine;

    [Header("Ekstra Butonlar")]
    public GameObject rusvetButonuObjesi;
    public GameObject bagisButonuObjesi;
    public GameObject anaMenuCikisButonuObjesi;

    [Header("Seçenek Butonları")]
    public GameObject hediyeButonu;  // 1: Hediye/SMS Butonu (Button_Hediye)
    public GameObject bankaButonu;   // 2: Banka/Kredi Butonu (Button_Banka)
    public GameObject polisButonu;   // 3: Polis Butonu (Button_Polis)
    [Tooltip("İşaretlenirse seçtiğiniz buton da kaybolur. İşaretlenmezse sadece basmadığınız diğer iki buton yok olur.")]
    public bool secilenButonDaGizlensin = false;

    [Header("Sıralama Ayarı")]
    public int suankiKurbanSirasi = 0; // Kaçıncı kurbanda olduğumuzu tutar

    [Header("Yeni Mekanikler")]
    public TMP_InputField miktarInput;

    [Header("Giriş Paneli")]
    public GameObject miktarGirisPaneli;

    [Header("Sonuç Ekranı")]
    public GameObject devamEtButonu;

    [Header("Ana Paneller")]
    public GameObject anaMenuGrubu;
    public GameObject oyunIciGrubu;
    public GameObject rehberGrubu;

    // Cache - GC optimizasyonu için
    private float sonPara = -1f;
    private float sonMutluluk = -1f;
    private float sonRisk = -1f;
    private int sonRusvet = -1;
    private int aktifSecilenYontem = 0; // 1: SMS, 2: Banka, 3: Polis
    private bool oyunBittiMi = false;

    void Awake()
    {
        AdayKurbanlariHazirla();
        AltinciKurbaniHazirla();
        KolayKurbanlariHazirla();
        HedefHafizasiniHazirla();
        ButonlariOtomatikBagla();
        VurduranTezcanPaneliniHazirla();
        KacakBahisPaneliniHazirla();
        UcuncuSeviyePanelleriniHazirla();
        DorduncuSeviyePanelleriniHazirla();
        BesinciSeviyeAskPanelleriniHazirla();
        GunSayaciVeSantajPanelleriniHazirla();
        AltinciSeviyeSorguPaneliniHazirla();
        AltinciSeviyeMarketEsyalariniHazirla();
        YedinciSeviyeCaylakPaneliniHazirla();
        SayginlikSecimPaneliniHazirla();
        PonziSisteminiHazirla();
        FinalPanelleriniHazirla();
        ArayuzMetinleriniVeDuzeniSabitle();
        OrjinalButonYazilariniKaydet();
    }

    void Start()
    {
        ButonlariOtomatikBagla();
        VurduranTezcanPaneliniHazirla();
        KacakBahisPaneliniHazirla();
        UcuncuSeviyePanelleriniHazirla();
        DorduncuSeviyePanelleriniHazirla();
        BesinciSeviyeAskPanelleriniHazirla();
        GunSayaciVeSantajPanelleriniHazirla();
        AltinciSeviyeSorguPaneliniHazirla();
        AltinciSeviyeMarketEsyalariniHazirla();
        YedinciSeviyeCaylakPaneliniHazirla();
        SayginlikSecimPaneliniHazirla();
        PonziSisteminiHazirla();
        FinalPanelleriniHazirla();
        HedefHafizasiniHazirla();
        ArayuzMetinleriniVeDuzeniSabitle();
        AnaMenuTestButonlariniHazirla();

        // Oyun başlar başlamaz ana menüyü aç
        if (anaMenuGrubu != null) anaMenuGrubu.SetActive(true);
        if (paraText != null && paraText.font != null) Tema.FontAta(paraText.font, null);
        AnaMenuKayitArayuzunuGuncelle();
        Tema.SahneyeKenarlikEkle(anaMenuGrubu, oyunIciGrubu, rehberGrubu);
        Tema.SahneyeButonStiliUygula(anaMenuGrubu, oyunIciGrubu, rehberGrubu);
        RiskYuzdeVeMutlulukBariniHazirla();
        Tema.BarStili(riskSlideri, riskSeviyesi, false);
        Tema.BarStili(mutlulukBari, mutluluk, true);
        atmosferAcik = PlayerPrefs.GetInt(PREF_ATMOSFER_ACIK, 1) == 1;
        Tema2Adim3Hazirla();
        SesYoneticisi.Baslat(transform);
        AyarlarVeDuraklatmaHazirla();
        RehberMetniniGuncelle();
        SesYoneticisi.MuzikGecis("muzik_menu");
        if (oyunIciGrubu != null) oyunIciGrubu.SetActive(false);
        if (rehberGrubu != null) rehberGrubu.SetActive(false);
        if (yakalandinPaneli != null) yakalandinPaneli.SetActive(false);
        if (kurbanSecimPaneli != null) kurbanSecimPaneli.SetActive(false);
        if (gizemliAdamPaneli != null) gizemliAdamPaneli.SetActive(false);
        if (envanterPaneli != null) envanterPaneli.SetActive(false);
        if (gizemliListePaneli != null) gizemliListePaneli.SetActive(false);
        if (envanterButonuObjesi != null) envanterButonuObjesi.SetActive(false);
        if (seviyeGecisPaneli != null) seviyeGecisPaneli.SetActive(false);
        if (vurduranTezcanPaneli != null) vurduranTezcanPaneli.SetActive(false);
        if (kacakBahisPaneli != null) kacakBahisPaneli.SetActive(false);
        if (kacakBahisButonuObjesi != null) kacakBahisButonuObjesi.SetActive(false);
        if (ikiliSecimPaneli != null) ikiliSecimPaneli.SetActive(false);
        if (bahaddinTelefonPaneli != null) bahaddinTelefonPaneli.SetActive(false);
        if (bahaddinGorusmePaneli != null) bahaddinGorusmePaneli.SetActive(false);
        if (kurbanProfilPaneli != null) kurbanProfilPaneli.SetActive(false);
        if (kurbanFotoButonuObjesi != null) kurbanFotoButonuObjesi.SetActive(false);
        if (bahaddinOlumHaberPaneli != null) bahaddinOlumHaberPaneli.SetActive(false);
        if (ersanSecilTanitimPaneli != null) ersanSecilTanitimPaneli.SetActive(false);
        if (yatirimFonuPaneli != null) yatirimFonuPaneli.SetActive(false);
        if (yatirimFonuButonuObjesi != null) yatirimFonuButonuObjesi.SetActive(false);
        if (ersanSecilSonucPaneli != null) ersanSecilSonucPaneli.SetActive(false);
        if (askTanismaPaneli != null) askTanismaPaneli.SetActive(false);
        if (kizArkadasBilgiPaneli != null) kizArkadasBilgiPaneli.SetActive(false);
        if (kizArkadasButonuObjesi != null) kizArkadasButonuObjesi.SetActive(false);
        if (gunSayaciObjesi != null) gunSayaciObjesi.SetActive(false);
        if (isimsizSantajPaneli != null) isimsizSantajPaneli.SetActive(false);
        if (santajOdeButonuObjesi != null) santajOdeButonuObjesi.SetActive(false);
        if (sorguPaneli != null) sorguPaneli.SetActive(false);
        if (caylakSecimPaneli != null) caylakSecimPaneli.SetActive(false);
        if (sayginlikSecimPaneli != null) sayginlikSecimPaneli.SetActive(false);
        if (ponziPaneli != null) ponziPaneli.SetActive(false);
        if (ponziButonuObjesi != null) ponziButonuObjesi.SetActive(false);
        if (sistemGuvenBarBg != null) sistemGuvenBarBg.SetActive(false);
        FinalPanelleriniGizle();

        UIGuncelle(true);
    }

    // Birbirine giren veya taşan tüm yazıları, anchor'ları ve panelleri otomatik olarak hizalar
    public void ArayuzMetinleriniVeDuzeniSabitle()
    {
        // 1. Diyalog Metni (Kurban_Bilgisi): Alt butonlar büyüdüğü için yukarıda temiz ve çakışmayan alanda konumlandır
        if (diyalogText != null)
        {
            RectTransform dRt = diyalogText.GetComponent<RectTransform>();
            if (dRt != null)
            {
                dRt.anchorMin = new Vector2(0.5f, 0.5f);
                dRt.anchorMax = new Vector2(0.5f, 0.5f);
                dRt.pivot = new Vector2(0.5f, 0.5f);
                dRt.anchoredPosition = new Vector2(-15f, 44f);
                dRt.sizeDelta = new Vector2(370f, 146f);
            }
            diyalogText.enableAutoSizing = true;
            diyalogText.fontSizeMin = 9f;
            diyalogText.fontSizeMax = 13f;
            diyalogText.overflowMode = TextOverflowModes.Truncate;
        }

        // 2. Sağ Yan Menü (Risk Slider, Para, Mutluluk, Ekipman/Yorgunluk, Rüşvet, Bağış, Envanter, Market): Alt satıra kayıp birbirine girmesini önle
        if (riskSlideri != null)
        {
            RectTransform rRt = riskSlideri.GetComponent<RectTransform>();
            if (rRt != null)
            {
                rRt.anchorMin = new Vector2(0.5f, 0.5f);
                rRt.anchorMax = new Vector2(0.5f, 0.5f);
                rRt.pivot = new Vector2(0.5f, 0.5f);
                rRt.anchoredPosition = new Vector2(260f, 166f);
                rRt.sizeDelta = new Vector2(145f, 16f);
            }
        }

        if (paraText != null)
        {
            RectTransform pRt = paraText.GetComponent<RectTransform>();
            if (pRt != null)
            {
                pRt.anchorMin = new Vector2(0.5f, 0.5f);
                pRt.anchorMax = new Vector2(0.5f, 0.5f);
                pRt.pivot = new Vector2(0.5f, 0.5f);
                pRt.anchoredPosition = new Vector2(280f, 141f);
                pRt.sizeDelta = new Vector2(195f, 22f);
            }
            paraText.enableAutoSizing = true;
            paraText.fontSizeMin = 10f;
            paraText.fontSizeMax = 14f;
            paraText.textWrappingMode = TextWrappingModes.NoWrap;
            paraText.overflowMode = TextOverflowModes.Truncate;
        }

        if (mutlulukText != null)
        {
            RectTransform mRt = mutlulukText.GetComponent<RectTransform>();
            if (mRt != null)
            {
                mRt.anchorMin = new Vector2(0.5f, 0.5f);
                mRt.anchorMax = new Vector2(0.5f, 0.5f);
                mRt.pivot = new Vector2(0.5f, 0.5f);
                mRt.anchoredPosition = new Vector2(280f, 118f);
                mRt.sizeDelta = new Vector2(195f, 20f);
            }
            mutlulukText.enableAutoSizing = true;
            mutlulukText.fontSizeMin = 10f;
            mutlulukText.fontSizeMax = 14f;
            mutlulukText.textWrappingMode = TextWrappingModes.NoWrap;
            mutlulukText.overflowMode = TextOverflowModes.Truncate;
        }

        if (ekipmanDurumText != null)
        {
            RectTransform eRt = ekipmanDurumText.GetComponent<RectTransform>();
            if (eRt != null)
            {
                eRt.anchorMin = new Vector2(0.5f, 0.5f);
                eRt.anchorMax = new Vector2(0.5f, 0.5f);
                eRt.pivot = new Vector2(0.5f, 0.5f);
                eRt.anchoredPosition = new Vector2(280f, 54f);
                eRt.sizeDelta = new Vector2(206f, 70f);
            }
            ekipmanDurumText.enableAutoSizing = true;
            ekipmanDurumText.fontSizeMin = 6.5f;
            ekipmanDurumText.fontSizeMax = 11f;
            ekipmanDurumText.overflowMode = TextOverflowModes.Truncate;
        }

        if (rusvetText != null)
        {
            RectTransform rtRt = rusvetText.GetComponent<RectTransform>();
            if (rtRt != null)
            {
                rtRt.anchorMin = new Vector2(0.5f, 0.5f);
                rtRt.anchorMax = new Vector2(0.5f, 0.5f);
                rtRt.pivot = new Vector2(0.5f, 0.5f);
                rtRt.anchoredPosition = new Vector2(-257.79f, 108f);
                rtRt.sizeDelta = new Vector2(109.3836f, 27.932f);
            }
            rusvetText.enableAutoSizing = true;
            rusvetText.fontSizeMin = 10f;
            rusvetText.fontSizeMax = 13f;
            rusvetText.textWrappingMode = TextWrappingModes.NoWrap;
        }

        if (rusvetButonuObjesi != null)
        {
            RectTransform rbRt = rusvetButonuObjesi.GetComponent<RectTransform>();
            if (rbRt != null)
            {
                rbRt.anchorMin = new Vector2(0.5f, 0.5f);
                rbRt.anchorMax = new Vector2(0.5f, 0.5f);
                rbRt.pivot = new Vector2(0.5f, 0.5f);
                rbRt.anchoredPosition = new Vector2(-353.6f, 115.5f);
                rbRt.sizeDelta = new Vector2(82.2269f, 22.8648f);
            }
            TMP_Text rbTmp = rusvetButonuObjesi.GetComponentInChildren<TMP_Text>();
            if (rbTmp != null)
            {
                rbTmp.enableAutoSizing = true;
                rbTmp.fontSizeMin = 8f;
                rbTmp.fontSizeMax = 12f;
            }
        }

        if (bagisButonuObjesi != null)
        {
            RectTransform bbRt = bagisButonuObjesi.GetComponent<RectTransform>();
            if (bbRt != null)
            {
                bbRt.anchorMin = new Vector2(0.5f, 0.5f);
                bbRt.anchorMax = new Vector2(0.5f, 0.5f);
                bbRt.pivot = new Vector2(0.5f, 0.5f);
                bbRt.anchoredPosition = new Vector2(-353.6f, 89.8f);
                bbRt.sizeDelta = new Vector2(82.2269f, 22.8648f);
            }
            TMP_Text bbTmp = bagisButonuObjesi.GetComponentInChildren<TMP_Text>();
            if (bbTmp != null)
            {
                bbTmp.enableAutoSizing = true;
                bbTmp.fontSizeMin = 8f;
                bbTmp.fontSizeMax = 12f;
            }
        }

        if (envanterButonuObjesi != null)
        {
            RectTransform envRt = envanterButonuObjesi.GetComponent<RectTransform>();
            if (envRt != null)
            {
                envRt.anchorMin = new Vector2(0.5f, 0.5f);
                envRt.anchorMax = new Vector2(0.5f, 0.5f);
                envRt.pivot = new Vector2(0.5f, 0.5f);
                envRt.anchoredPosition = new Vector2(280f, -88f);
                envRt.sizeDelta = new Vector2(190f, 28f);
            }
            TMP_Text envTmp = envanterButonuObjesi.GetComponentInChildren<TMP_Text>();
            if (envTmp != null)
            {
                envTmp.enableAutoSizing = true;
                envTmp.fontSizeMin = 9f;
                envTmp.fontSizeMax = 12.5f;
            }
        }

        if (kurbanPaneli != null)
        {
            Transform marketBtnT = kurbanPaneli.transform.Find("Market");
            if (marketBtnT != null)
            {
                RectTransform mkRt = marketBtnT.GetComponent<RectTransform>();
                if (mkRt != null)
                {
                    mkRt.anchorMin = new Vector2(0.5f, 0.5f);
                    mkRt.anchorMax = new Vector2(0.5f, 0.5f);
                    mkRt.pivot = new Vector2(0.5f, 0.5f);
                    mkRt.anchoredPosition = new Vector2(280f, -120f);
                    mkRt.sizeDelta = new Vector2(190f, 28f);
                }
                TMP_Text mkTmp = marketBtnT.GetComponentInChildren<TMP_Text>();
                if (mkTmp != null)
                {
                    mkTmp.enableAutoSizing = true;
                    mkTmp.fontSizeMin = 9f;
                    mkTmp.fontSizeMax = 12.5f;
                }
            }

            // Sağ altta Market butonunun hemen altında "Ana Menüye Çık" butonu
            if (anaMenuCikisButonuObjesi == null)
            {
                Transform cikisT = kurbanPaneli.transform.Find("Button_AnaMenuCikis");
                if (cikisT != null)
                {
                    anaMenuCikisButonuObjesi = cikisT.gameObject;
                }
                else
                {
                    anaMenuCikisButonuObjesi = new GameObject("Button_AnaMenuCikis", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                    anaMenuCikisButonuObjesi.transform.SetParent(kurbanPaneli.transform, false);

                    Tema.ButonStili2(anaMenuCikisButonuObjesi.GetComponent<Button>(), Tema.Rol.Tehlike);

                    GameObject cTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                    cTxtGo.transform.SetParent(anaMenuCikisButonuObjesi.transform, false);
                    var ctRt = cTxtGo.GetComponent<RectTransform>();
                    ctRt.anchorMin = Vector2.zero;
                    ctRt.anchorMax = Vector2.one;
                    ctRt.offsetMin = new Vector2(4f, 2f);
                    ctRt.offsetMax = new Vector2(-4f, -2f);

                    var ctTmp = cTxtGo.GetComponent<TextMeshProUGUI>();
                    ctTmp.enableAutoSizing = true;
                    ctTmp.fontSizeMin = 9f;
                    ctTmp.fontSizeMax = 12.5f;
                    ctTmp.alignment = TextAlignmentOptions.Center;
                    ctTmp.color = Tema.AnaYazi;
                    ctTmp.text = "<b>Ana Menüye Çık</b>";
                }
            }
            if (anaMenuCikisButonuObjesi != null)
            {
                var cRt = anaMenuCikisButonuObjesi.GetComponent<RectTransform>();
                if (cRt != null)
                {
                    cRt.anchorMin = new Vector2(0.5f, 0.5f);
                    cRt.anchorMax = new Vector2(0.5f, 0.5f);
                    cRt.pivot = new Vector2(0.5f, 0.5f);
                    cRt.anchoredPosition = new Vector2(280f, -152f);
                    cRt.sizeDelta = new Vector2(190f, 28f);
                }
                Button cb = anaMenuCikisButonuObjesi.GetComponent<Button>();
                if (cb != null)
                {
                    cb.onClick = new Button.ButtonClickedEvent();
                    cb.onClick.AddListener(AnaMenuyeDon);
                }
            }
        }

        if (kacakBahisButonuObjesi != null)
        {
            RectTransform kbRt = kacakBahisButonuObjesi.GetComponent<RectTransform>();
            if (kbRt != null)
            {
                kbRt.anchorMin = new Vector2(0.5f, 0.5f);
                kbRt.anchorMax = new Vector2(0.5f, 0.5f);
                kbRt.pivot = new Vector2(0.5f, 0.5f);
                kbRt.anchoredPosition = new Vector2(280f, -56f);
                kbRt.sizeDelta = new Vector2(190f, 28f);
            }
        }

        // 3. MiktarGirisPaneli: Açıldığında arkasındaki Kurban_Bilgisi ile Bilgi-Text'in üst üste binmesini önle
        if (miktarGirisPaneli != null)
        {
            RectTransform mgRt = miktarGirisPaneli.GetComponent<RectTransform>();
            if (mgRt != null)
            {
                mgRt.anchorMin = new Vector2(0.5f, 0.5f);
                mgRt.anchorMax = new Vector2(0.5f, 0.5f);
                mgRt.pivot = new Vector2(0.5f, 0.5f);
                mgRt.anchoredPosition = new Vector2(-42f, -108f);
                mgRt.sizeDelta = new Vector2(430f, 124f);
            }

            // Tema 2.0 köşeli koyu opak arka plan kartı
            Image mgImg = miktarGirisPaneli.GetComponent<Image>();
            if (mgImg == null) mgImg = miktarGirisPaneli.AddComponent<Image>();
            Tema.PanelStili2(miktarGirisPaneli, Tema.Kenarlik);

            Transform bilgiT = miktarGirisPaneli.transform.Find("Bilgi-Text")
                ?? miktarGirisPaneli.transform.Find("Miktar_Input/Bilgi-Text");
            if (bilgiT != null)
            {
                if (bilgiT.parent != miktarGirisPaneli.transform)
                    bilgiT.SetParent(miktarGirisPaneli.transform, false);

                RectTransform btRt = bilgiT.GetComponent<RectTransform>();
                if (btRt != null)
                {
                    btRt.anchorMin = new Vector2(0.5f, 0.5f);
                    btRt.anchorMax = new Vector2(0.5f, 0.5f);
                    btRt.pivot = new Vector2(0.5f, 0.5f);
                    btRt.anchoredPosition = new Vector2(0f, 32f);
                    btRt.sizeDelta = new Vector2(406f, 44f);
                }
                TMP_Text btTmp = bilgiT.GetComponent<TMP_Text>();
                if (btTmp != null)
                {
                    btTmp.enableAutoSizing = true;
                    btTmp.fontSizeMin = 8f;
                    btTmp.fontSizeMax = 12f;
                    btTmp.alignment = TextAlignmentOptions.Center;
                    btTmp.overflowMode = TextOverflowModes.Truncate;
                }
            }

            if (miktarInput != null)
            {
                RectTransform miRt = miktarInput.GetComponent<RectTransform>();
                if (miRt != null)
                {
                    miRt.anchorMin = new Vector2(0.5f, 0.5f);
                    miRt.anchorMax = new Vector2(0.5f, 0.5f);
                    miRt.pivot = new Vector2(0.5f, 0.5f);
                    miRt.anchoredPosition = new Vector2(-88f, -26f);
                    miRt.sizeDelta = new Vector2(215f, 36f);
                }
                Image miImg = miktarInput.GetComponent<Image>();
                if (miImg != null) miImg.color = Tema.Zemin;
                Tema.KenarlikEkle(miktarInput.gameObject, Tema.SolukYazi);
            }

            Transform opBtnT = miktarGirisPaneli.transform.Find("Operasyona_Basla_Button");
            if (opBtnT != null)
            {
                RectTransform obRt = opBtnT.GetComponent<RectTransform>();
                if (obRt != null)
                {
                    obRt.anchorMin = new Vector2(0.5f, 0.5f);
                    obRt.anchorMax = new Vector2(0.5f, 0.5f);
                    obRt.pivot = new Vector2(0.5f, 0.5f);
                    obRt.anchoredPosition = new Vector2(115f, -26f);
                    obRt.sizeDelta = new Vector2(175f, 36f);
                }
                Button opBtn = opBtnT.GetComponent<Button>();
                if (opBtn != null) Tema.ButonStili2(opBtn, Tema.Rol.Normal);
                TMP_Text obTmp = opBtnT.GetComponentInChildren<TMP_Text>();
                if (obTmp != null)
                {
                    obTmp.enableAutoSizing = true;
                    obTmp.fontSizeMin = 8f;
                    obTmp.fontSizeMax = 13f;
                }
            }
        }

        // 4. Devam Et Butonu ve Seçenek Butonları: Diyalog kutusuyla çakışmayacak şekilde alt bölgeye yerleştir
        if (devamEtButonu != null)
        {
            RectTransform dBtnRt = devamEtButonu.GetComponent<RectTransform>();
            if (dBtnRt != null)
            {
                dBtnRt.anchorMin = new Vector2(0.5f, 0.5f);
                dBtnRt.anchorMax = new Vector2(0.5f, 0.5f);
                dBtnRt.pivot = new Vector2(0.5f, 0.5f);
                dBtnRt.anchoredPosition = new Vector2(-42f, -110f);
                dBtnRt.sizeDelta = new Vector2(220f, 44f);
            }
        }

        // 5. Sahnedeki eski kullanılmayan "Button" yazılı hayalet butonları tamamen kapat
        if (kurbanPaneli != null)
        {
            string[] eskiButonlar = { "Button_DüsükRisk", "Button_OrtaRisk", "Button_YüksekRisk" };
            foreach (string eb in eskiButonlar)
            {
                Transform ebT = kurbanPaneli.transform.Find(eb);
                if (ebT != null) ebT.gameObject.SetActive(false);
            }
        }
    }

    // Ana menüde son eklenen özellikleri tek tıkla test etme butonlarını sağ alt köşede düzenli bir kutuda hazırlar
    public void AnaMenuTestButonlariniHazirla()
    {
        if (anaMenuGrubu == null) return;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // Oyna_Button'u şablon olarak tercih et (Rehber_Button altında Bilgi_Panel olabileceği için)
        Button[] menuButonlari = anaMenuGrubu.GetComponentsInChildren<Button>(true);
        Button sablonBtn = null;
        foreach (var b in menuButonlari)
        {
            if (b.name == "Oyna_Button")
            {
                sablonBtn = b;
                break;
            }
        }
        if (sablonBtn == null)
        {
            foreach (var b in menuButonlari)
            {
                if (b.name == "Rehber_Button")
                {
                    sablonBtn = b;
                    break;
                }
            }
        }
        if (sablonBtn == null) return;

        Transform btnParent = sablonBtn.transform.parent;

        // Eski dağınık test butonları varsa temizle veya düzenli hizala
        string[] testBtnAdlari = { "Test_ServetBey_Button", "Test_GizemliAdam_Button", "Test_IkinciSeviye_Button", "Test_VurduranTezcan_Button", "Test_KacakBahis_Button", "Test_UcuncuSeviye_Button", "Test_BahaddinUman_Button", "Test_DorduncuSeviye_Button", "Test_FonSonAdim_Button", "Test_BesinciSeviyeAsk_Button", "Test_DefnePaneli_Button", "Test_IsimsizSantaj_Button", "Test_AltinciSeviyeSorgu_Button", "Test_SporEnerji_Button", "Test_YedinciSeviyeCaylak_Button", "Test_SayginlikSecim_Button", "Test_PonziSistemi_Button", "Test_DokuzuncuSeviyeTv_Button", "Test_OnuncuSeviyeFinal_Button" };
        string[] testBtnYazilari = {
            "<b>T1: 6. Hedef (Servet Bey)</b>",
            "<b>T2: Gizemli Adam & Envanter</b>",
            "<b>T3: 2. Seviye (3 Hat)</b>",
            "<b>T4: Vurduran Tezcan</b>",
            "<b>T5: Kurban Listesi & Bahis</b>",
            "<b>T6: 3. Seviye (Gün & 2'li)</b>",
            "<b>T7: Mafya Bahaddin Uman</b>",
            "<b>T8: 4. Seviye (Ersan Fonu)</b>",
            "<b>T9: Fon 10. Adım (5. Sv)</b>",
            "<b>T10: 5. Sv (Aşk & 7 Diy.)</b>",
            "<b>T11: Defne Paneli (Şüphe)</b>",
            "<b>T12: Defne+7G (Şantaj)</b>",
            "<b>T13: 6. Sv (Polis Sorgusu)</b>",
            "<b>T14: 6. Sv (Spor & Enerji)</b>",
            "<b>T15: 7. Sv (3 Çaylak)</b>",
            "<b>T16: 25 Kurban (Holding/Kulüp)</b>",
            "<b>T17: 8. Sv (Ponzi Sistemi)</b>",
            "<b>T18: 9. Sv (TV Programı)</b>",
            "<b>T19: 10. Sv (Büyük Final)</b>"
        };
        Color[] testBtnRenkleri = {
            new Color(1f, 0.78f, 0.2f, 1f),
            new Color(0.25f, 0.9f, 0.55f, 1f),
            new Color(0.45f, 0.78f, 1f, 1f),
            new Color(1f, 0.45f, 0.45f, 1f),
            new Color(0.85f, 0.55f, 1f, 1f),
            new Color(1f, 0.62f, 0.25f, 1f),
            new Color(0.95f, 0.25f, 0.35f, 1f),
            new Color(0.20f, 0.85f, 0.75f, 1f),
            new Color(1f, 0.85f, 0.30f, 1f),
            new Color(1f, 0.45f, 0.75f, 1f),
            new Color(0.92f, 0.32f, 0.62f, 1f),
            new Color(0.82f, 0.16f, 0.16f, 1f),
            new Color(0.22f, 0.48f, 0.88f, 1f),
            new Color(0.18f, 0.72f, 0.42f, 1f),
            new Color(0.95f, 0.55f, 0.15f, 1f),
            new Color(0.98f, 0.82f, 0.22f, 1f),
            new Color(0.68f, 0.25f, 0.92f, 1f),
            new Color(0.16f, 0.68f, 0.96f, 1f),
            new Color(0.98f, 0.20f, 0.20f, 1f)
        };
        UnityEngine.Events.UnityAction[] testAksiyonlari = {
            TestAltinciHedefeAtla,
            TestSonEklenenKismaAtla,
            TestIkinciSeviyeHazirAtla,
            TestVurduranTezcanAtla,
            TestKacakBahisAtla,
            TestUcuncuSeviyeAtla,
            TestBahaddinUmanAtla,
            TestDorduncuSeviyeAtla,
            TestYatirimFonuSonAdimAtla,
            TestBesinciSeviyeAskAtla,
            TestDefnePaneliAtla,
            TestIsimsizSantajAtla,
            TestAltinciSeviyeSorguAtla,
            TestSporVeEnerjiAtla,
            TestYedinciSeviyeCaylakAtla,
            TestSayginlikSecimAtla,
            TestSekizinciSeviyePonziAtla,
            TestDokuzuncuSeviyeTvAtla,
            TestOnuncuSeviyeFinalAtla
        };

        for (int i = 0; i < testBtnAdlari.Length; i++)
        {
            Transform mevcut = btnParent.Find(testBtnAdlari[i]);
            GameObject btnGo = mevcut != null ? mevcut.gameObject : Instantiate(sablonBtn.gameObject, btnParent);
            btnGo.name = testBtnAdlari[i];

            // Şablondan gelen fazladan alt paneller varsa temizle (sadece Text kalsın)
            for (int c = btnGo.transform.childCount - 1; c >= 0; c--)
            {
                Transform child = btnGo.transform.GetChild(c);
                if (child.GetComponent<TMP_Text>() == null)
                {
                    Destroy(child.gameObject);
                }
            }

            var rt = btnGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            // Sağ bölgede 2 düzenli sütun (10 + 9 buton)
            int col = i / 10;
            int row = i % 10;
            rt.anchoredPosition = new Vector2(142f + (col * 164f), 74f - (row * 18.5f));
            rt.sizeDelta = new Vector2(158f, 16f);

            var tmp = btnGo.GetComponentInChildren<TMP_Text>();
            if (tmp != null)
            {
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin = 6.5f;
                tmp.fontSizeMax = 9.5f;
                tmp.overflowMode = TextOverflowModes.Truncate;
                tmp.text = testBtnYazilari[i];
            }

            var img = btnGo.GetComponent<Image>();
            if (img != null) img.color = testBtnRenkleri[i];

            var bComp = btnGo.GetComponent<Button>();
            bComp.onClick = new Button.ButtonClickedEvent();
            bComp.onClick.AddListener(testAksiyonlari[i]);
        }

        // Rehber paneli açıldığında her zaman test butonlarının üstünde görünsün
        if (rehberGrubu != null)
        {
            rehberGrubu.transform.SetAsLastSibling();
        }
#else
        // Release build: Sahneye önceden kaydedilmiş Test_*_Button objeleri varsa gizle ve kaldır
        Button[] mevcutButonlar = anaMenuGrubu.GetComponentsInChildren<Button>(true);
        foreach (var b in mevcutButonlar)
        {
            if (b != null && b.name.StartsWith("Test_") && b.name.EndsWith("_Button"))
            {
                b.gameObject.SetActive(false);
                Destroy(b.gameObject);
            }
        }
#endif
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    // Tek tıkla 6. Hedef (Servet Bey) aşamasına bol parayla atlar
    public void TestAltinciHedefeAtla()
    {
        OyunuBaslat();
        testModuAktif = true;
        para = 1050000f; // Lüks marketteki Ev ve Arabayı da test edebilmek için
        vpnKilidiAcildi = true;
        suankiKurbanSirasi = 5;
        UIGuncelle(true);
        AltinciKurbanaGec();
    }

    // Tek tıkla doğrudan Gizemli Adam Teklifi, Envanter, Lüks Market ve 10'lu Liste kısmına atlar
    public void TestSonEklenenKismaAtla()
    {
        OyunuBaslat();
        testModuAktif = true;
        para = 1050000f; // Lüks marketteki Ev (20.000) ve Araba (1.000.000) test edilebilsin
        vpnKilidiAcildi = true;
        luksMarketAcildi = true;
        suankiKurbanSirasi = 6;
        UIGuncelle(true);

        // Gizemli Adam teklif ekranını aç
        GizemliAdamPaneliniAc();
    }

    // Tek tıkla doğrudan 2. Seviye (Çoklu Hedef İdare Etme & Yorgunluk Sistemi) aşamasına atlar
    public void TestIkinciSeviyeHazirAtla()
    {
        OyunuBaslat();
        testModuAktif = true;
        para = 1050000f;
        vpnKilidiAcildi = true;
        GizemliAdamTeklifiniKabulEt();
        for (int i = 0; i < 5; i++)
        {
            kolayKurbanTamamlandi[i] = true;
        }
        YeniKurbanGetir();
    }

    // Tek tıkla doğrudan son 5 hedef bittiğinde gelen Şehrin Eşkiyası Vurduran Tezcan ekranına atlar
    public void TestVurduranTezcanAtla()
    {
        OyunuBaslat();
        testModuAktif = true;
        para = 800000f;
        vpnKilidiAcildi = true;
        GizemliAdamTeklifiniKabulEt();
        ikinciSeviyeGosterildi = true;
        ikinciSeviyeAktif = true;
        vurduranTezcanOlayiYasandi = false;
        for (int i = 0; i < 10; i++)
        {
            kolayKurbanTamamlandi[i] = true;
        }
        UIGuncelle(true);
        YeniKurbanGetir();
    }

    // Tek tıkla doğrudan Vurduran Tezcan sonrası Kaçak Bahis Sitesi Kurma & 20 Kişilik Kurban Listesi aşamasına atlar
    public void TestKacakBahisAtla()
    {
        OyunuBaslat();
        testModuAktif = true;
        para = 200000f; // Sunucu (25.000), Ekipman (50.000) ve Reklam (100.000) adımlarını test edebilmek için
        vpnKilidiAcildi = true;
        GizemliAdamTeklifiniKabulEt();
        ikinciSeviyeGosterildi = true;
        ikinciSeviyeAktif = true;
        VurduranTezcanTeklifiniKabulEt();
    }

    // Tek tıkla 20 kişilik Kurban Listesinin tamamlandığı ve "3. SEVİYE" geçiş yazısının ekrana geldiği kısma atlar
    public void TestUcuncuSeviyeAtla()
    {
        OyunuBaslat();
        testModuAktif = true;
        para = 680000f; // 750.000 TL Bahaddin Uman eşiğine yakın başla ki 2'li seçim ve Gün sistemini test edebilesin
        vpnKilidiAcildi = true;
        GizemliAdamTeklifiniKabulEt();
        ikinciSeviyeGosterildi = true;
        ikinciSeviyeAktif = true;
        VurduranTezcanTeklifiniKabulEt();
        para = 680000f;
        for (int i = 0; i < 10; i++)
        {
            kurbanListesiYedekGeldi[i] = true;
            kolayKurbanTamamlandi[i] = true;
        }
        tamamlananKurbanListesiSayisi = TOPLAM_KURBAN_LISTESI_HEDEFI;
        ucuncuSeviyeGosterildi = false;
        YeniKurbanGetir();
    }

    // Tek tıkla doğrudan 750.000 TL eşiğine ulaşılıp Mafya Babası Bahaddin Uman'ın aradığı kısma atlar
    public void TestBahaddinUmanAtla()
    {
        OyunuBaslat();
        testModuAktif = true;
        vpnKilidiAcildi = true;
        GizemliAdamTeklifiniKabulEt();
        ikinciSeviyeGosterildi = true;
        ikinciSeviyeAktif = true;
        VurduranTezcanTeklifiniKabulEt();
        ucuncuSeviyeGosterildi = true;
        ucuncuSeviyeAktif = true;
        suankiGun = 1;
        gunIcindeTamamlananKurban = 0;
        para = BAHADDIN_UMAN_PARA_ESIGI;
        bahaddinUmanAradi = false;
        bahaddinUmanAnlasmali = false;
        UIGuncelle(true);
        BahaddinUmanTelefonPaneliniAc();
    }

    // Tek tıkla doğrudan 1.500.000 TL eşiğinin aşıldığı 4. Seviye (Bahaddin Uman'ın Ölümü + Ersan Seçil 10 Adımlı Yatırım Fonu) aşamasına atlar
    public void TestDorduncuSeviyeAtla()
    {
        OyunuBaslat();
        testModuAktif = true;
        vpnKilidiAcildi = true;
        GizemliAdamTeklifiniKabulEt();
        ikinciSeviyeGosterildi = true;
        ikinciSeviyeAktif = true;
        VurduranTezcanTeklifiniKabulEt();
        ucuncuSeviyeGosterildi = true;
        ucuncuSeviyeAktif = true;
        bahaddinUmanAradi = true;
        bahaddinUmanAnlasmali = true;
        kacakBahisSitesiKuruldu = true;
        UcuncuSeviyeKurbanListesiniDoldur();
        para = 1600000f; // 1.500.000 TL eşiği aşıldı -> 4. Seviye başlar!
        dorduncuSeviyeGosterildi = false;
        dorduncuSeviyeAktif = false;
        UIGuncelle(true);
        UcuncuSeviyeAkisiniYonet();
    }

    // Tek tıkla doğrudan Yatırım Fonu'nda sadece 10. adımın kaldığı yere (yeterli parayla) atlar
    public void TestYatirimFonuSonAdimAtla()
    {
        OyunuBaslat();
        testModuAktif = true;
        vpnKilidiAcildi = true;
        GizemliAdamTeklifiniKabulEt();
        ikinciSeviyeGosterildi = true;
        ikinciSeviyeAktif = true;
        VurduranTezcanTeklifiniKabulEt();
        ucuncuSeviyeGosterildi = true;
        ucuncuSeviyeAktif = true;
        bahaddinUmanAradi = true;
        bahaddinUmanAnlasmali = true;
        dorduncuSeviyeGosterildi = true;
        dorduncuSeviyeAktif = true;
        bahaddinUmanOldu = true;
        kacakBahisCoktu = true;
        kacakBahisSitesiKuruldu = false;
        yatirimFonuAcildi = true;
        yatirimFonuAdimIndex = 9; // İlk 9 adım tamamlandı, sadece 10. adım kaldı!
        fonaYatirilanToplamPara = 5000000f;
        dorduncuSeviyeBitti = false;
        besinciSeviyeAktif = false;
        UcuncuSeviyeKurbanListesiniDoldur();
        para = 1200000f; // 10. adım (1.000.000 TL) için fazlasıyla yeterli para!
        DorduncuSeviyePanelleriniHazirla();
        UIGuncelle(true);
        EnvanterGuncelle();
        YatirimFonuPaneliAcKapat(true);
    }

    // Tek tıkla doğrudan 5. Seviye toparlanma sonrası "Bir Kadınla Tanıştın ve Aşık Oldun" (7 Diyalog) aşamasına atlar
    public void TestBesinciSeviyeAskAtla()
    {
        OyunuBaslat();
        testModuAktif = true;
        vpnKilidiAcildi = true;
        GizemliAdamTeklifiniKabulEt();
        ikinciSeviyeGosterildi = true;
        ikinciSeviyeAktif = true;
        VurduranTezcanTeklifiniKabulEt();
        ucuncuSeviyeGosterildi = true;
        ucuncuSeviyeAktif = true;
        bahaddinUmanAradi = true;
        bahaddinUmanAnlasmali = true;
        dorduncuSeviyeGosterildi = true;
        dorduncuSeviyeAktif = true;
        bahaddinUmanOldu = true;
        kacakBahisCoktu = true;
        kacakBahisSitesiKuruldu = false;
        yatirimFonuAcildi = true;
        yatirimFonuAdimIndex = 10;
        fonaYatirilanToplamPara = 6000000f;
        dorduncuSeviyeBitti = true;
        besinciSeviyeAktif = true;
        besinciSeviyeToparlanmaTamamlandi = true;
        askTanismaGosterildi = true;
        UcuncuSeviyeKurbanListesiniDoldur();
        para = 250000f;
        mutluluk = 45f;
        riskSeviyesi = 25f;
        DorduncuSeviyePanelleriniHazirla();
        BesinciSeviyeAskPanelleriniHazirla();
        UIGuncelle(true);
        AskTanismaPaneliniAc();
    }

    // Tek tıkla doğrudan Defne tavlanmış halde, Defne'nin Mutluluk & Şüphe barları + 3 Etkinlik paneline atlar
    public void TestDefnePaneliAtla()
    {
        TestBesinciSeviyeAskAtla();
        testModuAktif = true;
        kizArkadasTavlamaAktif = false;
        kizArkadasTavlandi = true;
        defneBaslangicGunu = suankiGun;
        defneMutluluk = 60f;
        defneSuphe = 55f; // Şüphe biraz yüksek başlasın ki etkinliklerle düşürmeyi test edebilesin
        BesinciSeviyeAskPanelleriniHazirla();
        GunSayaciVeSantajPanelleriniHazirla();
        UIGuncelle(true);
        KizArkadasPaneliAcKapat(true);
    }

    // Tek tıkla Defne oyuna girdikten tam 7 gün sonraya (İsimsiz Numara Şantajı - 1.55x para & 20 gün süre) atlar
    public void TestIsimsizSantajAtla()
    {
        TestDefnePaneliAtla();
        testModuAktif = true;
        defneBaslangicGunu = 1;
        suankiGun = 8; // Defne girdikten tam 7 gün sonra!
        para = 400000f; // 1.55 katı = 620.000 TL istenecek!
        isimsizSantajBasladi = false;
        isimsizSantajOdendi = false;
        UIGuncelle(true);
        UcuncuSeviyeAkisiniYonet();
    }

    // Tek tıkla 6. Seviyeye geçip 1. Polis Sorgusunu (4 Diyalog) başlatır
    public void TestAltinciSeviyeSorguAtla()
    {
        TestIsimsizSantajAtla();
        testModuAktif = true;
        isimsizSantajBasladi = true;
        isimsizSantajOdendi = true;
        altinciSeviyeAktif = true;
        sorguGecirmeSayisi = 0;
        sorguAktif = false;
        riskSeviyesi = 85f;
        AltinciSeviyeSorguPaneliniHazirla();
        UIGuncelle(true);
        YakalanmaSorgusu();
    }

    // Tek tıkla 6. Seviyeye geçip Spora Git & Enerji İçeceği marketini bol parayla açar
    public void TestSporVeEnerjiAtla()
    {
        TestIsimsizSantajAtla();
        testModuAktif = true;
        isimsizSantajBasladi = true;
        isimsizSantajOdendi = true;
        altinciSeviyeAktif = true;
        para = 500000f;
        mutluluk = 60f;
        riskSeviyesi = 25f;
        defneSuphe = 65f;
        toplamSporSayisi = 3; // 1 kez daha spora gidince 4 olur -> günde 2 Defne eventi açılır!
        bugunEnerjiIcecegiBonusEvent = 0;
        bugunYapilanDefneEventSayisi = 0;
        AltinciSeviyeMarketEsyalariniHazirla();
        UIGuncelle(true);
        MarketAcKapat(true);
    }

    // Tek tıkla doğrudan 7. Seviye (3 Çaylak Profili Seçimi) ekranına atlar
    public void TestYedinciSeviyeCaylakAtla()
    {
        TestSporVeEnerjiAtla();
        testModuAktif = true;
        altinciSeviyeTamamlananKurban = 6;
        yedinciSeviyeGosterildi = false;
        yedinciSeviyeAktif = false;
        secilenCaylakIndex = 0;
        YedinciSeviyeCaylakPaneliniHazirla();
        UIGuncelle(true);
        if (Application.isPlaying)
        {
            yedinciSeviyeGosterildi = true;
            StartCoroutine(YedinciSeviyeGecisRoutine());
        }
        else
        {
            yedinciSeviyeGosterildi = true;
            yedinciSeviyeAktif = true;
            CaylakSecimPaneliniAc();
        }
    }
#endif

    private void OyunDurumunuVePanelleriSifirla()
    {
        StopAllCoroutines();
        testModuAktif = false;
        yetersizBakiyeCoroutine = null;
        if (yetersizBakiyeUyariObjesi != null) yetersizBakiyeUyariObjesi.SetActive(false);
        para = 0f;
        mutluluk = 100f;
        riskSeviyesi = 0f;
        rusvetSayisi = 0;
        gunIcindeBagisSayisi = 0;
        bagisSifirlamaKurbanSayaci = 0;
        oyunBittiMi = false;
        vpnAlindi = false;
        sesDegistiriciAlindi = false;
        vpnKilidiAcildi = false;
        altinciKurbandaMiyiz = false;
        cokAdimliAsamaIndex = 0;
        luksMarketAcildi = false;
        evAlindi = false;
        arabaAlindi = false;
        sonLuksMutlulukGunu = 1;
        gizemliAdamAnlasmasiYapildi = false;
        kolayKurbanlarModu = false;
        envanterAcildi = false;
        ikinciSeviyeGosterildi = false;
        ikinciSeviyeAktif = false;
        vurduranTezcanOlayiYasandi = false;
        kurbanListesiModuAktif = false;
        kurbanListesiYedekGeldi = new bool[10];
        tamamlananKurbanListesiSayisi = 0;
        ucuncuSeviyeGosterildi = false;
        ucuncuSeviyeAktif = false;
        dorduncuSeviyeGosterildi = false;
        dorduncuSeviyeAktif = false;
        bahaddinUmanOldu = false;
        kacakBahisCoktu = false;
        yatirimFonuAcildi = false;
        yatirimFonuAdimIndex = 0;
        fonaYatirilanToplamPara = 0f;
        dorduncuSeviyeBitti = false;
        besinciSeviyeAktif = false;
        besinciSeviyeToparlanmaTamamlandi = false;
        askTanismaGosterildi = false;
        kizArkadasTavlamaAktif = false;
        kizArkadasTavlandi = false;
        kizArkadasAsamaIndex = 0;
        defneMutluluk = 70f;
        defneSuphe = 15f;
        defneBaslangicGunu = -1;
        isimsizSantajBasladi = false;
        isimsizSantajOdendi = false;
        santajSonGun = 0;
        santajIstenenMiktar = 0f;
        altinciSeviyeAktif = false;
        sorguGecirmeSayisi = 0;
        sorguAktif = false;
        sorguAdimIndex = 0;
        toplamSporSayisi = 0;
        bugunEnerjiIcecegiBonusEvent = 0;
        bugunYapilanDefneEventSayisi = 0;
        altinciSeviyeTamamlananKurban = 0;
        yedinciSeviyeGosterildi = false;
        yedinciSeviyeAktif = false;
        secilenCaylakIndex = 0;
        SayginlikDurumunuSifirla();
        PonziDurumunuSifirla();
        FinalDurumunuSifirla();
        suankiGun = 1;
        gunIcindeTamamlananKurban = 0;
        bahaddinUmanAradi = false;
        bahaddinUmanAnlasmali = false;
        sonMafyaGorusmeGunu = 0;
        mafyaGoreviAktif = false;
        mafyaHedefKurban = null;
        mafyaHedefTutar = 0f;
        mafyaPazarlikYuzdesi = 50;
        mafyaPazarlikDenemeSayisi = 0;
        ucuncuSeviyeTekliHedefAktif = false;
        ucuncuSeviyeKurbanAdimIndex = 0;
        kullanilmisKurbanIsimleri.Clear();
        benzersizKurbanSayaci = 0;
        kacakBahisOzelligiAcildi = false;
        bahisSunucuAlindi = false;
        bahisEkipmanAlindi = false;
        bahisReklamAlindi = false;
        kacakBahisSitesiKuruldu = false;
        yorgunluk = 0f;
        suankiSeciliSlot = -1;
        AktifSlotlariSifirla();
        hedefHafizasi = new AktifHedefSlotu[10];
        HedefHafizasiniHazirla();
        kolayKurbanlar = null;
        KolayKurbanlariHazirla();
        vpnKalanKurban = 0;
        sesDegistiriciKalanKurban = 0;
        sonGelistirmeBildirimi = "";
        suankiKurbanSirasi = 0;

        if (anaMenuGrubu != null) anaMenuGrubu.SetActive(false);
        if (oyunIciGrubu != null)
        {
            oyunIciGrubu.SetActive(true);
            Transform opMerkezi = oyunIciGrubu.transform.Find("Operasyon_Merkezi");
            if (opMerkezi != null) opMerkezi.gameObject.SetActive(true);
            Tema.SahneyeKenarlikEkle(anaMenuGrubu, oyunIciGrubu, rehberGrubu);
            Tema.SahneyeButonStiliUygula(anaMenuGrubu, oyunIciGrubu, rehberGrubu);
            Tema2Adim3Hazirla();
        }
        if (kurbanPaneli != null) kurbanPaneli.SetActive(true);
        if (anaMenuCikisButonuObjesi != null) anaMenuCikisButonuObjesi.SetActive(true);
        if (rusvetButonuObjesi != null) rusvetButonuObjesi.SetActive(true);
        if (bagisButonuObjesi != null) bagisButonuObjesi.SetActive(true);
        if (rusvetText != null) rusvetText.gameObject.SetActive(true);
        if (yakalandinPaneli != null) yakalandinPaneli.SetActive(false);
        if (marketPaneli != null) marketPaneli.SetActive(false);
        if (kurbanSecimPaneli != null) kurbanSecimPaneli.SetActive(false);
        if (gizemliAdamPaneli != null) gizemliAdamPaneli.SetActive(false);
        if (envanterPaneli != null) envanterPaneli.SetActive(false);
        if (gizemliListePaneli != null) gizemliListePaneli.SetActive(false);
        if (envanterButonuObjesi != null) envanterButonuObjesi.SetActive(false);
        if (seviyeGecisPaneli != null) seviyeGecisPaneli.SetActive(false);
        if (vurduranTezcanPaneli != null) vurduranTezcanPaneli.SetActive(false);
        if (kacakBahisPaneli != null) kacakBahisPaneli.SetActive(false);
        if (kacakBahisButonuObjesi != null) kacakBahisButonuObjesi.SetActive(false);
        if (ikiliSecimPaneli != null) ikiliSecimPaneli.SetActive(false);
        if (bahaddinTelefonPaneli != null) bahaddinTelefonPaneli.SetActive(false);
        if (bahaddinGorusmePaneli != null) bahaddinGorusmePaneli.SetActive(false);
        if (kurbanProfilPaneli != null) kurbanProfilPaneli.SetActive(false);
        if (kurbanFotoButonuObjesi != null) kurbanFotoButonuObjesi.SetActive(false);
        if (bahaddinOlumHaberPaneli != null) bahaddinOlumHaberPaneli.SetActive(false);
        if (ersanSecilTanitimPaneli != null) ersanSecilTanitimPaneli.SetActive(false);
        if (yatirimFonuPaneli != null) yatirimFonuPaneli.SetActive(false);
        if (yatirimFonuButonuObjesi != null) yatirimFonuButonuObjesi.SetActive(false);
        if (ersanSecilSonucPaneli != null) ersanSecilSonucPaneli.SetActive(false);
        if (askTanismaPaneli != null) askTanismaPaneli.SetActive(false);
        if (kizArkadasBilgiPaneli != null) kizArkadasBilgiPaneli.SetActive(false);
        if (kizArkadasButonuObjesi != null) kizArkadasButonuObjesi.SetActive(false);
        if (gunSayaciObjesi != null) gunSayaciObjesi.SetActive(false);
        if (isimsizSantajPaneli != null) isimsizSantajPaneli.SetActive(false);
        if (santajOdeButonuObjesi != null) santajOdeButonuObjesi.SetActive(false);
        if (sorguPaneli != null) sorguPaneli.SetActive(false);
        if (caylakSecimPaneli != null) caylakSecimPaneli.SetActive(false);
        if (sayginlikSecimPaneli != null) sayginlikSecimPaneli.SetActive(false);
        if (ponziPaneli != null) ponziPaneli.SetActive(false);
        if (ponziButonuObjesi != null) ponziButonuObjesi.SetActive(false);
        if (sistemGuvenBarBg != null) sistemGuvenBarBg.SetActive(false);
        FinalPanelleriniGizle();
        if (cokluSlotBarObjesi != null) cokluSlotBarObjesi.SetActive(false);
    }

    public void OyunuBaslat()
    {
        OyunDurumunuVePanelleriSifirla();
        SesYoneticisi.MuzikGecis("muzik_oyun");
        UIGuncelle(true);
        YeniKurbanGetir();
    }

    public void RehberAcKapat(bool durum)
    {
        if (rehberGrubu != null)
        {
            if (durum)
            {
                RehberMetniniGuncelle();
                rehberGrubu.transform.SetAsLastSibling();
            }
            rehberGrubu.SetActive(durum);
        }
        else
        {
            Debug.LogError("Rehber grubu kutusu GameManager'da atanmamış!");
        }
    }

    private void RehberMetniniGuncelle()
    {
        if (rehberGrubu == null) return;

        Transform txtT = rehberGrubu.transform.Find("Bilgi_Panel/Text (TMP)");
        TMP_Text rehberTmp = txtT != null ? txtT.GetComponent<TMP_Text>() : null;
        if (rehberTmp == null)
        {
            TMP_Text[] tumTmp = rehberGrubu.GetComponentsInChildren<TMP_Text>(true);
            for (int i = 0; i < tumTmp.Length; i++)
            {
                if (tumTmp[i] != null && tumTmp[i].GetComponentInParent<Button>() == null)
                {
                    rehberTmp = tumTmp[i];
                    break;
                }
            }
        }
        if (rehberTmp == null) return;

        RectTransform rt = rehberTmp.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, 34f);
            rt.sizeDelta = new Vector2(720f, 440f);
        }

        Tema.MetinStili(rehberTmp, false);
        rehberTmp.color = Tema.AnaYazi;
        rehberTmp.enableAutoSizing = true;
        rehberTmp.fontSizeMin = 10f;
        rehberTmp.fontSizeMax = 13.5f;
        rehberTmp.alignment = TextAlignmentOptions.TopLeft;
        rehberTmp.textWrappingMode = TextWrappingModes.Normal;
        rehberTmp.overflowMode = TextOverflowModes.Truncate;
        rehberTmp.raycastTarget = false;
        rehberTmp.text =
            "<color=#33FF66><b>[ CHEAT TYCOON // OPERASYON REHBERİ ]</b></color>\n" +
            "<color=#2E9E4F>Bu oyun tamamen kurgusal bir strateji ve karar simülasyonudur; gerçek hayatta dolandırıcılık suçtur.</color>\n\n" +
            "<color=#FFB000><b>1. NASIL OYNANIR?</b></color>\n" +
            "- Her kurbanın konuşmasını, profilini ve zayıf noktasını dikkatle oku; üç yöntemden (<b>Hediye/SMS</b>, <b>Banka/Kredi</b>, <b>Polis/Savcı</b>) en uygun olanını seç.\n" +
            "- Kurbanı ikna ettiğinde isteyeceğin tutarı belirle. Kurbanın bütçesini aşırı zorlarsan şüphelenir ve işlem başarısız olur.\n\n" +
            "<color=#FFB000><b>2. RİSK, MUTLULUK VE SAYGINLIK</b></color>\n" +
            "- <b>Risk:</b> Yanlış seçim ve açgözlü talepler riski artırır. Risk yükseldikçe yakalanma sorgusu ihtimali artar; <b>Rüşvet</b> ile riski düşürebilirsin.\n" +
            "- <b>Mutluluk:</b> %0'a düşerse oyunu kaybedersin. <b>Bağış</b>, <b>Lüks Market</b> (Ev/Araba) ve <b>Defne</b> etkinlikleriyle mutluluğunu dengede tut.\n" +
            "- <b>Saygınlık:</b> İlerleyen seviyelerde bağışlarla yükselir ve final aşamalarının kilidini açar.\n\n" +
            "<color=#FFB000><b>3. GELİŞİM, EKİP VE 10 SEVİYELİK HİKAYE</b></color>\n" +
            "- <b>Market & Envanter:</b> VPN, Ses Değiştirici, Kurban Listesi ve Kaçak Bahis gibi araçlarla operasyonlarını güçlendir.\n" +
            "- <b>Çoklu Hat:</b> 2. seviyeden itibaren aynı anda 3 hedefe kadar yönetebilir; ileri seviyelerde mafya pazarlığı, yatırım fonu, çaylak ekibi, Ponzi sistemi ve canlı TV sınavıyla büyük finale ulaşabilirsin.\n\n" +
            "<color=#33E0E0><b>4. KONTROLLER VE KAYIT</b></color>\n" +
            "- <b>ESC:</b> Oyunu duraklatır; ses, tam ekran ve tarama çizgileri ayarlarına erişebilirsin.\n" +
            "- <b>Otomatik Kayıt:</b> İlerlemen kritik noktalarda otomatik kaydedilir; ana menüdeki <b>Devam Et</b> ile kaldığın yerden sürdürebilirsin.";
    }

    void Update()
    {
        if (atmosferKatmaniObjesi != null && atmosferKatmaniObjesi.activeSelf != atmosferAcik)
            atmosferKatmaniObjesi.SetActive(atmosferAcik);
        if (atmosferMenuObjesi != null && atmosferMenuObjesi.activeSelf != atmosferAcik)
            atmosferMenuObjesi.SetActive(atmosferAcik);

        AyarlarVeDuraklatmaGuncelle();
        if (oyunDuraklatildi)
        {
            Tema2Adim3Guncelle();
            return;
        }

        if (oyunBittiMi || (anaMenuGrubu != null && anaMenuGrubu.activeSelf))
        {
            if (portreCerceveObjesi != null && portreCerceveObjesi.activeSelf)
                portreCerceveObjesi.SetActive(false);
            return;
        }

        mutluluk = Mathf.Clamp(mutluluk, 0, 100);
        riskSeviyesi = Mathf.Clamp(riskSeviyesi, 0, 100);

        UIGuncelle(false);
        Tema2Adim3Guncelle();

        // Mutluluk %0 kontrolü (Delirdin!)
        if (mutluluk <= 0)
        {
            DelirdinSonu();
        }
    }

    public void AtmosferDurumunuAyarla(bool acik)
    {
        atmosferAcik = acik;
        PlayerPrefs.SetInt(PREF_ATMOSFER_ACIK, acik ? 1 : 0);
        PlayerPrefs.Save();
        if (atmosferKatmaniObjesi != null)
            atmosferKatmaniObjesi.SetActive(atmosferAcik);
        if (atmosferMenuObjesi != null)
            atmosferMenuObjesi.SetActive(atmosferAcik);
    }

    private void Tema2Adim3Hazirla()
    {
        // 1) Diyalog kutusu köşeli çerçevesi (Kurban_Bilgisi kardeşi, 1 alt sibling; Kurban_Bilgisi konum/boyutuna dokunmaz)
        if (kurbanPaneli != null && diyalogText != null)
        {
            Transform mevcutDiy = kurbanPaneli.transform.Find("Diyalog_Cerceve_ArkaPlan");
            if (mevcutDiy != null)
            {
                diyalogCerceveObjesi = mevcutDiy.gameObject;
            }
            else
            {
                diyalogCerceveObjesi = new GameObject("Diyalog_Cerceve_ArkaPlan", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                diyalogCerceveObjesi.transform.SetParent(kurbanPaneli.transform, false);
            }

            RectTransform dRt = diyalogCerceveObjesi.GetComponent<RectTransform>();
            dRt.anchorMin = new Vector2(0.5f, 0.5f);
            dRt.anchorMax = new Vector2(0.5f, 0.5f);
            dRt.pivot = new Vector2(0.5f, 0.5f);
            dRt.anchoredPosition = new Vector2(-15f, 42f);
            dRt.sizeDelta = new Vector2(390f, 168f);

            Tema.PanelStili2(diyalogCerceveObjesi, Tema.Kenarlik);
            Image dBg = diyalogCerceveObjesi.GetComponent<Image>();
            if (dBg != null)
            {
                dBg.color = Tema.Zemin;
                dBg.raycastTarget = false;
            }

            int diyIdx = diyalogText.transform.GetSiblingIndex();
            int cerIdx = diyalogCerceveObjesi.transform.GetSiblingIndex();
            if (cerIdx > diyIdx)
                diyalogCerceveObjesi.transform.SetSiblingIndex(diyIdx);

            // Üst sekme etiketi: "DIALOG_SESSION // ID: XX"
            Transform sekmeT = diyalogCerceveObjesi.transform.Find("Diyalog_Sekme_Text");
            GameObject sekmeGo = sekmeT != null ? sekmeT.gameObject : new GameObject("Diyalog_Sekme_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            if (sekmeT == null) sekmeGo.transform.SetParent(diyalogCerceveObjesi.transform, false);
            RectTransform sRt = sekmeGo.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0.5f, 0.5f);
            sRt.anchorMax = new Vector2(0.5f, 0.5f);
            sRt.pivot = new Vector2(0.5f, 0.5f);
            sRt.anchoredPosition = new Vector2(0f, 91f);
            sRt.sizeDelta = new Vector2(366f, 14f);
            diyalogSekmeText = sekmeGo.GetComponent<TextMeshProUGUI>();
            Tema.MetinStili(diyalogSekmeText, false);
            diyalogSekmeText.color = Tema.SolukYazi;
            diyalogSekmeText.enableAutoSizing = true;
            diyalogSekmeText.fontSizeMin = 7.5f;
            diyalogSekmeText.fontSizeMax = 9f;
            diyalogSekmeText.alignment = TextAlignmentOptions.Left;
            diyalogSekmeText.raycastTarget = false;
            sonSekmeId = -1;

            // Alt-sol yanıp sönen imleç: "> _" (Kurban_Bilgisi metnini asla değiştirmez)
            Transform imlecT = diyalogCerceveObjesi.transform.Find("Diyalog_Imlec_Text");
            GameObject imlecGo = imlecT != null ? imlecT.gameObject : new GameObject("Diyalog_Imlec_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            if (imlecT == null) imlecGo.transform.SetParent(diyalogCerceveObjesi.transform, false);
            RectTransform iRt = imlecGo.GetComponent<RectTransform>();
            iRt.anchorMin = new Vector2(0.5f, 0.5f);
            iRt.anchorMax = new Vector2(0.5f, 0.5f);
            iRt.pivot = new Vector2(0.5f, 0.5f);
            iRt.anchoredPosition = new Vector2(-166f, -77f);
            iRt.sizeDelta = new Vector2(42f, 12f);
            diyalogImlecText = imlecGo.GetComponent<TextMeshProUGUI>();
            Tema.MetinStili(diyalogImlecText, true);
            diyalogImlecText.color = Tema.AnaYazi;
            diyalogImlecText.fontSize = 9f;
            diyalogImlecText.alignment = TextAlignmentOptions.Left;
            diyalogImlecText.raycastTarget = false;
            diyalogImlecText.text = "> _";
            sonImlecFazi = -1;
        }

        // 2) Karar kartı üst-sol köşe etiketleri: [01], [02], [03]
        KartNumaraEtiketiEkle(hediyeButonu, "[01]");
        KartNumaraEtiketiEkle(bankaButonu, "[02]");
        KartNumaraEtiketiEkle(polisButonu, "[03]");

        // 3) Atmosfer katmanı (Oyun_Panel en üst sibling, tam ekran, raycastTarget=false)
        if (oyunIciGrubu != null)
        {
            Transform mevcutAtm = oyunIciGrubu.transform.Find("Atmosfer_Katmani");
            if (mevcutAtm != null)
            {
                atmosferKatmaniObjesi = mevcutAtm.gameObject;
            }
            else
            {
                atmosferKatmaniObjesi = new GameObject("Atmosfer_Katmani", typeof(RectTransform));
                atmosferKatmaniObjesi.transform.SetParent(oyunIciGrubu.transform, false);
                RectTransform aRt = atmosferKatmaniObjesi.GetComponent<RectTransform>();
                aRt.anchorMin = Vector2.zero;
                aRt.anchorMax = Vector2.one;
                aRt.offsetMin = Vector2.zero;
                aRt.offsetMax = Vector2.zero;

                GameObject scanGo = new GameObject("Tarama_Cizgileri", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                scanGo.transform.SetParent(atmosferKatmaniObjesi.transform, false);
                RectTransform scRt = scanGo.GetComponent<RectTransform>();
                scRt.anchorMin = Vector2.zero; scRt.anchorMax = Vector2.one;
                scRt.offsetMin = Vector2.zero; scRt.offsetMax = Vector2.zero;
                Image scImg = scanGo.GetComponent<Image>();
                scImg.sprite = TemaSprite.TaramaCizgisiSprite;
                scImg.type = Image.Type.Tiled;
                scImg.color = new Color(Tema.AnaYazi.r, Tema.AnaYazi.g, Tema.AnaYazi.b, Tema.TARAMA_ALFA);
                scImg.raycastTarget = false;

                GameObject vigGo = new GameObject("Vinyet", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                vigGo.transform.SetParent(atmosferKatmaniObjesi.transform, false);
                RectTransform vRt = vigGo.GetComponent<RectTransform>();
                vRt.anchorMin = Vector2.zero; vRt.anchorMax = Vector2.one;
                vRt.offsetMin = Vector2.zero; vRt.offsetMax = Vector2.zero;
                Image vImg = vigGo.GetComponent<Image>();
                vImg.sprite = TemaSprite.VinyetSprite;
                vImg.type = Image.Type.Simple;
                vImg.color = Color.white;
                vImg.raycastTarget = false;
            }

            atmosferKatmaniObjesi.transform.SetAsLastSibling();
            atmosferKatmaniObjesi.SetActive(atmosferAcik);
        }

        // 4) Portre Çerçevesi (Tek birleşik portre kartı: X[-396,-282], Y[-55,+75] — Button_KurbanFoto görseli gizlenir, tıklama Portre_Cerceve'den yapılır)
        if (kurbanPaneli != null)
        {
            if (kurbanFotoButonuObjesi != null)
            {
                Image kfImg = kurbanFotoButonuObjesi.GetComponent<Image>();
                if (kfImg != null) { kfImg.color = new Color(0f, 0f, 0f, 0f); kfImg.raycastTarget = false; }
                for (int c = 0; c < kurbanFotoButonuObjesi.transform.childCount; c++)
                    kurbanFotoButonuObjesi.transform.GetChild(c).gameObject.SetActive(false);
            }

            Transform mevcutPortre = kurbanPaneli.transform.Find("Portre_Cerceve");
            if (mevcutPortre != null)
            {
                portreCerceveObjesi = mevcutPortre.gameObject;
            }
            else
            {
                portreCerceveObjesi = new GameObject("Portre_Cerceve", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                portreCerceveObjesi.transform.SetParent(kurbanPaneli.transform, false);
            }

            RectTransform pRt = portreCerceveObjesi.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(0.5f, 0.5f);
            pRt.anchorMax = new Vector2(0.5f, 0.5f);
            pRt.pivot = new Vector2(0.5f, 0.5f);
            pRt.anchoredPosition = new Vector2(-339f, 10f);
            pRt.sizeDelta = new Vector2(114f, 130f);

            portreButonu = portreCerceveObjesi.GetComponent<Button>();
            if (portreButonu == null) portreButonu = portreCerceveObjesi.AddComponent<Button>();
            Tema.PanelStili2(portreCerceveObjesi, Tema.Kenarlik);
            Image pBg = portreCerceveObjesi.GetComponent<Image>();
            if (pBg != null) { pBg.color = Color.white; pBg.raycastTarget = true; }
            ColorBlock pcb = portreButonu.colors;
            pcb.normalColor = Tema.Zemin;
            pcb.highlightedColor = Tema.ButonHover;
            pcb.pressedColor = Tema.ButonPressed;
            pcb.selectedColor = Tema.ButonHover;
            pcb.disabledColor = Tema.Zemin;
            pcb.colorMultiplier = 1f;
            portreButonu.colors = pcb;
            portreButonu.onClick = new Button.ButtonClickedEvent();
            portreButonu.onClick.AddListener(() => KurbanProfilPenceresiniAcKapat(true));

            Transform peT = portreCerceveObjesi.transform.Find("Portre_Etiket_Text");
            GameObject peGo = peT != null ? peT.gameObject : new GameObject("Portre_Etiket_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            if (peT == null) peGo.transform.SetParent(portreCerceveObjesi.transform, false);
            RectTransform peRt = peGo.GetComponent<RectTransform>();
            peRt.anchorMin = new Vector2(0.5f, 0.5f); peRt.anchorMax = new Vector2(0.5f, 0.5f); peRt.pivot = new Vector2(0.5f, 0.5f);
            peRt.anchoredPosition = new Vector2(0f, 56.5f);
            peRt.sizeDelta = new Vector2(104f, 11f);
            TextMeshProUGUI peTmp = peGo.GetComponent<TextMeshProUGUI>();
            Tema.MetinStili(peTmp, false);
            peTmp.color = Tema.SolukYazi;
            peTmp.enableAutoSizing = true; peTmp.fontSizeMin = 6f; peTmp.fontSizeMax = 7.5f;
            peTmp.alignment = TextAlignmentOptions.Center;
            peTmp.raycastTarget = false;
            peTmp.text = "[ FOTOGRAF // TARGET_ID ]";

            Transform psT = portreCerceveObjesi.transform.Find("Portre_Siluet");
            GameObject psGo = psT != null ? psT.gameObject : new GameObject("Portre_Siluet", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            if (psT == null) psGo.transform.SetParent(portreCerceveObjesi.transform, false);
            RectTransform psRt = psGo.GetComponent<RectTransform>();
            psRt.anchorMin = new Vector2(0.5f, 0.5f); psRt.anchorMax = new Vector2(0.5f, 0.5f); psRt.pivot = new Vector2(0.5f, 0.5f);
            psRt.anchoredPosition = new Vector2(0f, 7f);
            psRt.sizeDelta = new Vector2(84f, 84f);
            portreSiluetImage = psGo.GetComponent<Image>();
            portreSiluetImage.type = Image.Type.Simple;
            portreSiluetImage.preserveAspect = true;
            portreSiluetImage.raycastTarget = false;

            // Portre alanı üzerine kırpılmış tarama çizgisi overlay'i (PORTRE_TARAMA_ALFA = 0.06)
            Transform pScanT = psGo.transform.Find("Portre_Tarama");
            GameObject pScanGo = pScanT != null ? pScanT.gameObject : new GameObject("Portre_Tarama", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            if (pScanT == null) pScanGo.transform.SetParent(psGo.transform, false);
            RectTransform pScanRt = pScanGo.GetComponent<RectTransform>();
            pScanRt.anchorMin = Vector2.zero; pScanRt.anchorMax = Vector2.one;
            pScanRt.offsetMin = Vector2.zero; pScanRt.offsetMax = Vector2.zero;
            Image pScanImg = pScanGo.GetComponent<Image>();
            pScanImg.sprite = TemaSprite.TaramaCizgisiSprite;
            pScanImg.type = Image.Type.Tiled;
            pScanImg.color = new Color(Tema.AnaYazi.r, Tema.AnaYazi.g, Tema.AnaYazi.b, PORTRE_TARAMA_ALFA);
            pScanImg.raycastTarget = false;

            // Gerçek PNG yüklendiğinde de 4 köşe tarama işaretlerini koruyan katman
            Transform pKoseT = psGo.transform.Find("Portre_KoseIsaret");
            GameObject pKoseGo = pKoseT != null ? pKoseT.gameObject : new GameObject("Portre_KoseIsaret", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            if (pKoseT == null) pKoseGo.transform.SetParent(psGo.transform, false);
            RectTransform pKoseRt = pKoseGo.GetComponent<RectTransform>();
            pKoseRt.anchorMin = Vector2.zero; pKoseRt.anchorMax = Vector2.one;
            pKoseRt.offsetMin = Vector2.zero; pKoseRt.offsetMax = Vector2.zero;
            Image pKoseImg = pKoseGo.GetComponent<Image>();
            pKoseImg.sprite = TemaSprite.ButonCerceveSprite;
            pKoseImg.type = Image.Type.Sliced;
            pKoseImg.color = new Color(Tema.AnaYazi.r, Tema.AnaYazi.g, Tema.AnaYazi.b, 0.65f);
            pKoseImg.raycastTarget = false;

            Transform paT = portreCerceveObjesi.transform.Find("Portre_Ad_Text");
            GameObject paGo = paT != null ? paT.gameObject : new GameObject("Portre_Ad_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            if (paT == null) paGo.transform.SetParent(portreCerceveObjesi.transform, false);
            RectTransform paRt = paGo.GetComponent<RectTransform>();
            paRt.anchorMin = new Vector2(0.5f, 0.5f); paRt.anchorMax = new Vector2(0.5f, 0.5f); paRt.pivot = new Vector2(0.5f, 0.5f);
            paRt.anchoredPosition = new Vector2(0f, -43f);
            paRt.sizeDelta = new Vector2(104f, 14f);
            portreAdText = paGo.GetComponent<TextMeshProUGUI>();
            Tema.MetinStili(portreAdText, false);
            portreAdText.color = Tema.AnaYazi;
            portreAdText.enableAutoSizing = true; portreAdText.fontSizeMin = 7f; portreAdText.fontSizeMax = 10f;
            portreAdText.alignment = TextAlignmentOptions.Center;
            portreAdText.overflowMode = TextOverflowModes.Truncate;
            portreAdText.raycastTarget = false;
            sonPortreAd = null;

            Transform pdT = portreCerceveObjesi.transform.Find("Portre_Detay_Text");
            GameObject pdGo = pdT != null ? pdT.gameObject : new GameObject("Portre_Detay_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            if (pdT == null) pdGo.transform.SetParent(portreCerceveObjesi.transform, false);
            RectTransform pdRt = pdGo.GetComponent<RectTransform>();
            pdRt.anchorMin = new Vector2(0.5f, 0.5f); pdRt.anchorMax = new Vector2(0.5f, 0.5f); pdRt.pivot = new Vector2(0.5f, 0.5f);
            pdRt.anchoredPosition = new Vector2(0f, -57f);
            pdRt.sizeDelta = new Vector2(104f, 12f);
            portreDetayText = pdGo.GetComponent<TextMeshProUGUI>();
            Tema.MetinStili(portreDetayText, false);
            portreDetayText.color = Tema.SolukYazi;
            portreDetayText.enableAutoSizing = true; portreDetayText.fontSizeMin = 6.5f; portreDetayText.fontSizeMax = 8f;
            portreDetayText.alignment = TextAlignmentOptions.Center;
            portreDetayText.raycastTarget = false;
            portreDetayText.text = "[ DETAYLI BILGI > ]";
        }

        // 5) Ana Menü alt etiketi ("// SYSTEM ONLINE") + Ana Menü Atmosfer Katmanı
        if (anaMenuGrubu != null)
        {
            Canvas[] menuCanvaslar = anaMenuGrubu.GetComponentsInChildren<Canvas>(true);
            Transform baslikCanvas = null;
            Transform enUstCanvas = null;
            for (int i = 0; i < menuCanvaslar.Length; i++)
            {
                if (menuCanvaslar[i] == null) continue;
                enUstCanvas = menuCanvaslar[i].transform;
                TMP_Text t = menuCanvaslar[i].GetComponentInChildren<TMP_Text>(true);
                if (t != null && t.text != null && t.text.Contains("CHEAT TYCOON"))
                    baslikCanvas = menuCanvaslar[i].transform;
            }

            if (baslikCanvas != null)
            {
                Transform altT = baslikCanvas.Find("Menu_AltEtiket_Text");
                GameObject altGo = altT != null ? altT.gameObject : new GameObject("Menu_AltEtiket_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                if (altT == null) altGo.transform.SetParent(baslikCanvas, false);
                RectTransform aRt = altGo.GetComponent<RectTransform>();
                aRt.anchorMin = new Vector2(0.5f, 0.5f); aRt.anchorMax = new Vector2(0.5f, 0.5f); aRt.pivot = new Vector2(0.5f, 0.5f);
                aRt.anchoredPosition = new Vector2(-28f, 114f);
                aRt.sizeDelta = new Vector2(260f, 16f);
                TextMeshProUGUI aTmp = altGo.GetComponent<TextMeshProUGUI>();
                Tema.MetinStili(aTmp, false);
                aTmp.color = Tema.SolukYazi;
                aTmp.enableAutoSizing = true; aTmp.fontSizeMin = 8f; aTmp.fontSizeMax = 11f;
                aTmp.alignment = TextAlignmentOptions.Center;
                aTmp.raycastTarget = false;
                aTmp.text = "// SYSTEM ONLINE";
            }

            if (enUstCanvas != null)
            {
                Transform mAtm = enUstCanvas.Find("Atmosfer_Katmani_Menu");
                if (mAtm != null)
                {
                    atmosferMenuObjesi = mAtm.gameObject;
                }
                else
                {
                    atmosferMenuObjesi = new GameObject("Atmosfer_Katmani_Menu", typeof(RectTransform));
                    atmosferMenuObjesi.transform.SetParent(enUstCanvas, false);
                    RectTransform mRt = atmosferMenuObjesi.GetComponent<RectTransform>();
                    mRt.anchorMin = Vector2.zero; mRt.anchorMax = Vector2.one;
                    mRt.offsetMin = Vector2.zero; mRt.offsetMax = Vector2.zero;

                    GameObject scanGo = new GameObject("Tarama_Cizgileri", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    scanGo.transform.SetParent(atmosferMenuObjesi.transform, false);
                    RectTransform scRt = scanGo.GetComponent<RectTransform>();
                    scRt.anchorMin = Vector2.zero; scRt.anchorMax = Vector2.one;
                    scRt.offsetMin = Vector2.zero; scRt.offsetMax = Vector2.zero;
                    Image scImg = scanGo.GetComponent<Image>();
                    scImg.sprite = TemaSprite.TaramaCizgisiSprite;
                    scImg.type = Image.Type.Tiled;
                    scImg.color = new Color(Tema.AnaYazi.r, Tema.AnaYazi.g, Tema.AnaYazi.b, Tema.TARAMA_ALFA);
                    scImg.raycastTarget = false;

                    GameObject vigGo = new GameObject("Vinyet", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    vigGo.transform.SetParent(atmosferMenuObjesi.transform, false);
                    RectTransform vRt = vigGo.GetComponent<RectTransform>();
                    vRt.anchorMin = Vector2.zero; vRt.anchorMax = Vector2.one;
                    vRt.offsetMin = Vector2.zero; vRt.offsetMax = Vector2.zero;
                    Image vImg = vigGo.GetComponent<Image>();
                    vImg.sprite = TemaSprite.VinyetSprite;
                    vImg.type = Image.Type.Simple;
                    vImg.color = Color.white;
                    vImg.raycastTarget = false;
                }
                atmosferMenuObjesi.transform.SetAsLastSibling();
                atmosferMenuObjesi.SetActive(atmosferAcik);
            }
        }
    }

    private void KartNumaraEtiketiEkle(GameObject butonGo, string etiket)
    {
        if (butonGo == null) return;
        Transform mevcut = butonGo.transform.Find("Kart_No_Etiket");
        GameObject go = mevcut != null ? mevcut.gameObject : new GameObject("Kart_No_Etiket", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        if (mevcut == null) go.transform.SetParent(butonGo.transform, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 0f);
        rt.anchoredPosition = new Vector2(2f, 2f);
        rt.sizeDelta = new Vector2(40f, 14f);

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        Tema.MetinStili(tmp, false);
        tmp.color = Tema.SolukYazi;
        tmp.fontSize = 8f;
        tmp.alignment = TextAlignmentOptions.BottomLeft;
        tmp.raycastTarget = false;
        tmp.text = etiket;
    }

    private void Tema2Adim3Guncelle()
    {
        bool diyalogGorunur = diyalogText != null
            && diyalogText.gameObject.activeInHierarchy
            && !string.IsNullOrEmpty(diyalogText.text);

        if (diyalogSekmeText != null)
        {
            int guncelId = Mathf.Max(1, suankiKurbanSirasi + 1);
            if (guncelId != sonSekmeId)
            {
                sonSekmeId = guncelId;
                diyalogSekmeText.text = "DIALOG_SESSION // ID: " + guncelId.ToString("00");
            }
        }

        if (diyalogImlecText != null)
        {
            if (diyalogImlecText.gameObject.activeSelf != diyalogGorunur)
                diyalogImlecText.gameObject.SetActive(diyalogGorunur);

            if (diyalogGorunur)
            {
                int faz = ((int)(Time.unscaledTime * 2f)) % 2;
                if (faz != sonImlecFazi)
                {
                    sonImlecFazi = faz;
                    diyalogImlecText.text = faz == 0 ? "> _" : ">  ";
                }
            }
        }

        if (portreCerceveObjesi != null)
        {
            bool portreGorunur = diyalogGorunur && suankiKurban != null && kurbanPaneli != null && kurbanPaneli.activeInHierarchy;
            if (portreCerceveObjesi.activeSelf != portreGorunur)
                portreCerceveObjesi.SetActive(portreGorunur);

            if (portreGorunur)
            {
                bool detayAcik = kurbanFotoButonuObjesi != null && kurbanFotoButonuObjesi.activeSelf;
                if (portreButonu != null && portreButonu.interactable != detayAcik)
                    portreButonu.interactable = detayAcik;
                if (portreDetayText != null && portreDetayText.gameObject.activeSelf != detayAcik)
                    portreDetayText.gameObject.SetActive(detayAcik);

                if (portreSiluetImage != null)
                {
                    Sprite ozelVeyaHavuz = portreSpriteOverride != null
                        ? portreSpriteOverride
                        : TemaPortre.PortreGetir(suankiKurban.kurbanTanimi);
                    bool gercekPortre = ozelVeyaHavuz != null;
                    Sprite hedefSp = gercekPortre ? ozelVeyaHavuz : TemaSprite.SiluetSprite;
                    if (portreSiluetImage.sprite != hedefSp) portreSiluetImage.sprite = hedefSp;
                    portreSiluetImage.color = gercekPortre
                        ? Color.white
                        : new Color(Tema.AnaYazi.r, Tema.AnaYazi.g, Tema.AnaYazi.b, 0.35f);
                }
                if (portreAdText != null)
                {
                    string ad = !string.IsNullOrEmpty(suankiKurban.kurbanTanimi)
                        ? suankiKurban.kurbanTanimi.Split('(')[0].Trim()
                        : "";
                    if (ad != sonPortreAd)
                    {
                        sonPortreAd = ad;
                        portreAdText.text = ad;
                    }
                }
            }
        }
    }

    private void RiskEtiketiniHazirla()
    {
        if (kurbanPaneli == null) return;
        Transform mevcut = kurbanPaneli.transform.Find("Risk_Etiket_Text");
        if (mevcut != null)
        {
            riskEtiketText = mevcut.GetComponent<TextMeshProUGUI>();
            if (riskEtiketText != null) return;
        }

        GameObject go = new GameObject("Risk_Etiket_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(kurbanPaneli.transform, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(280f, 186f);
        rt.sizeDelta = new Vector2(185f, 18f);

        riskEtiketText = go.GetComponent<TextMeshProUGUI>();
        if (paraText != null && paraText.font != null) riskEtiketText.font = paraText.font;
        riskEtiketText.enableAutoSizing = true;
        riskEtiketText.fontSizeMin = 9f;
        riskEtiketText.fontSizeMax = 13f;
        riskEtiketText.alignment = TextAlignmentOptions.Left;
        riskEtiketText.color = Tema.AnaYazi;
        riskEtiketText.raycastTarget = false;
        riskEtiketText.textWrappingMode = TextWrappingModes.NoWrap;
        riskEtiketText.overflowMode = TextOverflowModes.Truncate;
    }

    private void RiskYuzdeVeMutlulukBariniHazirla()
    {
        if (kurbanPaneli == null) return;

        // 1) Risk yüzde etiketi (sağda "%25")
        if (riskYuzdeText == null)
        {
            Transform mevcut = kurbanPaneli.transform.Find("Risk_Yuzde_Text");
            GameObject go = mevcut != null ? mevcut.gameObject : new GameObject("Risk_Yuzde_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            if (mevcut == null) go.transform.SetParent(kurbanPaneli.transform, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(358f, 166f);
            rt.sizeDelta = new Vector2(44f, 18f);
            riskYuzdeText = go.GetComponent<TextMeshProUGUI>();
            Tema.MetinStili(riskYuzdeText, true);
            riskYuzdeText.enableAutoSizing = true;
            riskYuzdeText.fontSizeMin = 8f;
            riskYuzdeText.fontSizeMax = 12f;
            riskYuzdeText.alignment = TextAlignmentOptions.Left;
            riskYuzdeText.raycastTarget = false;
            riskYuzdeText.textWrappingMode = TextWrappingModes.NoWrap;
        }

        // 2) Mutluluk segmentli barı (MutlulukYazisi altında)
        if (mutlulukBari == null)
        {
            Transform mevcut = kurbanPaneli.transform.Find("Mutluluk_Bar");
            if (mevcut != null)
            {
                mutlulukBari = mevcut.GetComponent<Slider>();
            }
            else
            {
                GameObject barGo = new GameObject("Mutluluk_Bar", typeof(RectTransform), typeof(Slider));
                barGo.transform.SetParent(kurbanPaneli.transform, false);
                RectTransform sRt = barGo.GetComponent<RectTransform>();
                sRt.anchorMin = new Vector2(0.5f, 0.5f);
                sRt.anchorMax = new Vector2(0.5f, 0.5f);
                sRt.pivot = new Vector2(0.5f, 0.5f);
                sRt.anchoredPosition = new Vector2(260f, 99f);
                sRt.sizeDelta = new Vector2(145f, 16f);

                GameObject bgGo = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                bgGo.transform.SetParent(barGo.transform, false);
                RectTransform bgRt = bgGo.GetComponent<RectTransform>();
                bgRt.anchorMin = new Vector2(0f, 0.5f); bgRt.anchorMax = new Vector2(1f, 0.5f);
                bgRt.anchoredPosition = Vector2.zero; bgRt.sizeDelta = new Vector2(0f, 16f);
                bgGo.GetComponent<Image>().raycastTarget = false;

                GameObject faGo = new GameObject("Fill Area", typeof(RectTransform));
                faGo.transform.SetParent(barGo.transform, false);
                RectTransform faRt = faGo.GetComponent<RectTransform>();
                faRt.anchorMin = new Vector2(0f, 0.5f); faRt.anchorMax = new Vector2(1f, 0.5f);
                faRt.anchoredPosition = Vector2.zero; faRt.sizeDelta = new Vector2(0f, 16f);

                GameObject fGo = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                fGo.transform.SetParent(faGo.transform, false);
                RectTransform fRt = fGo.GetComponent<RectTransform>();
                fRt.anchorMin = Vector2.zero; fRt.anchorMax = Vector2.one;
                fRt.offsetMin = Vector2.zero; fRt.offsetMax = Vector2.zero;
                fGo.GetComponent<Image>().raycastTarget = false;

                mutlulukBari = barGo.GetComponent<Slider>();
                mutlulukBari.minValue = 0f;
                mutlulukBari.maxValue = 100f;
                mutlulukBari.fillRect = fRt;
                mutlulukBari.interactable = false;
            }
        }

        // 3) Mutluluk yüzde etiketi (sağda "%100")
        if (mutlulukYuzdeText == null)
        {
            Transform mevcut = kurbanPaneli.transform.Find("Mutluluk_Yuzde_Text");
            GameObject go = mevcut != null ? mevcut.gameObject : new GameObject("Mutluluk_Yuzde_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            if (mevcut == null) go.transform.SetParent(kurbanPaneli.transform, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(358f, 99f);
            rt.sizeDelta = new Vector2(44f, 18f);
            mutlulukYuzdeText = go.GetComponent<TextMeshProUGUI>();
            Tema.MetinStili(mutlulukYuzdeText, true);
            mutlulukYuzdeText.enableAutoSizing = true;
            mutlulukYuzdeText.fontSizeMin = 8f;
            mutlulukYuzdeText.fontSizeMax = 12f;
            mutlulukYuzdeText.alignment = TextAlignmentOptions.Left;
            mutlulukYuzdeText.raycastTarget = false;
            mutlulukYuzdeText.textWrappingMode = TextWrappingModes.NoWrap;
        }
    }

    private void UIGuncelle(bool zorla)
    {
        if (zorla || Mathf.Abs(para - sonPara) > 0.01f)
        {
            if (paraText != null) paraText.text = "Para: " + (int)para + " TL";
            sonPara = para;
        }

        if (zorla || Mathf.Abs(mutluluk - sonMutluluk) > 0.01f)
        {
            if (mutlulukText != null) mutlulukText.text = "Mutluluk";
            if (mutlulukBari == null || mutlulukYuzdeText == null) RiskYuzdeVeMutlulukBariniHazirla();
            if (mutlulukBari != null)
            {
                mutlulukBari.value = mutluluk;
                Tema.BarStili(mutlulukBari, mutluluk, true);
            }
            if (mutlulukYuzdeText != null)
            {
                mutlulukYuzdeText.text = "%" + Mathf.RoundToInt(mutluluk);
                mutlulukYuzdeText.color = Tema.BarRengi(mutluluk, true);
            }
            sonMutluluk = mutluluk;
        }

        if (zorla || Mathf.Abs(riskSeviyesi - sonRisk) > 0.01f)
        {
            if (riskSlideri != null)
            {
                riskSlideri.value = riskSeviyesi;
                Tema.BarStili(riskSlideri, riskSeviyesi, false);
            }
            if (riskEtiketText == null) RiskEtiketiniHazirla();
            if (riskEtiketText != null) riskEtiketText.text = "Risk";
            if (riskYuzdeText == null) RiskYuzdeVeMutlulukBariniHazirla();
            if (riskYuzdeText != null)
            {
                riskYuzdeText.text = "%" + Mathf.RoundToInt(riskSeviyesi);
                riskYuzdeText.color = Tema.BarRengi(riskSeviyesi, false);
            }
            sonRisk = riskSeviyesi;
        }

        if (zorla || rusvetSayisi != sonRusvet)
        {
            if (rusvetText != null) rusvetText.text = "Rüşvet: " + rusvetSayisi;
            sonRusvet = rusvetSayisi;
        }

        // 5. Seviyede artan emniyet denetimi nedeniyle Rüşvet (50.000 TL) ve Bağış (30.000 TL) buton yazılarını güncel tut (Tarık %25 indirim uygular)
        if (rusvetButonuObjesi != null)
        {
            int rFiyat = besinciSeviyeAktif ? 50000 : 5000;
            if (yedinciSeviyeAktif && secilenCaylakIndex == 2) rFiyat = Mathf.RoundToInt(rFiyat * 0.75f);
            string rYazi = "Rüşvet Ver\n(" + rFiyat.ToString("N0") + " TL)";
            TMP_Text rTmp = rusvetButonuObjesi.GetComponentInChildren<TMP_Text>();
            if (rTmp != null) rTmp.text = rYazi;
            else
            {
                Text rLegacy = rusvetButonuObjesi.GetComponentInChildren<Text>();
                if (rLegacy != null) rLegacy.text = rYazi;
            }
        }
        if (bagisButonuObjesi != null)
        {
            int bFiyat = besinciSeviyeAktif ? 30000 : 3000;
            if (yedinciSeviyeAktif && secilenCaylakIndex == 2) bFiyat = Mathf.RoundToInt(bFiyat * 0.75f);
            int kalanBagisHakki = Mathf.Max(0, GUNLUK_BAGIS_LIMITI - gunIcindeBagisSayisi);
            bool bagisHakkiVar = kalanBagisHakki > 0;
            string bYazi = "Bağış Yap (" + bFiyat.ToString("N0") + " TL)\nHak: " + kalanBagisHakki + "/" + GUNLUK_BAGIS_LIMITI;
            TMP_Text bTmp = bagisButonuObjesi.GetComponentInChildren<TMP_Text>();
            if (bTmp != null)
            {
                bTmp.enableAutoSizing = true;
                bTmp.fontSizeMin = 7.5f;
                bTmp.fontSizeMax = 11f;
                bTmp.text = bYazi;
                bTmp.color = bagisHakkiVar ? Tema.AnaYazi : Tema.SolukYazi;
            }
            else
            {
                Text bLegacy = bagisButonuObjesi.GetComponentInChildren<Text>();
                if (bLegacy != null)
                {
                    bLegacy.text = bYazi;
                    bLegacy.color = bagisHakkiVar ? Tema.AnaYazi : Tema.SolukYazi;
                }
            }
            Transform bCerceve = bagisButonuObjesi.transform.Find("Cerceve");
            if (bCerceve != null)
            {
                Image bCerceveImg = bCerceve.GetComponent<Image>();
                if (bCerceveImg != null) bCerceveImg.color = bagisHakkiVar ? Tema.AnaYazi : Tema.SolukYazi;
            }
        }

        if (besinciSeviyeAktif && !besinciSeviyeToparlanmaTamamlandi && riskSeviyesi <= 30f)
        {
            besinciSeviyeToparlanmaTamamlandi = true;
            if (!askTanismaGosterildi && !oyunBittiMi)
            {
                askTanismaGosterildi = true;
                AskTanismaPaneliniAc();
            }
        }

        if (ekipmanDurumText != null)
        {
            string ekipmanStr = "<b>Ekipman:</b> ";
            if (!vpnAlindi && !sesDegistiriciAlindi && !evAlindi && !arabaAlindi)
            {
                ekipmanStr += "<color=#2E9E4F>Yok</color>";
            }
            else
            {
                if (vpnAlindi) ekipmanStr += "<color=#33E0E0>VPN (" + vpnKalanKurban + "/3)</color> ";
                if (sesDegistiriciAlindi) ekipmanStr += "<color=#FFB000>Ses (" + sesDegistiriciKalanKurban + "/3)</color> ";
                if (evAlindi) ekipmanStr += "<color=#33FF66>[Ev +]</color> ";
                if (arabaAlindi) ekipmanStr += "<color=#FFB000>[Araba +]</color>";
            }

            if (yedinciSeviyeAktif)
            {
                ekipmanStr += "\n<b>7. Seviye:</b> <color=#33E0E0>Gün " + suankiGun + " (" + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + ")</color>";
                if (secilenCaylakIndex > 0)
                    ekipmanStr += "\n<b>Çaylak:</b> <color=#FFB000>" + CaylakKisaAdi() + "</color>";
                if (sayginlikSistemiAktif)
                    ekipmanStr += SayginlikHudMetni();
                if (kizArkadasTavlandi)
                {
                    string supheRenk = defneSuphe > 50f ? "#FF4D4D" : (defneSuphe > 30f ? "#FFB000" : "#33FF66");
                    ekipmanStr += "\n<b>Defne:</b> <color=#FF88CC>Mutluluk %" + (int)defneMutluluk + "</color> | <color=" + supheRenk + ">Şüphe %" + (int)defneSuphe + "</color>";
                }
            }
            else if (altinciSeviyeAktif)
            {
                ekipmanStr += "\n<b>6. Seviye:</b> <color=#33E0E0>Gün " + suankiGun + " (" + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + ")</color>";
                if (kizArkadasTavlandi)
                {
                    string supheRenk = defneSuphe > 50f ? "#FF4D4D" : (defneSuphe > 30f ? "#FFB000" : "#33FF66");
                    ekipmanStr += "\n<b>Defne:</b> <color=#FF88CC>Mutluluk %" + (int)defneMutluluk + "</color> | <color=" + supheRenk + ">Şüphe %" + (int)defneSuphe + "</color>";
                }
            }
            else if (besinciSeviyeAktif)
            {
                string riskHedef = besinciSeviyeToparlanmaTamamlandi
                    ? "<color=#33FF66>Toparlandı (Risk <= %30 +)</color>"
                    : "<color=#FF4D4D>Riski %30'a Düşür (Şu an: %" + (int)riskSeviyesi + ")</color>";
                ekipmanStr += "\n<b>5. Seviye:</b> <color=#33E0E0>Gün " + suankiGun + " (" + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + ")</color>";
                ekipmanStr += "\n<b>Emniyet Denetimi:</b> " + riskHedef;
                if (kizArkadasTavlandi)
                {
                    string supheRenk = defneSuphe > 50f ? "#FF4D4D" : (defneSuphe > 30f ? "#FFB000" : "#33FF66");
                    ekipmanStr += "\n<b>Defne:</b> <color=#FF88CC>Mutluluk %" + (int)defneMutluluk + "</color> | <color=" + supheRenk + ">Şüphe %" + (int)defneSuphe + "</color>";
                }
                if (isimsizSantajBasladi && !isimsizSantajOdendi)
                {
                    int kalanGun = Mathf.Max(0, santajSonGun - suankiGun);
                    ekipmanStr += "\n<b><color=#FF4D4D>Şantaj:</color></b> <color=#FFB000>" + ((int)santajIstenenMiktar).ToString("N0") + " TL (" + kalanGun + " Gün)</color>";
                }
            }
            else if (dorduncuSeviyeAktif)
            {
                ekipmanStr += "\n<b>4. Seviye:</b> <color=#33E0E0>Gün " + suankiGun + " (" + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + ")</color>";
                ekipmanStr += "\n<b>Yatırım Fonu:</b> <color=#33FF66>" + yatirimFonuAdimIndex + "/10 Adım (" + (int)fonaYatirilanToplamPara + " TL)</color>";
            }
            else if (ucuncuSeviyeAktif)
            {
                ekipmanStr += "\n<b>Gün:</b> <color=#33E0E0>Gün " + suankiGun + " (" + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + " Kurban)</color>";
                if (!bahaddinUmanAradi)
                {
                    ekipmanStr += "\n<b>Hedef Servet:</b> <color=#FFB000>" + (int)para + " / " + (int)BAHADDIN_UMAN_PARA_ESIGI + " TL</color>";
                }
                else if (bahaddinUmanAnlasmali && !bahaddinUmanOldu)
                {
                    int kalanGun = Mathf.Max(0, 4 - (suankiGun - sonMafyaGorusmeGunu));
                    ekipmanStr += "\n<b>Mafya Görüşmesi:</b> <color=#FF4D4D>" + (kalanGun == 0 ? "Bugün!" : kalanGun + " Gün Kaldı") + "</color>";
                }
            }
            else if (ikinciSeviyeAktif)
            {
                int aktifSayi = AktifSlotSayisi();
                yorgunluk = Mathf.Round((aktifSayi / (float)MAX_ESZAMANLI_HEDEF) * 100f);
                string yorgunlukRenk = aktifSayi >= MAX_ESZAMANLI_HEDEF ? "#FF4D4D" : (aktifSayi == 2 ? "#FFB000" : "#33FF66");
                ekipmanStr += "\n<b>Yorgunluk:</b> <color=" + yorgunlukRenk + ">%" + (int)yorgunluk + " (" + aktifSayi + "/3 Hat)</color>";
            }

            if (kacakBahisOzelligiAcildi && !kacakBahisCoktu)
            {
                int adimSayisi = (bahisSunucuAlindi ? 1 : 0) + (bahisEkipmanAlindi ? 1 : 0) + (bahisReklamAlindi ? 1 : 0);
                ekipmanStr += kacakBahisSitesiKuruldu
                    ? "\n<b>Bahis Sitesi:</b> <color=#33FF66>Aktif (+" + (int)bahisPasifGelirMiktari + " TL)</color>"
                    : "\n<b>Bahis Görevi:</b> <color=#FFB000>" + adimSayisi + "/3 Adım</color>";
            }
            else if (kacakBahisCoktu)
            {
                ekipmanStr += "\n<b>Bahis Sitesi:</b> <color=#FF4D4D>Çöktü (Kapalı)</color>";
            }

            ekipmanDurumText.text = ekipmanStr;
        }

        // Sol üstteki Gün Sayacı (3. Seviyeden itibaren gün sistemi aktif olduğu sürece görünür)
        bool gunSistemiAktif = ucuncuSeviyeAktif || dorduncuSeviyeAktif || besinciSeviyeAktif || altinciSeviyeAktif || yedinciSeviyeAktif;
        if (gunSayaciObjesi != null)
        {
            gunSayaciObjesi.SetActive(gunSistemiAktif);
            if (gunSistemiAktif && gunAltEtiketText != null) gunAltEtiketText.text = "SYS_CYCLE // DAY_" + suankiGun.ToString("00");
            if (gunSistemiAktif && gunSayaciText != null)
            {
                if (isimsizSantajBasladi && !isimsizSantajOdendi)
                {
                    int kalanGun = Mathf.Max(0, santajSonGun - suankiGun);
                    gunSayaciText.text = "<b>GÜN " + suankiGun + "</b>  <color=#FF4D4D>| Şantaj: " + kalanGun + " Gün</color>";
                }
                else
                {
                    gunSayaciText.text = "<b>GÜN " + suankiGun + "</b>  <color=#33FF66>(" + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + ")</color>";
                }
            }
        }

        if (santajOdeButonuObjesi != null)
        {
            bool santajBtnGoster = isimsizSantajBasladi && !isimsizSantajOdendi;
            santajOdeButonuObjesi.SetActive(santajBtnGoster);
            if (santajBtnGoster)
            {
                TMP_Text st = santajOdeButonuObjesi.GetComponentInChildren<TMP_Text>();
                if (st != null)
                {
                    st.text = "<b>Şantajı Öde (" + ((int)santajIstenenMiktar).ToString("N0") + " TL)</b>";
                }
            }
        }
        PonziHudGuncelle();
        FinalKontrolleriniGuncelle();

        if ((ikinciSeviyeAktif && !ucuncuSeviyeAktif) || (ucuncuSeviyeAktif && bahaddinUmanAnlasmali) || dorduncuSeviyeAktif)
        {
            CokluSlotBarGuncelle();
        }
    }

    // Menü değiştiğinde ekranda sadece o menünün gerektirdiği butonları bırakır, diğer tüm panelleri gizler
    private void SadeceAktifPaneliGoster(GameObject hedefPanel)
    {
        if (kurbanPaneli != null) kurbanPaneli.SetActive(false);
        if (marketPaneli != null) marketPaneli.SetActive(false);
        if (envanterPaneli != null) envanterPaneli.SetActive(false);
        if (gizemliListePaneli != null) gizemliListePaneli.SetActive(false);
        if (kurbanSecimPaneli != null) kurbanSecimPaneli.SetActive(false);
        if (gizemliAdamPaneli != null) gizemliAdamPaneli.SetActive(false);
        if (seviyeGecisPaneli != null) seviyeGecisPaneli.SetActive(false);
        if (vurduranTezcanPaneli != null) vurduranTezcanPaneli.SetActive(false);
        if (kacakBahisPaneli != null) kacakBahisPaneli.SetActive(false);
        if (ikiliSecimPaneli != null) ikiliSecimPaneli.SetActive(false);
        if (bahaddinTelefonPaneli != null) bahaddinTelefonPaneli.SetActive(false);
        if (bahaddinGorusmePaneli != null) bahaddinGorusmePaneli.SetActive(false);
        if (kurbanProfilPaneli != null) kurbanProfilPaneli.SetActive(false);
        if (bahaddinOlumHaberPaneli != null) bahaddinOlumHaberPaneli.SetActive(false);
        if (ersanSecilTanitimPaneli != null) ersanSecilTanitimPaneli.SetActive(false);
        if (yatirimFonuPaneli != null) yatirimFonuPaneli.SetActive(false);
        if (ersanSecilSonucPaneli != null) ersanSecilSonucPaneli.SetActive(false);
        if (askTanismaPaneli != null) askTanismaPaneli.SetActive(false);
        if (kizArkadasBilgiPaneli != null) kizArkadasBilgiPaneli.SetActive(false);
        if (isimsizSantajPaneli != null) isimsizSantajPaneli.SetActive(false);
        if (sorguPaneli != null) sorguPaneli.SetActive(false);
        if (caylakSecimPaneli != null) caylakSecimPaneli.SetActive(false);
        if (sayginlikSecimPaneli != null) sayginlikSecimPaneli.SetActive(false);
        if (ponziPaneli != null) ponziPaneli.SetActive(false);
        FinalPanelleriniGizle();
        if (miktarGirisPaneli != null) miktarGirisPaneli.SetActive(false);
        if (devamEtButonu != null) devamEtButonu.SetActive(false);
        if (rusvetButonuObjesi != null) rusvetButonuObjesi.SetActive(false);
        if (bagisButonuObjesi != null) bagisButonuObjesi.SetActive(false);
        if (rusvetText != null) rusvetText.gameObject.SetActive(false);

        if (hedefPanel != null)
        {
            hedefPanel.transform.SetAsLastSibling();
            hedefPanel.SetActive(true);
        }
    }

    // Ana oyun ekranına (Kurban_Paneli) dönerken yan panelleri kapatıp sadece ana ekran butonlarını açar
    private void AnaOyunEkraninaDon()
    {
        if (marketPaneli != null) marketPaneli.SetActive(false);
        if (envanterPaneli != null) envanterPaneli.SetActive(false);
        if (gizemliListePaneli != null) gizemliListePaneli.SetActive(false);
        if (kurbanSecimPaneli != null) kurbanSecimPaneli.SetActive(false);
        if (gizemliAdamPaneli != null) gizemliAdamPaneli.SetActive(false);
        if (seviyeGecisPaneli != null) seviyeGecisPaneli.SetActive(false);
        if (vurduranTezcanPaneli != null) vurduranTezcanPaneli.SetActive(false);
        if (kacakBahisPaneli != null) kacakBahisPaneli.SetActive(false);
        if (ikiliSecimPaneli != null) ikiliSecimPaneli.SetActive(false);
        if (bahaddinTelefonPaneli != null) bahaddinTelefonPaneli.SetActive(false);
        if (bahaddinGorusmePaneli != null) bahaddinGorusmePaneli.SetActive(false);
        if (kurbanProfilPaneli != null) kurbanProfilPaneli.SetActive(false);
        if (bahaddinOlumHaberPaneli != null) bahaddinOlumHaberPaneli.SetActive(false);
        if (ersanSecilTanitimPaneli != null) ersanSecilTanitimPaneli.SetActive(false);
        if (yatirimFonuPaneli != null) yatirimFonuPaneli.SetActive(false);
        if (ersanSecilSonucPaneli != null) ersanSecilSonucPaneli.SetActive(false);
        if (askTanismaPaneli != null) askTanismaPaneli.SetActive(false);
        if (kizArkadasBilgiPaneli != null) kizArkadasBilgiPaneli.SetActive(false);
        if (isimsizSantajPaneli != null) isimsizSantajPaneli.SetActive(false);
        if (sorguPaneli != null) sorguPaneli.SetActive(false);
        if (caylakSecimPaneli != null) caylakSecimPaneli.SetActive(false);
        if (sayginlikSecimPaneli != null) sayginlikSecimPaneli.SetActive(false);
        if (ponziPaneli != null) ponziPaneli.SetActive(false);
        FinalPanelleriniGizle();

        if (kurbanPaneli != null) kurbanPaneli.SetActive(true);
        if (anaMenuCikisButonuObjesi != null) anaMenuCikisButonuObjesi.SetActive(true);
        if (rusvetButonuObjesi != null) rusvetButonuObjesi.SetActive(true);
        if (bagisButonuObjesi != null) bagisButonuObjesi.SetActive(true);
        if (rusvetText != null) rusvetText.gameObject.SetActive(true);
        if (envanterButonuObjesi != null) envanterButonuObjesi.SetActive(envanterAcildi);
        if (kacakBahisButonuObjesi != null) kacakBahisButonuObjesi.SetActive(kacakBahisOzelligiAcildi && !kacakBahisCoktu);
        if (yatirimFonuButonuObjesi != null) yatirimFonuButonuObjesi.SetActive(yatirimFonuAcildi && !dorduncuSeviyeBitti);
        if (kizArkadasButonuObjesi != null) kizArkadasButonuObjesi.SetActive(kizArkadasTavlandi);
        if (santajOdeButonuObjesi != null) santajOdeButonuObjesi.SetActive(isimsizSantajBasladi && !isimsizSantajOdendi);
        if (gunSayaciObjesi != null) gunSayaciObjesi.SetActive(ucuncuSeviyeAktif || dorduncuSeviyeAktif || besinciSeviyeAktif || altinciSeviyeAktif);
        if (kurbanFotoButonuObjesi != null) kurbanFotoButonuObjesi.SetActive((kizArkadasTavlamaAktif || bahaddinUmanAnlasmali || dorduncuSeviyeAktif) && suankiKurban != null);

        // Vurduran Tezcan aşaması çoktan geçtiyse ekranda eski "VURDURAN TEZCAN İLE ANLAŞILDI" yazısının takılı kalmasını önle!
        if (suankiKurban == null && diyalogText != null && diyalogText.text.Contains("VURDURAN TEZCAN") &&
            (ucuncuSeviyeAktif || dorduncuSeviyeAktif || besinciSeviyeAktif || altinciSeviyeAktif || yedinciSeviyeAktif || sekizinciSeviyeAktif || dokuzuncuSeviyeAktif || onuncuSeviyeAktif || tamamlananKurbanListesiSayisi > 0))
        {
            string ileriBaslik = IleriSeviyeBaslikMetni();
            if (!string.IsNullOrEmpty(ileriBaslik))
                diyalogText.text = ileriBaslik;
            else if (yedinciSeviyeAktif)
                diyalogText.text = "<b><color=#FFB000>* 7. SEVİYE - GÜN " + suankiGun + " (" + CaylakKisaAdi() + ") *</color></b>\nYukarıdaki <b>[+ Hat 1/2/3]</b> barından veya <b>Envanter -> Kurban Listesi</b>'nden ekip operasyonlarına devam et.";
            else if (altinciSeviyeAktif)
                diyalogText.text = "<b><color=#33FF66>* 6. SEVİYE - GÜN " + suankiGun + " *</color></b>\nYukarıdaki <b>[+ Hat 1/2/3]</b> barından veya <b>Envanter -> Kurban Listesi</b>'nden hedef seçerek devam et.";
            else if (besinciSeviyeAktif)
                diyalogText.text = "<b><color=#FFB000>* 5. SEVİYE - GÜN " + suankiGun + " *</color></b>\nYukarıdaki <b>[+ Hat 1/2/3]</b> barından veya <b>Envanter -> Kurban Listesi</b>'nden hedef seçerek devam et.";
            else if (dorduncuSeviyeAktif)
                diyalogText.text = "<b><color=#33FF66>* 4. SEVİYE - GÜN " + suankiGun + " *</color></b>\nSağdaki <b>Yatırım Fonu</b> butonundan ilerle veya <b>[+ Hat 1/2/3]</b> ile hedef seç.";
            else if (ucuncuSeviyeAktif)
                diyalogText.text = "<b><color=#FFB000>* 3. SEVİYE - GÜN " + suankiGun + " *</color></b>\nYukarıdaki <b>[+ Hat 1/2/3]</b> barından veya <b>Envanter -> Kurban Listesi</b>'nden hedef seçerek devam et.";
            else
                diyalogText.text = "<b><color=#FFB000>* KURBAN LİSTESİ (" + tamamlananKurbanListesiSayisi + "/" + TOPLAM_KURBAN_LISTESI_HEDEFI + ") *</color></b>\nYukarıdaki <b>[+ Hat 1/2/3]</b> barından veya <b>Envanter -> Kurban Listesi</b>'nden hedef seç.";
        }
    }

    private int TamamlananKolayKurbanSayisi()
    {
        if (kolayKurbanTamamlandi == null) return 0;
        int sayac = 0;
        for (int i = 0; i < kolayKurbanTamamlandi.Length; i++)
        {
            if (kolayKurbanTamamlandi[i]) sayac++;
        }
        return sayac;
    }

    private bool TumKolayKurbanlarBittiMi()
    {
        if (kolayKurbanTamamlandi == null || kolayKurbanTamamlandi.Length == 0) return false;
        for (int i = 0; i < kolayKurbanTamamlandi.Length; i++)
        {
            if (!kolayKurbanTamamlandi[i]) return false;
        }
        return true;
    }

    private IEnumerator IkinciSeviyeGecisRoutine()
    {
        if (seviyeGecisPaneli == null && oyunIciGrubu != null)
        {
            Transform sp = oyunIciGrubu.transform.Find("Seviye_Gecis_Paneli");
            if (sp != null) seviyeGecisPaneli = sp.gameObject;
        }

        if (seviyeGecisPaneli != null)
        {
            // Ekranda tek başına "2. SEVİYE" paneli kalsın
            SadeceAktifPaneliGoster(seviyeGecisPaneli);

            if (seviyeGecisCanvasGroup == null)
                seviyeGecisCanvasGroup = seviyeGecisPaneli.GetComponent<CanvasGroup>();
            if (seviyeGecisText == null)
                seviyeGecisText = seviyeGecisPaneli.GetComponentInChildren<TMP_Text>();

            if (seviyeGecisText != null)
                seviyeGecisText.text = "<b>2. SEVİYE</b>";

            if (seviyeGecisCanvasGroup != null)
            {
                // Yumuşak giriş (Fade In)
                seviyeGecisCanvasGroup.alpha = 0f;
                float t = 0f;
                while (t < 0.6f)
                {
                    t += Time.deltaTime;
                    seviyeGecisCanvasGroup.alpha = Mathf.Clamp01(t / 0.6f);
                    yield return null;
                }
                seviyeGecisCanvasGroup.alpha = 1f;

                // Ekranda net görünme süresi
                yield return new WaitForSeconds(1.2f);

                // Yavaş yavaş kaybolma (Fade Out)
                t = 0f;
                float fadeOutSure = 1.8f;
                while (t < fadeOutSure)
                {
                    t += Time.deltaTime;
                    seviyeGecisCanvasGroup.alpha = Mathf.Clamp01(1f - (t / fadeOutSure));
                    yield return null;
                }
                seviyeGecisCanvasGroup.alpha = 0f;
            }
            else
            {
                yield return new WaitForSeconds(2.5f);
            }

            seviyeGecisPaneli.SetActive(false);
        }

        // 2. Seviye: Çoklu hedef idare etme ve yorgunluk sistemini başlat
        ikinciSeviyeAktif = true;
        AktifSlotlariSifirla();
        CokluSlotBarHazirla();

        // Tekrardan oyuncunun yönettiği kısma (ana oyun ekranına) dön
        AnaOyunEkraninaDon();
        if (cokluSlotBarObjesi != null) cokluSlotBarObjesi.SetActive(true);
        CokluSlotBarGuncelle();
        SecenekButonlariniGizle();
        suankiKurban = null;

        if (diyalogText != null)
        {
            string bildirim = !string.IsNullOrEmpty(sonGelistirmeBildirimi) ? sonGelistirmeBildirimi + "\n" : "";
            sonGelistirmeBildirimi = "";
            diyalogText.text = bildirim +
                "<b><color=#FFB000>* 2. SEVİYE: ÇOKLU HEDEF & YORGUNLUK SİSTEMİ AÇILDI! *</color></b>\n\n" +
                "Artık tek tek değil, <b>aynı anda birden fazla kişiyi (Hat 1, Hat 2, Hat 3)</b> idare edebilirsin!\n" +
                "• Karakterinin enerjisi aynı anda <b>en fazla 3 kişiyi (%100 Yorgunluk)</b> yürütebilir.\n" +
                "• Yukarıdaki <b>[+ Hat 1/2/3]</b> sekmelerine veya sağ alttaki <b><color=#33FF66>Envanter</color></b> butonuna tıklayarak listeden aynı anda 3 kişiye kadar hedef ekle!";
        }
        UIGuncelle(true);
    }

    private IEnumerator UcuncuSeviyeGecisRoutine()
    {
        if (seviyeGecisPaneli == null && oyunIciGrubu != null)
        {
            Transform sp = oyunIciGrubu.transform.Find("Seviye_Gecis_Paneli");
            if (sp != null) seviyeGecisPaneli = sp.gameObject;
        }

        if (seviyeGecisPaneli != null)
        {
            // Ekranda tek başına "3. SEVİYE" paneli kalsın
            SadeceAktifPaneliGoster(seviyeGecisPaneli);

            if (seviyeGecisCanvasGroup == null)
                seviyeGecisCanvasGroup = seviyeGecisPaneli.GetComponent<CanvasGroup>();
            if (seviyeGecisText == null)
                seviyeGecisText = seviyeGecisPaneli.GetComponentInChildren<TMP_Text>();

            if (seviyeGecisText != null)
                seviyeGecisText.text = "<b>3. SEVİYE</b>";

            if (seviyeGecisCanvasGroup != null)
            {
                // Yumuşak giriş (Fade In)
                seviyeGecisCanvasGroup.alpha = 0f;
                float t = 0f;
                while (t < 0.6f)
                {
                    t += Time.deltaTime;
                    seviyeGecisCanvasGroup.alpha = Mathf.Clamp01(t / 0.6f);
                    yield return null;
                }
                seviyeGecisCanvasGroup.alpha = 1f;

                // Ekranda net görünme süresi
                yield return new WaitForSeconds(1.2f);

                // Yavaş yavaş kaybolma (Fade Out)
                t = 0f;
                float fadeOutSure = 1.8f;
                while (t < fadeOutSure)
                {
                    t += Time.deltaTime;
                    seviyeGecisCanvasGroup.alpha = Mathf.Clamp01(1f - (t / fadeOutSure));
                    yield return null;
                }
                seviyeGecisCanvasGroup.alpha = 0f;
            }
            else
            {
                yield return new WaitForSeconds(2.5f);
            }

            seviyeGecisPaneli.SetActive(false);
        }

        ucuncuSeviyeAktif = true;
        suankiGun = 1;
        gunIcindeTamamlananKurban = 0;
        AktifSlotlariSifirla();
        UcuncuSeviyeKurbanListesiniDoldur();

        AnaOyunEkraninaDon();
        if (cokluSlotBarObjesi != null) cokluSlotBarObjesi.SetActive(false);
        SecenekButonlariniGizle();
        suankiKurban = null;
        UIGuncelle(true);

        UcuncuSeviyeAkisiniYonet();
    }

    private IEnumerator GunBittiGecisRoutine(int bitenGun, int yeniGun)
    {
        if (seviyeGecisPaneli == null && oyunIciGrubu != null)
        {
            Transform sp = oyunIciGrubu.transform.Find("Seviye_Gecis_Paneli");
            if (sp != null) seviyeGecisPaneli = sp.gameObject;
        }

        if (seviyeGecisPaneli != null)
        {
            SadeceAktifPaneliGoster(seviyeGecisPaneli);

            if (seviyeGecisCanvasGroup == null)
                seviyeGecisCanvasGroup = seviyeGecisPaneli.GetComponent<CanvasGroup>();
            if (seviyeGecisText == null)
                seviyeGecisText = seviyeGecisPaneli.GetComponentInChildren<TMP_Text>();

            if (seviyeGecisText != null)
                seviyeGecisText.text = "<b>GÜN " + bitenGun + " BİTTİ</b>\n<size=26><color=#33FF66>GÜN " + yeniGun + " BAŞLIYOR...</color></size>";

            if (seviyeGecisCanvasGroup != null)
            {
                seviyeGecisCanvasGroup.alpha = 0f;
                float t = 0f;
                while (t < 0.55f)
                {
                    t += Time.deltaTime;
                    seviyeGecisCanvasGroup.alpha = Mathf.Clamp01(t / 0.55f);
                    yield return null;
                }
                seviyeGecisCanvasGroup.alpha = 1f;

                yield return new WaitForSeconds(1.1f);

                t = 0f;
                float fadeOutSure = 1.4f;
                while (t < fadeOutSure)
                {
                    t += Time.deltaTime;
                    seviyeGecisCanvasGroup.alpha = Mathf.Clamp01(1f - (t / fadeOutSure));
                    yield return null;
                }
                seviyeGecisCanvasGroup.alpha = 0f;
            }
            else
            {
                yield return new WaitForSeconds(2.2f);
            }

            seviyeGecisPaneli.SetActive(false);
        }

        suankiGun = yeniGun;
        gunIcindeTamamlananKurban = 0;
        bugunEnerjiIcecegiBonusEvent = 0; // Enerji içeceği bonusu sadece o gün içindir, ertesi gün normale döner!
        bugunYapilanDefneEventSayisi = 0;
        gunIcindeBagisSayisi = 0;
        LuksEsyaUcGunlukMutlulukUygula();
        CaylakGunlukEtkiUygula();
        SayginlikGunlukEtkiUygula();
        PonziGunlukEtkiUygula();
        UIGuncelle(true);

        if (ucuncuSeviyeAktif) OyunuKaydet();

        UcuncuSeviyeAkisiniYonet();
    }

    private IEnumerator DorduncuSeviyeGecisRoutine()
    {
        if (seviyeGecisPaneli == null && oyunIciGrubu != null)
        {
            Transform sp = oyunIciGrubu.transform.Find("Seviye_Gecis_Paneli");
            if (sp != null) seviyeGecisPaneli = sp.gameObject;
        }

        if (seviyeGecisPaneli != null)
        {
            SadeceAktifPaneliGoster(seviyeGecisPaneli);

            if (seviyeGecisCanvasGroup == null)
                seviyeGecisCanvasGroup = seviyeGecisPaneli.GetComponent<CanvasGroup>();
            if (seviyeGecisText == null)
                seviyeGecisText = seviyeGecisPaneli.GetComponentInChildren<TMP_Text>();

            if (seviyeGecisText != null)
                seviyeGecisText.text = "<b>4. SEVİYE</b>";

            if (seviyeGecisCanvasGroup != null)
            {
                seviyeGecisCanvasGroup.alpha = 0f;
                float t = 0f;
                while (t < 0.6f)
                {
                    t += Time.deltaTime;
                    seviyeGecisCanvasGroup.alpha = Mathf.Clamp01(t / 0.6f);
                    yield return null;
                }
                seviyeGecisCanvasGroup.alpha = 1f;

                yield return new WaitForSeconds(1.2f);

                t = 0f;
                float fadeOutSure = 1.8f;
                while (t < fadeOutSure)
                {
                    t += Time.deltaTime;
                    seviyeGecisCanvasGroup.alpha = Mathf.Clamp01(1f - (t / fadeOutSure));
                    yield return null;
                }
                seviyeGecisCanvasGroup.alpha = 0f;
            }
            else
            {
                yield return new WaitForSeconds(2.5f);
            }

            seviyeGecisPaneli.SetActive(false);
        }

        // 4. Seviye başlar: Bahaddin Uman ölür, Kaçak Bahis Sitesi çöker, Yatırım Fonu açılır!
        dorduncuSeviyeAktif = true;
        bahaddinUmanOldu = true;
        mafyaGoreviAktif = false;
        kacakBahisCoktu = true;
        kacakBahisSitesiKuruldu = false;
        yatirimFonuAcildi = true;
        yatirimFonuAdimIndex = 0;
        fonaYatirilanToplamPara = 0f;
        dorduncuSeviyeBitti = false;
        besinciSeviyeAktif = false;
        besinciSeviyeToparlanmaTamamlandi = false;
        askTanismaGosterildi = false;
        kizArkadasTavlamaAktif = false;
        kizArkadasTavlandi = false;
        kizArkadasAsamaIndex = 0;
        defneMutluluk = 70f;
        defneSuphe = 15f;

        if (!bahaddinUmanAnlasmali)
        {
            bahaddinUmanAnlasmali = true;
            UcuncuSeviyeKurbanListesiniDoldur();
        }

        DorduncuSeviyePanelleriniHazirla();
        EnvanterGuncelle();
        UIGuncelle(true);

        // 4. Seviyenin başında Bahaddin Uman'ın öldürüldüğü haberini göster
        BahaddinOlumHaberPaneliniAc();
    }

    // 3. Seviyenin ana akış kontrolcüsü:
    // - Bahaddin Uman öncesi (para < 750.000 TL): 2 kişilik seçim ekranı (Ikili_Secim_Paneli), Kurban Listesi gizli
    // - 750.000 TL eşiğinde: Bahaddin Uman telefon araması -> Görüşme & Pazarlık
    // - Bahaddin Uman sonrası: Ekstra 2'li seçim ekranı ASLA açılmaz! Hepsi Kurban Listesi'ndedir; her 4 günde 1 Mafya Görüşmesi açılır.
    private string IleriSeviyeBaslikMetni()
    {
        if (onuncuSeviyeAktif)
        {
            return "<b><color=#FF4D4D>* 10. SEVİYE (FİNAL) - GÜN " + suankiGun + " (" + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + " Kurban) | Final İlerlemesi: " + onuncuSeviyeTamamlananKurban + "/15 *</color></b>\n" +
                   "<b>Mevcut Saygınlık:</b> <color=#33FF66>%" + (int)sayginlik + "</color> (Finalde tutuksuz yargılanma eşiği: <b>%80</b>)\n\n" +
                   "• Yukarıdaki <b>[+ Hat 1/2/3]</b> barından veya <b>Envanter -> Kurban Listesi</b>'nden operasyonlara devam et.";
        }
        if (dokuzuncuSeviyeAktif)
        {
            return "<b><color=#33E0E0>* 9. SEVİYE - GÜN " + suankiGun + " (" + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + " Kurban) | Saygınlık: %" + (int)sayginlik + " (TV Daveti: >%90) *</color></b>\n\n" +
                   "• Yukarıdaki <b>[+ Hat 1/2/3]</b> barından kurban dolandır ve <b>Bağış</b> yaparak saygınlığını %90'ın üzerine çıkar!";
        }
        if (sekizinciSeviyeAktif)
        {
            return "<b><color=#FFB000>* 8. SEVİYE (PONZİ) - GÜN " + suankiGun + " *</color></b>\n\n" +
                   "• Sağdaki <b>Ponzi Sistemi</b> butonundan yatırımcı görüşmelerine devam et (Hedef: <b>" + ((int)ponziHedefPara).ToString("N0") + " TL</b>).";
        }
        return null;
    }

    public void UcuncuSeviyeAkisiniYonet()
    {
        if (oyunBittiMi) return;

        // 0-a) İsimsiz Şantaj 20 günlük süre dolduysa -> Dosya Emniyete Verilir (Oyun Biter)!
        if (isimsizSantajBasladi && !isimsizSantajOdendi && suankiGun > santajSonGun)
        {
            OyunBittiEkraniGoster(
                "DOSYAN EMNİYETE VERİLDİ!",
                "İsimsiz şantajcının istediği " + ((int)santajIstenenMiktar).ToString("N0") + " TL'yi 20 gün içinde ödeyemedin!\n" +
                "Bugüne kadar yaptığın tüm dolandırıcılıkların dosyası emniyete teslim edildi ve polis ekipleri seni yakaladı.\n\nOyun Bitti!"
            );
            return;
        }

        // 0-b) Defne oyuna girdikten tam 7 gün sonra İsimsiz Numara Şantajı başlar!
        if (kizArkadasTavlandi && !isimsizSantajBasladi && defneBaslangicGunu > 0 && (suankiGun - defneBaslangicGunu) >= 7)
        {
            IsimsizSantajBaslat();
            return;
        }

        // 0-f) 9. Seviye (Saygınlık > %90 -> Canlı TV Programı) ve 10. Seviye (15 kurban -> Defne Finali) kontrolleri!
        if (FinalAkisiniKontrolEt()) return;

        // 0-e) Holding veya Futbol Kulübü seçildikten 10 kurban sonra 7. Seviye biter ve 8. Seviye (Ponzi Sistemi) başlar!
        if (sayginlikSistemiAktif && (secilenSayginlikYolu == 1 || secilenSayginlikYolu == 2) && !sekizinciSeviyeGosterildi && holdingTamamlananKurban >= 10)
        {
            sekizinciSeviyeGosterildi = true;
            if (Application.isPlaying)
                StartCoroutine(SekizinciSeviyeGecisRoutine());
            else
            {
                sekizinciSeviyeAktif = true;
                PonziSeviyesiniBaslat();
            }
            return;
        }

        // 0-d) 25 kurban dolandırıldığında "Holding Kur" veya "Futbol Kulübü Satın Al" + Saygınlık seçimi açılır!
        if (yedinciSeviyeAktif && !sayginlikSecimiGosterildi && yedinciSeviyeTamamlananKurban >= 25)
        {
            sayginlikSecimiGosterildi = true;
            SayginlikSecimPaneliniAc();
            return;
        }

        // 0-c) 6. Seviyede 6 kurban tamamlandığında 6. Seviye biter ve 7. Seviye (3 Çaylak Seçimi) başlar!
        if (altinciSeviyeAktif && !yedinciSeviyeGosterildi && altinciSeviyeTamamlananKurban >= 6)
        {
            yedinciSeviyeGosterildi = true;
            if (Application.isPlaying)
                StartCoroutine(YedinciSeviyeGecisRoutine());
            else
            {
                yedinciSeviyeAktif = true;
                CaylakSecimPaneliniAc();
            }
            return;
        }

        // 0) Kullanıcının parası 1.500.000 TL'yi aştığı anda 3. Seviye biter ve 4. Seviye başlar!
        if (!dorduncuSeviyeGosterildi && para > DORDUNCU_SEVIYE_PARA_ESIGI)
        {
            dorduncuSeviyeGosterildi = true;
            StartCoroutine(DorduncuSeviyeGecisRoutine());
            return;
        }

        // 1) Eğer 750.000 TL eşiği aşıldıysa ve Bahaddin Uman henüz aramadıysa TELEFON ÇALAR!
        if (!dorduncuSeviyeAktif && !bahaddinUmanAradi && para >= BAHADDIN_UMAN_PARA_ESIGI)
        {
            BahaddinUmanTelefonPaneliniAc();
            return;
        }

        // 2) Eğer Bahaddin Uman ile anlaşmalıysak (ve ölmediyse) her 4 günde bir yeni Mafya Görüşmesi başlar!
        if (!dorduncuSeviyeAktif && bahaddinUmanAnlasmali && !bahaddinUmanOldu && (suankiGun - sonMafyaGorusmeGunu) >= 4)
        {
            BahaddinUmanGorusmePaneliniAc();
            return;
        }

        // 3) Bahaddin Uman ile anlaşma yapıldıktan sonra (ve 4. Seviyede) 2'li seçim ekranı bir daha açılmaz -> 3'lü Hat Barı + Kurban Listesi!
        if (bahaddinUmanAnlasmali || dorduncuSeviyeAktif)
        {
            AnaOyunEkraninaDon();
            if (ikiliSecimPaneli != null) ikiliSecimPaneli.SetActive(false);
            CokluSlotBarHazirla();
            if (cokluSlotBarObjesi != null) cokluSlotBarObjesi.SetActive(true);
            CokluSlotBarGuncelle();

            // Eğer aktif slotlarda devam eden başka bir hedef varsa otomatik olarak o hatta geç!
            if (IlkDoluSlotaGec())
            {
                UIGuncelle(true);
                return;
            }

            SecenekButonlariniGizle();
            suankiKurban = null;
            if (kurbanFotoButonuObjesi != null) kurbanFotoButonuObjesi.SetActive(false);

            if (diyalogText != null)
            {
                string bildirim = !string.IsNullOrEmpty(sonGelistirmeBildirimi) ? sonGelistirmeBildirimi + "\n" : "";
                sonGelistirmeBildirimi = "";
                string ileriBaslik = IleriSeviyeBaslikMetni();
                if (!string.IsNullOrEmpty(ileriBaslik))
                {
                    diyalogText.text = bildirim + ileriBaslik;
                }
                else if (yedinciSeviyeAktif)
                {
                    diyalogText.text = bildirim +
                        "<b><color=#FFB000>* 7. SEVİYE - GÜN " + suankiGun + " (" + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + " Kurban) *</color></b>\n" +
                        "<b>Aktif Çaylak Senaryosu:</b> <color=#33FF66>" + CaylakKisaAdi() + "</color>\n\n" +
                        "• Yukarıdaki <b>[+ Hat 1/2/3]</b> barından veya <b>Envanter -> Kurban Listesi</b>'nden ekip operasyonlarına devam et.\n" +
                        "• Seçtiğin çaylağın avantaj ve dezavantajlarına göre riskini, gelirini ve Defne ile ilişkini dengede tut!";
                }
                else if (altinciSeviyeAktif)
                {
                    diyalogText.text = bildirim +
                        "<b><color=#33FF66>* 6. SEVİYE - GÜN " + suankiGun + " (" + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + " Kurban) *</color></b>\n" +
                        "İsimsiz şantaj dosyasını imha ettin ve 5. Seviyeyi geride bıraktın!\n\n" +
                        "• Yukarıdaki <b>[+ Hat 1/2/3]</b> barından veya <b>Envanter -> Kurban Listesi</b>'nden operasyonlara devam et.\n" +
                        "• Defne'nin <b>Mutluluk</b> ve <b>Şüphe</b> barlarını da düzenli kontrol etmeyi unutma!";
                }
                else if (besinciSeviyeAktif)
                {
                    string durumSatiri = besinciSeviyeToparlanmaTamamlandi
                        ? "<color=#33FF66><b>[TOPARLANMA TAMAMLANDI +]</b> Risk barını %30'a düşürerek durumu kontrol altına aldın!</color>"
                        : "<color=#FF4D4D><b>[EMNİYET DENETİMİ YÜKSEK]</b> Hedef: Risk barını %30'a düşür! (Şu an: %" + (int)riskSeviyesi + " | Mutluluk: %" + (int)mutluluk + ")</color>";
                    diyalogText.text = bildirim +
                        "<b><color=#FFB000>* 5. SEVİYE - GÜN " + suankiGun + " (" + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + " Kurban) *</color></b>\n" +
                        durumSatiri + "\n\n" +
                        "• Artan denetimler yüzünden <b>Bağış (30.000 TL)</b> ve <b>Rüşvet (50.000 TL)</b> maliyetleri yükseldi.\n" +
                        "• Risk barını <b>%30'a düşürene kadar</b> yukarıdaki <b>[+ Hat 1/2/3]</b> veya <b>Envanter -> Kurban Listesi</b>'nden dikkatli ve ince ayarla dolandırıcılığa devam et!";
                }
                else if (dorduncuSeviyeAktif)
                {
                    diyalogText.text = bildirim +
                        "<b><color=#33FF66>* 4. SEVİYE - GÜN " + suankiGun + " (" + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + " Kurban) *</color></b>\n" +
                        "<b>Ersan Seçil Yatırım Fonu Görevi:</b> <color=#FFB000>" + yatirimFonuAdimIndex + "/10 Adım Tamamlandı (Yatırılan: " + (int)fonaYatirilanToplamPara + " TL)</color>\n\n" +
                        "• Sağdaki <b><color=#33FF66>Yatırım Fonu (Ersan Seçil)</color></b> butonundan 10 adımlı fona düzenli para yatır!\n" +
                        "• Para biriktirmek için yukarıdaki <b>[+ Hat 1/2/3]</b> barından veya <b>Envanter -> Kurban Listesi</b>'nden hedefleri dolandırmaya devam et.";
                }
                else
                {
                    int kalanGun = Mathf.Max(0, 4 - (suankiGun - sonMafyaGorusmeGunu));
                    diyalogText.text = bildirim +
                        "<b><color=#FFB000>* 3. SEVİYE - GÜN " + suankiGun + " (" + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + " Kurban) *</color></b>\n" +
                        "<b>Bahaddin Uman Sonraki Görüşme:</b> <color=#FF4D4D>" + kalanGun + " Gün Kaldı</color> | <b>4. Seviye Eşiği:</b> <color=#33FF66>" + (int)para + " / 1.500.000 TL</color>\n\n" +
                        "• Yukarıdaki <b>[+ Hat 1/2/3]</b> barından veya <b>Envanter -> Kurban Listesi</b>'nden hedef seçip kurbanlar arasında serbestçe geçiş yap!\n" +
                        "• Hedef seçtiğinde sol üstteki <b>[Kurban Fotoğrafı]</b> butonuna tıklayarak detaylı dosyasını inceleyebilirsin.";
                }
            }
            UIGuncelle(true);
            return;
        }

        // 4) Bahaddin Uman henüz aramadıysa (750.000 TL'ye ulaşana kadar) 2 kişilik seçim ekranını aç!
        IkiliSecimPaneliniAc();
    }

    public void YeniKurbanGetir()
    {
        if (oyunBittiMi) return;

        SecenekButonlariniSifirla();
        if (miktarGirisPaneli != null) miktarGirisPaneli.SetActive(false);
        if (devamEtButonu != null) devamEtButonu.SetActive(false);
        if (miktarInput != null) miktarInput.text = "";

        // Gizemli Adam anlaşması sonrası 10 kişilik listeden serbest seçim modu
        if (kolayKurbanlarModu)
        {
            KolayKurbanlariHazirla();

            // Listeden 5 kişi tamamlandığında ekrana tek başına geçişli "2. SEVİYE" yazısı gelsin
            if (!ikinciSeviyeGosterildi && TamamlananKolayKurbanSayisi() >= 5)
            {
                ikinciSeviyeGosterildi = true;
                StartCoroutine(IkinciSeviyeGecisRoutine());
                return;
            }

            // Vurduran Tezcan sonrası "Kurban Listesi" modunda toplam 20 kurban (10 ilk + 10 yedek) tamamlandığında 2. seviye biter ve ekrana geçişli "3. SEVİYE" yazısı gelir!
            if (kurbanListesiModuAktif && (tamamlananKurbanListesiSayisi >= TOPLAM_KURBAN_LISTESI_HEDEFI || TumKolayKurbanlarBittiMi()))
            {
                if (!ucuncuSeviyeGosterildi)
                {
                    ucuncuSeviyeGosterildi = true;
                    StartCoroutine(UcuncuSeviyeGecisRoutine());
                    return;
                }
            }

            // Son 5 hedef de bitince (Gizemli Adam'ın ilk 10 hedefi tamamlandığında) Şehrin Eşkiyası Vurduran Tezcan gelir!
            if (!kurbanListesiModuAktif && TumKolayKurbanlarBittiMi())
            {
                if (!vurduranTezcanOlayiYasandi)
                {
                    VurduranTezcanPaneliniAc();
                    return;
                }
            }

            AnaOyunEkraninaDon();

            if (ucuncuSeviyeAktif)
            {
                if (cokluSlotBarObjesi != null) cokluSlotBarObjesi.SetActive(false);
                SecenekButonlariniGizle();
                UIGuncelle(true);
                UcuncuSeviyeAkisiniYonet();
                return;
            }

            // 2. Seviyede eğer aktif slotlarda devam eden başka bir hedef varsa otomatik olarak o hatta geç!
            if (ikinciSeviyeAktif)
            {
                CokluSlotBarHazirla();
                if (cokluSlotBarObjesi != null) cokluSlotBarObjesi.SetActive(true);
                if (IlkDoluSlotaGec())
                {
                    UIGuncelle(true);
                    return;
                }
            }

            // Aktif seçili hedef yoksa seçenek butonlarını gizle ve bilgi ver
            SecenekButonlariniGizle();
            suankiKurban = null;

            if (diyalogText != null)
            {
                string bildirim = !string.IsNullOrEmpty(sonGelistirmeBildirimi) ? sonGelistirmeBildirimi + "\n" : "";
                sonGelistirmeBildirimi = "";
                if (kurbanListesiModuAktif)
                {
                    diyalogText.text = bildirim +
                        "<b><color=#FFB000>* KURBAN LİSTESİ (" + tamamlananKurbanListesiSayisi + "/" + TOPLAM_KURBAN_LISTESI_HEDEFI + " Kurban Tamamlandı) *</color></b>\n" +
                        "<b>Aktif Yorgunluk:</b> %" + (int)yorgunluk + " (Kapasite: " + AktifSlotSayisi() + "/3 Kişi)\n\n" +
                        "• Her dolandırılan kurbanın yerine listede <b>1 defa yeni bir kurban</b> gelir. Toplam <b>20 kurban</b> tamamlandığında <b>3. Seviye</b> açılır!\n" +
                        "• Yukarıdaki <b>[+ Hat 1/2/3]</b> butonlarına veya sağ alttaki <b><color=#33FF66>Envanter -> Kurban Listesi</color></b> butonuna tıklayarak hedef seç!";
                }
                else if (ikinciSeviyeAktif)
                {
                    diyalogText.text = bildirim +
                        "<b><color=#FFB000>* 2. SEVİYE: ÇOKLU HAT YÖNETİMİ (" + TamamlananKolayKurbanSayisi() + "/10 Tamamlandı) *</color></b>\n" +
                        "<b>Aktif Yorgunluk:</b> %" + (int)yorgunluk + " (Kapasite: " + AktifSlotSayisi() + "/3 Kişi)\n\n" +
                        "Yukarıdaki <b>[+ Hat 1/2/3]</b> butonlarına veya sağ alttaki <b><color=#33FF66>Envanter</color></b> butonuna tıklayarak aynı anda 3 kişiye kadar hedef seç!";
                }
                else
                {
                    diyalogText.text = bildirim +
                        "<b><color=#33E0E0>* HEDEF SEÇİMİ BEKLENİYOR (" + TamamlananKolayKurbanSayisi() + "/10) *</color></b>\n\n" +
                        "Sağ alttaki <b><color=#33FF66>Envanter</color></b> butonuna tıkla ve <b>10 Kişilik Listeden</b> istediğin herhangi bir hedefi seç!";
                }
            }
            UIGuncelle(true);
            return;
        }

        // 5. Kurbana gelindiğinde kurban seçme ekranını aç ve VPN'i aktif et
        if (suankiKurbanSirasi == 4)
        {
            vpnKilidiAcildi = true; // VPN artık satın alınabilir
            KurbanSecimEkraniniAc();
            return;
        }

        // 5. Kurban bitti, şimdi 6. Kurban (Holding Patronu Servet Bey - Çok Adımlı) başlasın!
        if (suankiKurbanSirasi == 5)
        {
            AltinciKurbanaGec();
            return;
        }

        // 6. kurban (Servet Bey) tamamlandıktan sonra Gizemli Adam Teklifi Paneli açılır!
        if (suankiKurbanSirasi >= 6)
        {
            GizemliAdamPaneliniAc();
            return;
        }

        AnaOyunEkraninaDon();

        if (kurbanlar != null && kurbanlar.Length > 0 && suankiKurbanSirasi < kurbanlar.Length)
        {
            suankiKurban = kurbanlar[suankiKurbanSirasi];
            suankiKurbanSirasi++;

            if (diyalogText != null)
            {
                string hedefAnalizi = "<b><color=#FFB000>HEDEF ANALİZİ:</color></b> " + suankiKurban.hikayeNotu +
                                      "\n\n<b><color=#33FF66>" + suankiKurban.kurbanTanimi + ":</color></b> " +
                                      "\n<i>\"" + suankiKurban.baslangicCumlesi + "\"</i>";

                if (!string.IsNullOrEmpty(sonGelistirmeBildirimi))
                {
                    hedefAnalizi = sonGelistirmeBildirimi + "\n" + hedefAnalizi;
                    sonGelistirmeBildirimi = "";
                }

                diyalogText.text = hedefAnalizi;
            }
        }
    }

    public void KurbanSecimEkraniniAc()
    {
        if (kurbanSecimPaneli != null)
        {
            SadeceAktifPaneliGoster(kurbanSecimPaneli);
        }
        else
        {
            KurbanSecildi(0);
        }
    }

    public void KurbanSecildi(int adayIndex)
    {
        AdayKurbanlariHazirla();

        if (adayKurbanlar != null && adayIndex >= 0 && adayIndex < adayKurbanlar.Length)
        {
            suankiKurban = adayKurbanlar[adayIndex];
        }

        suankiKurbanSirasi = 5; // 5. kurban aktif

        AnaOyunEkraninaDon();
        SecenekButonlariniSifirla();

        if (diyalogText != null)
        {
            string kilitAcildi = "<color=#33FF66><b>[YENİ ÖZELLİK AÇILDI]</b> VPN artık Markette satın alınabilir!</color>\n\n";
            string hedefAnalizi = "<b><color=#FFB000>SEÇİLEN HEDEF ANALİZİ:</color></b> " + suankiKurban.hikayeNotu +
                                  "\n\n<b><color=#33FF66>" + suankiKurban.kurbanTanimi + ":</color></b> " +
                                  "\n<i>\"" + suankiKurban.baslangicCumlesi + "\"</i>";

            diyalogText.text = kilitAcildi + hedefAnalizi;
        }

        UIGuncelle(true);
    }

    public void AltinciKurbanaGec()
    {
        AltinciKurbaniHazirla();
        altinciKurbandaMiyiz = true;
        cokAdimliAsamaIndex = 0;
        suankiKurbanSirasi = 6;

        suankiKurban = new KurbanVerisi
        {
            kurbanTanimi = altinciKurban.kurbanTanimi,
            baslangicCumlesi = altinciKurban.asamalar[0].kurbanCumlesi,
            dogruRiskSeviyesi = altinciKurban.asamalar[0].dogruSecenek,
            temelOdul = altinciKurban.temelOdul,
            hikayeNotu = altinciKurban.hikayeNotu
        };

        AnaOyunEkraninaDon();
        SecenekButonlariniSifirla();

        var asama0 = altinciKurban.asamalar[0];
        ButonYazilariniAyarla(asama0.secenek1Yazi, asama0.secenek2Yazi, asama0.secenek3Yazi);

        if (diyalogText != null)
        {
            diyalogText.text = "<b><color=#33FF66>[6. HEDEF - ÇOK AŞAMALI OPERASYON]</color></b>\n" +
                               "<b><color=#FFB000>AŞAMA 1/3 (İlk Temas):</color></b> " + altinciKurban.hikayeNotu + "\n\n" +
                               "<b><color=#33FF66>" + altinciKurban.kurbanTanimi + ":</color></b>\n" +
                               "<i>\"" + asama0.kurbanCumlesi + "\"</i>";
        }

        UIGuncelle(true);
    }

    // Butonlara (1: Hediye/SMS, 2: Banka, 3: Polis) bağlanacak
    public void RiskSecimiYap(int secilenButon)
    {
        if (oyunBittiMi || suankiKurban == null) return;

        aktifSecilenYontem = secilenButon;

        // --- 5. SEVİYE: AŞK / 7 DİYALOG TAVLAMA MANTIĞI ---
        if (kizArkadasTavlamaAktif)
        {
            KizArkadasDiyalogSecimiYap(secilenButon);
            return;
        }

        // --- 6. KURBAN: ÇOK ADIMLI DİYALOG MANTIĞI ---
        if (altinciKurbandaMiyiz)
        {
            CokAdimliRiskSecimiYap(secilenButon);
            return;
        }

        // --- 3. SEVİYE: 2'Lİ SEÇİM VEYA MAFYA HEDEFİ 5 AŞAMALI DİYALOG MANTIĞI ---
        if (ucuncuSeviyeAktif && ucuncuSeviyeTekliHedefAktif && suankiKurban != null)
        {
            UcuncuSeviyeBesAdimliSecimYap(secilenButon);
            return;
        }

    // 1. Eğer Bahaddin Uman ile anlaşmalıysak ve şu an 3'lü Hat Barından seçili bir hedef varsa 5 adımlı seçimi ona yönlendir!
        if ((ikinciSeviyeAktif || (ucuncuSeviyeAktif && bahaddinUmanAnlasmali)) && suankiSeciliSlot >= 0 && suankiSeciliSlot < MAX_ESZAMANLI_HEDEF && aktifSlotlar[suankiSeciliSlot].doluMu)
        {
            IkinciSeviyeBesAdimliSecimYap(secilenButon);
            return;
        }

        SecenekSecildi(secilenButon);

        // 1. ADIM: Kurbanın o butona özel tepkisini ekrana yazdır (1-e-1 eşleşme)
        string tepki = "";
        if (secilenButon == 1) tepki = suankiKurban.secenek1Tepkisi;
        else if (secilenButon == 2) tepki = suankiKurban.secenek2Tepkisi;
        else if (secilenButon == 3) tepki = suankiKurban.secenek3Tepkisi;

        // 2. ADIM: Doğru buton mu veya Ses Değiştirici ile ikna oldu mu kontrolü
        bool iknaOldu = (secilenButon == suankiKurban.dogruRiskSeviyesi);

        // Ses Değiştirici Mekaniği:
        // Sadece Polis (3) ve Banka (2) aramalarında ikna olma olasılığını artırır!
        // SMS (1) aramasında sesli iletişim olmadığı için asla etki etmez.
        if (!iknaOldu && sesDegistiriciAlindi && (secilenButon == 2 || secilenButon == 3))
        {
            float sesIknaSansi = 50f; // Ses tonunun otoritesi sayesinde %50 şansla blöfü yutar
            if (Random.Range(0f, 100f) < sesIknaSansi)
            {
                iknaOldu = true;
                tepki = "<i>(Ses tonunuz o kadar inandırıcı ve resmi geldi ki şüphesini unuttu! [Ses Değiştirici: " + sesDegistiriciKalanKurban + "/3 Hak])</i>\n" +
                        "\"Peki efendim, sesinizden çok yetkili biri olduğunuz anlaşılıyor, ne yapmam gerekiyor?\"";
            }
        }

        if (diyalogText != null)
        {
            diyalogText.text = "<b>" + suankiKurban.kurbanTanimi + ":</b> \"" + tepki + "\"";
        }

        if (iknaOldu)
        {
            // İkna edildi! Karar butonlarının üçünü de gizle, miktar giriş panelini aç ve inputu temizle
            SecenekButonlariniGizle();
            if (miktarInput != null) miktarInput.text = "";
            if (miktarGirisPaneli != null) miktarGirisPaneli.SetActive(true);

            if (ikinciSeviyeAktif && suankiSeciliSlot >= 0 && suankiSeciliSlot < MAX_ESZAMANLI_HEDEF && aktifSlotlar[suankiSeciliSlot].doluMu)
            {
                aktifSlotlar[suankiSeciliSlot].asama = 1;
                aktifSlotlar[suankiSeciliSlot].secilenYontem = secilenButon;
                if (diyalogText != null) aktifSlotlar[suankiSeciliSlot].diyalogMetni = diyalogText.text;
                CokluSlotBarGuncelle();
            }
        }
        else
        {
            // İkna olmadı! Risk artar ve yakalanma riski kontrol edilir
            SesYoneticisi.Cal("hata");
            riskSeviyesi += 15f;
            UIGuncelle(true);

            if (devamEtButonu != null) devamEtButonu.SetActive(true);

            if (ikinciSeviyeAktif && suankiSeciliSlot >= 0 && suankiSeciliSlot < MAX_ESZAMANLI_HEDEF && aktifSlotlar[suankiSeciliSlot].doluMu)
            {
                aktifSlotlar[suankiSeciliSlot].asama = 2;
                aktifSlotlar[suankiSeciliSlot].secilenYontem = secilenButon;
                if (diyalogText != null) aktifSlotlar[suankiSeciliSlot].diyalogMetni = diyalogText.text;
                CokluSlotBarGuncelle();
            }

            // Yanlış seçim sonrası yüksek riskte yakalanma sorgusu
            if (riskSeviyesi > 50f)
            {
                if (Random.Range(0f, 100f) < (riskSeviyesi - 50f) * 0.8f)
                {
                    YakalanmaSorgusu();
                }
            }
        }
    }

    private void CokAdimliRiskSecimiYap(int secilenButon)
    {
        var asama = altinciKurban.asamalar[cokAdimliAsamaIndex];
        bool dogruMu = (secilenButon == asama.dogruSecenek);

        // Ses Değiştirici Bonusu: Sadece Polis (3) ve Banka (2) aramalarında ikna şansı sağlar!
        if (!dogruMu && sesDegistiriciAlindi && (secilenButon == 2 || secilenButon == 3))
        {
            float sesIknaSansi = 45f;
            if (Random.Range(0f, 100f) < sesIknaSansi)
            {
                dogruMu = true;
            }
        }

        if (dogruMu)
        {
            if (cokAdimliAsamaIndex < altinciKurban.asamalar.Length - 1)
            {
                // Bir sonraki aşamaya geç
                cokAdimliAsamaIndex++;
                var sonrakiAsama = altinciKurban.asamalar[cokAdimliAsamaIndex];

                if (diyalogText != null)
                {
                    diyalogText.text = "<b>" + altinciKurban.kurbanTanimi + ":</b> \"" + asama.basariliTepki + "\"\n\n" +
                                       "<color=#33FF66><b>[+ AŞAMA " + cokAdimliAsamaIndex + "/3 BAŞARILI!]</b></color>\n\n" +
                                       "<b><color=#FFB000>AŞAMA " + (cokAdimliAsamaIndex + 1) + "/3:</color></b>\n" +
                                       "<b>" + altinciKurban.kurbanTanimi + ":</b> <i>\"" + sonrakiAsama.kurbanCumlesi + "\"</i>";
                }

                SecenekButonlariniSifirla();
                ButonYazilariniAyarla(sonrakiAsama.secenek1Yazi, sonrakiAsama.secenek2Yazi, sonrakiAsama.secenek3Yazi);
            }
            else
            {
                // Tüm aşamalar tamamlandı!
                SecenekButonlariniGizle();

                if (diyalogText != null)
                {
                    diyalogText.text = "<b>" + altinciKurban.kurbanTanimi + ":</b> \"" + asama.basariliTepki + "\"\n\n" +
                                       "<color=#33FF66><b>* 3 AŞAMA DA BAŞARILI! SERVET BEY TAMAMEN İKNA OLDU *</b></color>\n" +
                                       "<i>Hedefin güvenini kazandın. Şimdi aktarılacak emanet fonu tutarını belirle!</i>";
                }

                if (miktarInput != null) miktarInput.text = "";
                if (miktarGirisPaneli != null) miktarGirisPaneli.SetActive(true);
            }
        }
        else
        {
            // Yanlış seçim yapıldı!
            SesYoneticisi.Cal("hata");
            SecenekButonlariniGizle();
            riskSeviyesi += 20f;
            mutluluk -= 10f;
            UIGuncelle(true);

            if (diyalogText != null)
            {
                diyalogText.text = "<b>" + altinciKurban.kurbanTanimi + ":</b> \"" + asama.basarisizTepki + "\"\n\n" +
                                   "<color=#FF4D4D><b>[HATA! YANLIŞ CEVAP - SERVET BEY ŞÜPHELENDİ VE TELEFONU KAPATTI!]</b></color>";
            }

            if (devamEtButonu != null) devamEtButonu.SetActive(true);

            if (riskSeviyesi > 50f)
            {
                if (Random.Range(0f, 100f) < (riskSeviyesi - 50f) * 0.8f)
                {
                    YakalanmaSorgusu();
                }
            }
        }
    }

    public void SecenekSecildi(int secilenButon)
    {
        if (secilenButon == 1) // Hediye/SMS seçildi
        {
            if (bankaButonu != null) bankaButonu.SetActive(false);
            if (polisButonu != null) polisButonu.SetActive(false);

            if (hediyeButonu != null)
            {
                if (secilenButonDaGizlensin) hediyeButonu.SetActive(false);
                else
                {
                    Button btn = hediyeButonu.GetComponent<Button>();
                    if (btn != null) btn.interactable = false;
                }
            }
        }
        else if (secilenButon == 2) // Banka/Kredi seçildi
        {
            if (hediyeButonu != null) hediyeButonu.SetActive(false);
            if (polisButonu != null) polisButonu.SetActive(false);

            if (bankaButonu != null)
            {
                if (secilenButonDaGizlensin) bankaButonu.SetActive(false);
                else
                {
                    Button btn = bankaButonu.GetComponent<Button>();
                    if (btn != null) btn.interactable = false;
                }
            }
        }
        else if (secilenButon == 3) // Polis seçildi
        {
            if (hediyeButonu != null) hediyeButonu.SetActive(false);
            if (bankaButonu != null) bankaButonu.SetActive(false);

            if (polisButonu != null)
            {
                if (secilenButonDaGizlensin) polisButonu.SetActive(false);
                else
                {
                    Button btn = polisButonu.GetComponent<Button>();
                    if (btn != null) btn.interactable = false;
                }
            }
        }
    }

    public void SecenekButonlariniSifirla()
    {
        if (hediyeButonu != null)
        {
            hediyeButonu.SetActive(true);
            Button btn = hediyeButonu.GetComponent<Button>();
            if (btn != null) btn.interactable = true;
        }
        if (bankaButonu != null)
        {
            bankaButonu.SetActive(true);
            Button btn = bankaButonu.GetComponent<Button>();
            if (btn != null) btn.interactable = true;
        }
        if (polisButonu != null)
        {
            polisButonu.SetActive(true);
            Button btn = polisButonu.GetComponent<Button>();
            if (btn != null) btn.interactable = true;
        }

        if (!altinciKurbandaMiyiz && !ikinciSeviyeAktif)
        {
            ButonYazilariniAyarla(orjHediyeYazi, orjBankaYazi, orjPolisYazi);
        }
    }

    public void SecenekButonlariniGizle()
    {
        if (hediyeButonu != null) hediyeButonu.SetActive(false);
        if (bankaButonu != null) bankaButonu.SetActive(false);
        if (polisButonu != null) polisButonu.SetActive(false);
    }

    private void ButonlariOtomatikBagla()
    {
        if (kurbanPaneli != null)
        {
            if (hediyeButonu == null)
            {
                Transform t = kurbanPaneli.transform.Find("Button_Hediye");
                if (t != null) hediyeButonu = t.gameObject;
            }
            if (bankaButonu == null)
            {
                Transform t = kurbanPaneli.transform.Find("Button_Banka");
                if (t != null) bankaButonu = t.gameObject;
            }
            if (polisButonu == null)
            {
                Transform t = kurbanPaneli.transform.Find("Button_Polis");
                if (t != null) polisButonu = t.gameObject;
            }
            if (ekipmanDurumText == null)
            {
                Transform t = kurbanPaneli.transform.Find("EkipmanDurumYazisi");
                if (t != null) ekipmanDurumText = t.GetComponent<TMP_Text>();
            }
            if (envanterButonuObjesi == null)
            {
                Transform t = kurbanPaneli.transform.Find("Button_Envanter");
                if (t != null) envanterButonuObjesi = t.gameObject;
            }
        }

        if (kurbanSecimPaneli == null && oyunIciGrubu != null)
        {
            Transform sp = oyunIciGrubu.transform.Find("Kurban_Secim_Paneli");
            if (sp != null) kurbanSecimPaneli = sp.gameObject;
        }

        if (gizemliAdamPaneli == null && oyunIciGrubu != null)
        {
            Transform gp = oyunIciGrubu.transform.Find("Gizemli_Adam_Paneli");
            if (gp != null) gizemliAdamPaneli = gp.gameObject;
        }

        if (envanterPaneli == null && oyunIciGrubu != null)
        {
            Transform ep = oyunIciGrubu.transform.Find("Envanter_Paneli");
            if (ep != null) envanterPaneli = ep.gameObject;
        }

        if (seviyeGecisPaneli == null && oyunIciGrubu != null)
        {
            Transform sgp = oyunIciGrubu.transform.Find("Seviye_Gecis_Paneli");
            if (sgp != null)
            {
                seviyeGecisPaneli = sgp.gameObject;
                seviyeGecisCanvasGroup = sgp.GetComponent<CanvasGroup>();
                seviyeGecisText = sgp.GetComponentInChildren<TMP_Text>();
            }
        }

        if (envanterPaneli != null)
        {
            if (envanterIcerikText == null)
            {
                Transform eit = envanterPaneli.transform.Find("Envanter_Icerik_Text");
                if (eit != null) envanterIcerikText = eit.GetComponent<TMP_Text>();
            }
            if (gizemliListePaneli == null)
            {
                Transform glp = envanterPaneli.transform.Find("Gizemli_Liste_Paneli");
                if (glp != null) gizemliListePaneli = glp.gameObject;
            }
            if (gizemliListePaneli != null && gizemliListeText == null)
            {
                Transform glt = gizemliListePaneli.transform.Find("Liste_Icerik_Text");
                if (glt != null) gizemliListeText = glt.GetComponent<TMP_Text>();
            }
        }

        if (marketPaneli != null)
        {
            if (luksEvButonu == null)
            {
                Transform evT = marketPaneli.transform.Find("Esya_Ev");
                if (evT != null) luksEvButonu = evT.gameObject;
            }
            if (luksArabaButonu == null)
            {
                Transform arabaT = marketPaneli.transform.Find("Esya_Araba");
                if (arabaT != null) luksArabaButonu = arabaT.gameObject;
            }
        }
    }

    public void MiktariOnaylaVeOperasyonuBitir()
    {
        if (oyunBittiMi || suankiKurban == null) return;

        float istenenMiktar = 0;
        if (miktarInput != null)
        {
            float.TryParse(miktarInput.text, out istenenMiktar);
        }

        if (istenenMiktar <= 0) istenenMiktar = 500;

        float limit = suankiKurban.temelOdul > 0 ? suankiKurban.temelOdul : 2000f;

        // İkna ve Açgözlülük Kontrolü:
        // İstenen miktar kurbanın bütçesini aştıkça ikna olma şansı düşer.
        bool paraAlindi = true;
        if (istenenMiktar > limit)
        {
            // Temel ikna şansı (miktar katlandıkça şans düşer)
            float iknaSansi = (limit / istenenMiktar) * 75f;

            // Ses değiştirici bonusu: Sadece Polis (3) ve Banka (2) aramalarında ikna şansını +35 artırır.
            // SMS (1) aramasında ses olmadığı için ikna bonusu verilmez!
            if (sesDegistiriciAlindi && (aktifSecilenYontem == 2 || aktifSecilenYontem == 3))
            {
                iknaSansi += 35f;
            }
            // 7. Seviye Senaryo 2 (Tarık "Tatlı Dil"): Yüksek miktar istemede +%20 ekstra ikna şansı!
            if (yedinciSeviyeAktif && secilenCaylakIndex == 2)
            {
                iknaSansi += 20f;
            }

            iknaSansi = Mathf.Clamp(iknaSansi, 10f, 95f);

            if (Random.Range(0f, 100f) > iknaSansi)
            {
                paraAlindi = false;
            }
        }

        string operasyonMesaji = "";
        bool besAdimliOzelSenaryo = !altinciKurbandaMiyiz && suankiKurban != null && suankiKurban.seviye2Asamalari != null && suankiKurban.seviye2Asamalari.Length > 0;
        if (altinciKurbandaMiyiz)
        {
            operasyonMesaji = "Siber Suçlar ve MASAK Koruma Kararı gereği " + (int)istenenMiktar + " TL devlet emanet havuzuna aktarılmak üzere bloke emrine alınmıştır.";
        }
        else if (besAdimliOzelSenaryo)
        {
            operasyonMesaji = "Anlaştığımız süreç kapsamında " + ((int)istenenMiktar).ToString("N0") + " TL tutarındaki ödemeyi belirtilen hesaba aktarmanızla birlikte işleminizi hemen tamamlıyoruz.";
        }
        else if (aktifSecilenYontem == 3) // POLİS
        {
            operasyonMesaji = "Terör örgütleri hesabınızdan " + (int)istenenMiktar + " TL çekmiş. Bu parayı devletin operasyon hesabına yatırmazsanız tutuklanacaksınız!";
        }
        else if (aktifSecilenYontem == 1) // HEDİYE/SMS
        {
            operasyonMesaji = "Tebrikler! Kazandığınız ödülün gümrük ve kargo masrafı olan " + (int)istenenMiktar + " TL'yi yatırdığınızda gönderim sağlanacaktır.";
        }
        else if (aktifSecilenYontem == 2) // BANKA/KREDİ
        {
            if (suankiKurban != null && suankiKurban.kurbanTanimi.Contains("Safiye"))
            {
                operasyonMesaji = "X Bankası'ndan arıyorum Safiye Hanım. Bankamızın masrafsız altın hesabı ve yüksek faiz avantajları var. Hesabınızı açıp altın teminatı için " + (int)istenenMiktar + " TL'yi onaylıyor musunuz?";
            }
            else
            {
                operasyonMesaji = "Kredi dosya masrafınız olan " + (int)istenenMiktar + " TL'yi onaylamanız durumunda düşük faizli krediniz hesabınıza aktarılacaktır.";
            }
        }
        else
        {
            operasyonMesaji = "İşlem ücreti olan " + (int)istenenMiktar + " TL'yi gönderin, süreci tamamlayalım.";
        }

        if (paraAlindi)
        {
            float miktarRiski = (istenenMiktar / 1500f) * 3f;
            float netEklenecekGelir = istenenMiktar;
            string mafyaPayNotu = "";

            // 3. Seviye: Mafya Babası Bahaddin Uman'ın özel göreviyse pazarlıkta anlaşılan pay yüzdesi uygulanır!
            if (ucuncuSeviyeAktif && mafyaGoreviAktif)
            {
                float oyuncuOrani = Mathf.Clamp(mafyaPazarlikYuzdesi, 10, 90) / 100f;
                float oyuncuPayi = istenenMiktar * oyuncuOrani;
                float mafyaPayi = istenenMiktar - oyuncuPayi;
                netEklenecekGelir = oyuncuPayi;
                mafyaPayNotu = "\n<color=#FF4D4D><b>[BAHADDİN UMAN PAYI (%" + (100 - mafyaPazarlikYuzdesi) + ")]: -" + (int)mafyaPayi + " TL | SİZİN PAYINIZ (%" + mafyaPazarlikYuzdesi + "): +" + (int)oyuncuPayi + " TL</b></color>";
                if (istenenMiktar < mafyaHedefTutar)
                {
                    mafyaPayNotu += "\n<color=#FFB000><i>(Söz verdiğin " + (int)mafyaHedefTutar + " TL'nin altında kaldın, Bahaddin Uman bu seferlik göz yumdu!)</i></color>";
                }
                else
                {
                    mafyaPayNotu += "\n<color=#33FF66><i>(Bahaddin Uman'a verdiğin " + (int)mafyaHedefTutar + " TL sözünü fazlasıyla tuttun!)</i></color>";
                }
            }

            SucIsle(5f + miktarRiski, netEklenecekGelir, -10f);
            SesYoneticisi.Cal("onay");

            // Eğer Kaçak Bahis Sitesi kurulduysa (ve 4. seviyede çökmediyse) her başarılı dolandırıcılık işleminde ekstra pasif gelir kasaya eklenir!
            string pasifGelirNotu = "";
            if (kacakBahisSitesiKuruldu && !kacakBahisCoktu)
            {
                para += bahisPasifGelirMiktari;
                pasifGelirNotu = "\n<color=#33FF66><b>* [KAÇAK BAHİS SİTESİ PASİF GELİRİ]: + " + (int)bahisPasifGelirMiktari + " TL EKSTRA KASAYA EKLENDİ! *</b></color>";
                UIGuncelle(true);
            }

            string kurbanCevap = altinciKurbandaMiyiz
                ? "Hemen şirket finans birimine talimatı verdim, emanet havuzuna aktarım yapılıyor memur bey..."
                : "Hemen hallediyorum, yeter ki şu iş çözülsün...";

            if (diyalogText != null)
            {
                float netKazanilan = (gizemliAdamAnlasmasiYapildi && !(ucuncuSeviyeAktif && mafyaGoreviAktif))
                    ? netEklenecekGelir * (1f - komisyonOrani)
                    : netEklenecekGelir;
                string komisyonNotu = (gizemliAdamAnlasmasiYapildi && !(ucuncuSeviyeAktif && mafyaGoreviAktif))
                    ? "\n<color=#FFB000><i>(Gizemli Adam %20 Komisyonu: -" + (int)(netEklenecekGelir * komisyonOrani) + " TL)</i></color>"
                    : "";

                diyalogText.text = "<b>" + suankiKurban.kurbanTanimi + ":</b> \"" + kurbanCevap + "\"\n\n" +
                                   "<b>SİZ:</b> " + operasyonMesaji + "\n\n" +
                                   "<color=#33FF66><b>+ " + (int)netKazanilan + " TL KASAYA EKLENDİ!</b></color>" + komisyonNotu + mafyaPayNotu + pasifGelirNotu;
            }
        }
        else
        {
            // Kurban aşırı miktardan şüphelendi ve parayı vermeyi reddetti!
            SesYoneticisi.Cal("hata");
            riskSeviyesi += 20f;
            mutluluk -= 5f;
            UIGuncelle(true);

            if (diyalogText != null)
            {
                diyalogText.text = "<b>" + suankiKurban.kurbanTanimi + ":</b> \"Bu kadar parayı bir anda veremem, siz beni mi dolandırmaya çalışıyorsunuz?! Kapatıyorum!\"\n\n" +
                                   "<b>SİZ:</b> " + operasyonMesaji + "\n\n" +
                                   "<color=#FF4D4D><b>KURBAN ŞÜPHELENDİ! PARA ALINAMADI, RİSK ARTTI!</b></color>";
            }

            if (riskSeviyesi > 50f)
            {
                if (Random.Range(0f, 100f) < (riskSeviyesi - 50f) * 0.8f)
                {
                    YakalanmaSorgusu();
                }
            }
        }

        if (miktarGirisPaneli != null) miktarGirisPaneli.SetActive(false);
        if (miktarInput != null) miktarInput.text = "";
        SecenekButonlariniGizle();

        if ((ikinciSeviyeAktif || (ucuncuSeviyeAktif && bahaddinUmanAnlasmali)) && suankiSeciliSlot >= 0 && suankiSeciliSlot < MAX_ESZAMANLI_HEDEF && aktifSlotlar[suankiSeciliSlot].doluMu)
        {
            aktifSlotlar[suankiSeciliSlot].asama = 2;
            if (diyalogText != null) aktifSlotlar[suankiSeciliSlot].diyalogMetni = diyalogText.text;
            HedefDurumunuHafizayaKaydet(aktifSlotlar[suankiSeciliSlot]);
            CokluSlotBarGuncelle();
        }

        if (!oyunBittiMi && devamEtButonu != null)
        {
            devamEtButonu.SetActive(true);
        }
    }

    public void SonrakiKurbanaGec()
    {
        if (devamEtButonu != null) devamEtButonu.SetActive(false);

        // Kurban tamamlandı, geliştirmelerin kullanım haklarını 1 düşür (en fazla 3 kurban)
        GelistirmeHaklariniDusur();

        // Sv 1-2 (gün sistemi yok): her 3 tamamlanan kurbanda bir bağış hakkı yenilenir
        if (!ucuncuSeviyeAktif)
        {
            bagisSifirlamaKurbanSayaci++;
            if (bagisSifirlamaKurbanSayaci >= 3)
            {
                bagisSifirlamaKurbanSayaci = 0;
                gunIcindeBagisSayisi = 0;
            }
        }

        // 3. Seviye: Gün Mantığı (1 günde 3 kurban bitince "GÜN X BİTTİ" geçişi ve GÜN X+1'e geçiş!)
        // (Tekli hedef: Bahaddin öncesi 2'li seçim VEYA Bahaddin Uman özel görevi)
        if (ucuncuSeviyeAktif && ucuncuSeviyeTekliHedefAktif)
        {
            ucuncuSeviyeTekliHedefAktif = false;
            mafyaGoreviAktif = false;
            gunIcindeTamamlananKurban++;
            if (kurbanFotoButonuObjesi != null) kurbanFotoButonuObjesi.SetActive(false);
            UIGuncelle(true);

            // 1 günde 3. kurbanı dolandırdığın an ekrana geçişli "GÜN X BİTTİ" yazısı gelir ve yeni güne geçer!
            if (gunIcindeTamamlananKurban >= GUNLUK_KURBAN_LIMITI)
            {
                StartCoroutine(GunBittiGecisRoutine(suankiGun, suankiGun + 1));
                return;
            }

            UcuncuSeviyeAkisiniYonet();
            return;
        }

        // 2. Seviye ve 3. Seviye (Bahaddin Uman sonrası) Çoklu Hedef (3 Hat) modundaysak mevcut aktif slotu tamamla ve boşalt
        if ((ikinciSeviyeAktif || (ucuncuSeviyeAktif && bahaddinUmanAnlasmali)) && suankiSeciliSlot >= 0 && suankiSeciliSlot < MAX_ESZAMANLI_HEDEF && aktifSlotlar[suankiSeciliSlot].doluMu)
        {
            int bitenIdx = aktifSlotlar[suankiSeciliSlot].listeIndex;
            if (bitenIdx >= 0 && kolayKurbanTamamlandi != null && bitenIdx < kolayKurbanTamamlandi.Length)
            {
                if (hedefHafizasi != null && bitenIdx < hedefHafizasi.Length)
                {
                    hedefHafizasi[bitenIdx] = new AktifHedefSlotu();
                }

                if (ucuncuSeviyeAktif && bahaddinUmanAnlasmali)
                {
                    // Bahaddin Uman sonrası: Her işi biten kurbandan sonra o sıraya tamamen yeni ve benzersiz kurban koy!
                    KurbanVerisi yeniKurban = BenzersizYeniKurbanUret();
                    kolayKurbanlar[bitenIdx] = yeniKurban;
                    kolayKurbanTamamlandi[bitenIdx] = false;
                    sonGelistirmeBildirimi += "<color=#33FF66><b>[KURBAN LİSTESİ GÜNCELLENDİ]</b> " + (bitenIdx + 1) + ". sıraya yeni kurban eklendi: <b>" + yeniKurban.kurbanTanimi + "</b></color>\n";
                }
                else if (kurbanListesiModuAktif)
                {
                    // Vurduran Tezcan sonrası "Kurban Listesi" (20 Kurban) modundaysak: Her kurbanın yerine 1 defa yedek koy
                    tamamlananKurbanListesiSayisi++;
                    KurbanListesi20Hazirla();

                    if (kurbanListesiYedekGeldi != null && bitenIdx < kurbanListesiYedekGeldi.Length && !kurbanListesiYedekGeldi[bitenIdx])
                    {
                        kurbanListesiYedekGeldi[bitenIdx] = true;
                        kolayKurbanlar[bitenIdx] = kurbanListesiYedek10[bitenIdx];
                        kolayKurbanTamamlandi[bitenIdx] = false;
                        sonGelistirmeBildirimi += "<color=#33FF66><b>[KURBAN LİSTESİ GÜNCELLENDİ (" + tamamlananKurbanListesiSayisi + "/20)]</b> " + (bitenIdx + 1) + ". sıradaki kurbanın yerine yeni hedef eklendi: <b>" + kolayKurbanlar[bitenIdx].kurbanTanimi + "</b></color>\n";
                    }
                    else
                    {
                        kolayKurbanTamamlandi[bitenIdx] = true;
                    }
                }
                else
                {
                    kolayKurbanTamamlandi[bitenIdx] = true;
                }
            }
            aktifSlotlar[suankiSeciliSlot].doluMu = false;
            aktifSlotlar[suankiSeciliSlot].listeIndex = -1;
            aktifSlotlar[suankiSeciliSlot].kurban = null;
            aktifSlotlar[suankiSeciliSlot].asama = 0;
            suankiSeciliSlot = -1;
            seciliKolayKurbanIndex = -1;

            if (ucuncuSeviyeAktif && bahaddinUmanAnlasmali)
            {
                gunIcindeTamamlananKurban++;
                if (altinciSeviyeAktif && !yedinciSeviyeAktif)
                {
                    altinciSeviyeTamamlananKurban++;
                }
                else if (yedinciSeviyeAktif && secilenCaylakIndex > 0)
                {
                    yedinciSeviyeTamamlananKurban++;
                    if (sayginlikSistemiAktif && (secilenSayginlikYolu == 1 || secilenSayginlikYolu == 2) && !sekizinciSeviyeAktif)
                    {
                        holdingTamamlananKurban++;
                    }
                    if (onuncuSeviyeAktif && !finalOlayiBasladi)
                    {
                        onuncuSeviyeTamamlananKurban++;
                    }
                }
                UIGuncelle(true);
                if (!dorduncuSeviyeGosterildi && para > DORDUNCU_SEVIYE_PARA_ESIGI)
                {
                    UcuncuSeviyeAkisiniYonet();
                    return;
                }
                if (gunIcindeTamamlananKurban >= GUNLUK_KURBAN_LIMITI)
                {
                    StartCoroutine(GunBittiGecisRoutine(suankiGun, suankiGun + 1));
                    return;
                }
                UcuncuSeviyeAkisiniYonet();
                return;
            }

            UIGuncelle(true);
            if (!ucuncuSeviyeAktif) OyunuKaydet();
            YeniKurbanGetir();
            return;
        }

        // Eğer 10 kişilik listeden seçilen bir hedef tamamlandıysa onu tamamlandı işaretle
        if (kolayKurbanlarModu && seciliKolayKurbanIndex >= 0 && kolayKurbanTamamlandi != null && seciliKolayKurbanIndex < kolayKurbanTamamlandi.Length)
        {
            kolayKurbanTamamlandi[seciliKolayKurbanIndex] = true;
            seciliKolayKurbanIndex = -1;
        }

        // 6. Kurban (Servet Bey) az önce tamamlandıysa -> Gizemli Adam Teklif Panelini Aç!
        if (altinciKurbandaMiyiz)
        {
            altinciKurbandaMiyiz = false;
            if (!ucuncuSeviyeAktif) OyunuKaydet();
            GizemliAdamPaneliniAc();
            return;
        }

        if (!ucuncuSeviyeAktif) OyunuKaydet();
        YeniKurbanGetir();
    }

    private void GelistirmeHaklariniDusur()
    {
        string bildirim = "";

        if (vpnAlindi)
        {
            vpnKalanKurban--;
            if (vpnKalanKurban <= 0)
            {
                vpnKalanKurban = 0;
                vpnAlindi = false;
                bildirim += "<color=#FF4D4D><b>[UYARI]</b> VPN süresi doldu (3 kurban tamamlandı)! Yeni VPN almanız gerekiyor.</color>\n";
            }
            else
            {
                bildirim += "<color=#33E0E0><b>[BİLGİ]</b> VPN Kalan Hak: " + vpnKalanKurban + "/3</color>\n";
            }
        }

        if (sesDegistiriciAlindi)
        {
            sesDegistiriciKalanKurban--;
            if (sesDegistiriciKalanKurban <= 0)
            {
                sesDegistiriciKalanKurban = 0;
                sesDegistiriciAlindi = false;
                bildirim += "<color=#FF4D4D><b>[UYARI]</b> Ses Değiştirici süresi doldu (3 kurban tamamlandı)! Yenisini almanız gerekiyor.</color>\n";
            }
            else
            {
                bildirim += "<color=#FFB000><b>[BİLGİ]</b> Ses Değiştirici Kalan Hak: " + sesDegistiriciKalanKurban + "/3</color>\n";
            }
        }

        sonGelistirmeBildirimi = bildirim;
        UIGuncelle(true);
    }

    public void SucIsle(float rArtis, float gelir, float mEtki)
    {
        if (oyunBittiMi) return;

        float netGelir = gelir;
        if (gizemliAdamAnlasmasiYapildi && gelir > 0 && !(ucuncuSeviyeAktif && mafyaGoreviAktif))
        {
            float komisyon = gelir * komisyonOrani;
            netGelir = gelir - komisyon;
            Debug.Log("Gizemli adama %20 komisyon ödendi: " + (int)komisyon + " TL. Kasaya giren net: " + (int)netGelir + " TL");
        }

        // 7. Seviye Çaylak Senaryo Etkileri (Gelir & Risk)
        if (yedinciSeviyeAktif && gelir > 0f)
        {
            if (secilenCaylakIndex == 1) netGelir *= 0.75f; // Kerem (Gölge): %25 teknoloji payı alır
            else if (secilenCaylakIndex == 2) netGelir *= 1.40f; // Tarık (Tatlı Dil): +%40 ekstra ikna kazancı!
        }
        if (sayginlikSistemiAktif && secilenSayginlikYolu == 2 && gelir > 0f)
        {
            netGelir *= 1.20f; // Futbol Kulübü medya gücü: +%20 ekstra vurgun geliri!
        }

        para += netGelir;
        mutluluk += mEtki;

        float finalRisk = rArtis;
        if (mutluluk < 25f) finalRisk *= 1.2f; // Mutsuzken panik ve risk artar
        if (vpnAlindi) finalRisk *= 0.6f;      // VPN varsa risk azalır
        if (yedinciSeviyeAktif)
        {
            if (secilenCaylakIndex == 1) finalRisk *= 0.65f;      // Kerem (Gölge): %35 daha az risk!
            else if (secilenCaylakIndex == 2) finalRisk *= 1.30f; // Tarık (Tatlı Dil): %30 daha fazla risk!
            else if (secilenCaylakIndex == 3 && Random.Range(0f, 100f) < 18f)
            {
                finalRisk += 12f; // Emre (Hızlı): %18 ihtimalle acemi hatası -> +12 ekstra risk!
                sonGelistirmeBildirimi += "<color=#FFB000><b>[EMRE ACEMİ HATASI]</b> Emre operasyonda küçük bir iz bıraktı (+12 Risk)!</color>\n";
            }
        }
        SayginlikRiskEtkisiUygula(ref finalRisk);

        riskSeviyesi += finalRisk;

        mutluluk = Mathf.Clamp(mutluluk, 0, 100);
        riskSeviyesi = Mathf.Clamp(riskSeviyesi, 0, 100);
        UIGuncelle(true);

        if (mutluluk <= 0)
        {
            DelirdinSonu();
            return;
        }

        if (riskSeviyesi > 50f)
        {
            if (Random.Range(0f, 100f) < (riskSeviyesi - 50f) * 0.8f)
            {
                YakalanmaSorgusu();
                return;
            }
        }

        // Defne sevgiliyken her dolandırıcılık işleminde gizli işlerinden şüphelenmesi artar, ilgisizlikten mutluluğu düşer!
        if (kizArkadasTavlandi && !oyunBittiMi)
        {
            float supheArtis = 12f;
            if (yedinciSeviyeAktif && secilenCaylakIndex == 1) supheArtis = 6f;       // Kerem (Gölge): Dijital izleri temizler (şüphe yarıya iner)
            else if (yedinciSeviyeAktif && secilenCaylakIndex == 2) supheArtis = 16f; // Tarık (Tatlı Dil): Gösterişli tarzı şüpheyi artırır
            defneSuphe = Mathf.Clamp(defneSuphe + supheArtis, 0f, 100f);
            defneMutluluk = Mathf.Clamp(defneMutluluk - 6f, 0f, 100f);
            UIGuncelle(true);

            if (defneSuphe >= 100f || defneMutluluk <= 0f || (defneSuphe > 50f && Random.Range(0f, 100f) < (defneSuphe - 50f) * 0.8f))
            {
                DefneIhbarSorgusu();
            }
        }
    }

    public void DefneIhbarSorgusu()
    {
        OyunBittiEkraniGoster(
            "DEFNE SENİ İHBAR ETTİ!",
            "Defne ile yeterince ilgilenmedin ve şüphe seviyesi kontrolden çıktı!\nGizli işlerini ve telefon kayıtlarını fark eden Defne senden ayrıldı ve seni emniyete ihbar etti.\nPolis ekipleri kapına dayandı. Oyun Bitti!"
        );
    }

    // --- GİZEMLİ ADAM TEKLİFİ ---
    public void GizemliAdamPaneliniAc()
    {
        luksMarketAcildi = true;

        if (gizemliAdamPaneli != null)
        {
            SadeceAktifPaneliGoster(gizemliAdamPaneli);
        }
        else
        {
            GizemliAdamTeklifiniKabulEt();
        }
    }

    public void GizemliAdamTeklifiniKabulEt()
    {
        gizemliAdamAnlasmasiYapildi = true;
        komisyonOrani = 0.20f;
        luksMarketAcildi = true;
        kolayKurbanlarModu = true;
        envanterAcildi = true;
        suankiKurbanSirasi = 0;
        seciliKolayKurbanIndex = -1;
        kolayKurbanTamamlandi = new bool[10];

        KolayKurbanlariHazirla();

        AnaOyunEkraninaDon();
        YeniKurbanGetir();

        if (diyalogText != null)
        {
            string duyuru = "<color=#33E0E0><b>* YENİ ÖZELLİK: ENVANTER ÖZELLİĞİ AÇILDI! *</b></color>\n" +
                            "<color=#33FF66><b>[ANLAŞMA SAĞLANDI!]</b></color> 10 kişilik hedef listesi Envanterine eklendi (Kazancın %20'si komisyona gider).\n" +
                            "<color=#FFB000><b>* LÜKS MARKET AÇILDI! Marketten Ev ve Araba satın alabilirsin! *</b></color>\n\n";
            diyalogText.text = duyuru + diyalogText.text;
        }
    }

    public void GizemliAdamTeklifiniReddet()
    {
        if (gizemliAdamPaneli != null) gizemliAdamPaneli.SetActive(false);

        OyunBittiEkraniGoster(
            "YAKALANDIN!",
            "Adam seni ihbar etti ve yakalandın!\n\nOyun Bitti!"
        );
    }

    // --- ŞEHRİN EŞKİYASI: VURDURAN TEZCAN (SON 5 HEDEF BİTİNCE) ---
    public void VurduranTezcanPaneliniHazirla()
    {
        if (oyunIciGrubu == null) return;

        if (vurduranTezcanPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Vurduran_Tezcan_Paneli");
            if (mevcut != null)
            {
                vurduranTezcanPaneli = mevcut.gameObject;
            }
            else
            {
                vurduranTezcanPaneli = new GameObject("Vurduran_Tezcan_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                vurduranTezcanPaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var pRt = vurduranTezcanPaneli.GetComponent<RectTransform>();
                pRt.anchorMin = new Vector2(0.5f, 0.5f);
                pRt.anchorMax = new Vector2(0.5f, 0.5f);
                pRt.pivot = new Vector2(0.5f, 0.5f);
                pRt.anchoredPosition = Vector2.zero;
                pRt.sizeDelta = new Vector2(760f, 360f);

                var pImg = vurduranTezcanPaneli.GetComponent<Image>();
                Tema.PanelStili2(pImg.gameObject);

                // Başlık
                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(vurduranTezcanPaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(0f, 132f);
                bRt.sizeDelta = new Vector2(700f, 45f);

                var bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true;
                bTmp.fontSizeMin = 14f;
                bTmp.fontSizeMax = 24f;
                bTmp.alignment = TextAlignmentOptions.Center;
                bTmp.color = new Color(1f, 0.35f, 0.35f, 1f);
                bTmp.text = "<b>(!) ŞEHRİN EŞKİYASI: VURDURAN TEZCAN (!)</b>";

                // Açıklama
                GameObject aciklamaGo = new GameObject("Aciklama_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                aciklamaGo.transform.SetParent(vurduranTezcanPaneli.transform, false);
                var aRt = aciklamaGo.GetComponent<RectTransform>();
                aRt.anchorMin = new Vector2(0.5f, 0.5f);
                aRt.anchorMax = new Vector2(0.5f, 0.5f);
                aRt.pivot = new Vector2(0.5f, 0.5f);
                aRt.anchoredPosition = new Vector2(0f, 22f);
                aRt.sizeDelta = new Vector2(680f, 150f);

                vurduranTezcanAciklamaText = aciklamaGo.GetComponent<TextMeshProUGUI>();
                vurduranTezcanAciklamaText.enableAutoSizing = true;
                vurduranTezcanAciklamaText.fontSizeMin = 11f;
                vurduranTezcanAciklamaText.fontSizeMax = 16f;
                vurduranTezcanAciklamaText.alignment = TextAlignmentOptions.Center;
                vurduranTezcanAciklamaText.color = Tema.AnaYazi;

                // Kabul Et Butonu
                GameObject kabulGo = new GameObject("Button_TezcanKabul", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                kabulGo.transform.SetParent(vurduranTezcanPaneli.transform, false);
                var kRt = kabulGo.GetComponent<RectTransform>();
                kRt.anchorMin = new Vector2(0.5f, 0.5f);
                kRt.anchorMax = new Vector2(0.5f, 0.5f);
                kRt.pivot = new Vector2(0.5f, 0.5f);
                kRt.anchoredPosition = new Vector2(-180f, -105f);
                kRt.sizeDelta = new Vector2(320f, 80f);

                var kImg = kabulGo.GetComponent<Image>();
                kImg.color = new Color(0.14f, 0.48f, 0.24f, 1f);

                var kBtn = kabulGo.GetComponent<Button>();
                kBtn.onClick.AddListener(VurduranTezcanTeklifiniKabulEt);

                GameObject kTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                kTxtGo.transform.SetParent(kabulGo.transform, false);
                var ktRt = kTxtGo.GetComponent<RectTransform>();
                ktRt.anchorMin = Vector2.zero;
                ktRt.anchorMax = Vector2.one;
                ktRt.offsetMin = new Vector2(10f, 6f);
                ktRt.offsetMax = new Vector2(-10f, -6f);

                var ktTmp = kTxtGo.GetComponent<TextMeshProUGUI>();
                ktTmp.enableAutoSizing = true;
                ktTmp.fontSizeMin = 10f;
                ktTmp.fontSizeMax = 15f;
                ktTmp.alignment = TextAlignmentOptions.Center;
                ktTmp.color = Tema.AnaYazi;
                ktTmp.text = "<b>KABUL ET (Paranın Yarısını Ver)\n<size=12>Seni rahat bırakır, kaldığın yerden devam et</size></b>";

                // Reddet Butonu
                GameObject redGo = new GameObject("Button_TezcanReddet", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                redGo.transform.SetParent(vurduranTezcanPaneli.transform, false);
                var rRt = redGo.GetComponent<RectTransform>();
                rRt.anchorMin = new Vector2(0.5f, 0.5f);
                rRt.anchorMax = new Vector2(0.5f, 0.5f);
                rRt.pivot = new Vector2(0.5f, 0.5f);
                rRt.anchoredPosition = new Vector2(180f, -105f);
                rRt.sizeDelta = new Vector2(320f, 80f);

                var rImg = redGo.GetComponent<Image>();
                rImg.color = new Color(0.58f, 0.14f, 0.14f, 1f);

                var rBtn = redGo.GetComponent<Button>();
                rBtn.onClick.AddListener(VurduranTezcanTeklifiniReddet);

                GameObject rTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                rTxtGo.transform.SetParent(redGo.transform, false);
                var rtRt = rTxtGo.GetComponent<RectTransform>();
                rtRt.anchorMin = Vector2.zero;
                rtRt.anchorMax = Vector2.one;
                rtRt.offsetMin = new Vector2(10f, 6f);
                rtRt.offsetMax = new Vector2(-10f, -6f);

                var rtTmp = rTxtGo.GetComponent<TextMeshProUGUI>();
                rtTmp.enableAutoSizing = true;
                rtTmp.fontSizeMin = 10f;
                rtTmp.fontSizeMax = 15f;
                rtTmp.alignment = TextAlignmentOptions.Center;
                rtTmp.color = Tema.AnaYazi;
                rtTmp.text = "<b>KABUL ETME (Haraç Verme!)\n<size=12>Karşı çık ve sonuçlarına katlan</size></b>";
            }
        }

        if (vurduranTezcanPaneli != null && vurduranTezcanAciklamaText == null)
        {
            Transform aT = vurduranTezcanPaneli.transform.Find("Aciklama_Text");
            if (aT != null) vurduranTezcanAciklamaText = aT.GetComponent<TMP_Text>();
        }

        if (vurduranTezcanPaneli != null)
        {
            Transform kT = vurduranTezcanPaneli.transform.Find("Button_TezcanKabul");
            if (kT != null)
            {
                Button kb = kT.GetComponent<Button>();
                if (kb != null)
                {
                    kb.onClick = new Button.ButtonClickedEvent();
                    kb.onClick.AddListener(VurduranTezcanTeklifiniKabulEt);
                }
            }
            Transform rT = vurduranTezcanPaneli.transform.Find("Button_TezcanReddet");
            if (rT != null)
            {
                Button rb = rT.GetComponent<Button>();
                if (rb != null)
                {
                    rb.onClick = new Button.ButtonClickedEvent();
                    rb.onClick.AddListener(VurduranTezcanTeklifiniReddet);
                }
            }
        }
    }

    public void VurduranTezcanPaneliniAc()
    {
        VurduranTezcanPaneliniHazirla();
        int yarisi = Mathf.RoundToInt(para * 0.5f);

        if (vurduranTezcanAciklamaText != null)
        {
            vurduranTezcanAciklamaText.text =
                "Son 5 hedefi de bitirdikten sonra kapın sertçe çalındı!\n" +
                "Karşında şehrin namlı eşkiyası <b><color=#FF4D4D>Vurduran Tezcan</color></b> ve adamları duruyor:\n\n" +
                "<i>\"Şehirde büyük vurgun yapmışsın, kuşlar bize her şeyi ötüyor! Seni rahat bırakmamız için şu an elinde olan paranın yarısını (<b><color=#FFB000>" + yarisi + " TL</color></b>) hemen masaya koyacaksın!\"</i>";
        }

        if (vurduranTezcanPaneli != null)
        {
            SadeceAktifPaneliGoster(vurduranTezcanPaneli);
        }
    }

    public void VurduranTezcanTeklifiniKabulEt()
    {
        vurduranTezcanOlayiYasandi = true;
        kacakBahisOzelligiAcildi = true;
        float kesilenMiktar = Mathf.Floor(para * 0.5f);
        para -= kesilenMiktar;
        if (para < 0f) para = 0f;

        // Gizemli Adamın verdiği listedeki kurbanlar bittiği için artık "Kurban Listesi" (10 + 10 = 20 yeni kurban) moduna geç!
        YeniKurbanListesiModunuBaslat();
        KacakBahisPaneliniHazirla();

        AnaOyunEkraninaDon();
        if (cokluSlotBarObjesi != null) cokluSlotBarObjesi.SetActive(true);
        CokluSlotBarGuncelle();
        SecenekButonlariniGizle();
        suankiKurban = null;

        if (diyalogText != null)
        {
            diyalogText.text =
                "<b><color=#33FF66>[VURDURAN TEZCAN İLE ANLAŞILDI - KALDIĞIN YERDEN DEVAM EDİYORSUN!]</color></b>\n" +
                "Eldeki paranın yarısını (<b>-" + (int)kesilenMiktar + " TL</b>) Vurduran Tezcan'a verdin. Tezcan seni rahat bıraktı!\n\n" +
                "<b><color=#33E0E0>* YENİ KURBAN LİSTESİ HAZIRLANDI (0/20 Kurban) *</color></b>\n" +
                "• Gizemli adamın verdiği liste bittiği için Envanterdeki listenin adı artık <b>Kurban Listesi</b> oldu! Her biten kurbanın yerine 1 defa yenisi gelir (Toplam 20 kurban sonunda <b>3. Seviye</b> açılır).\n" +
                "• Sağdaki <b><color=#FFB000>Kaçak Bahis Sitesi</color></b> butonundan siteni kurup <b>+5.000 TL pasif gelir</b> kazanabilirsin!";
        }
        UIGuncelle(true);
    }

    public void VurduranTezcanTeklifiniReddet()
    {
        vurduranTezcanOlayiYasandi = true;
        kacakBahisOzelligiAcildi = true;
        para = 0f; // Tüm para sıfırlanır

        // Gizemli Adamın verdiği listedeki kurbanlar bittiği için artık "Kurban Listesi" (10 + 10 = 20 yeni kurban) moduna geç!
        YeniKurbanListesiModunuBaslat();
        KacakBahisPaneliniHazirla();

        AnaOyunEkraninaDon();
        if (cokluSlotBarObjesi != null) cokluSlotBarObjesi.SetActive(true);
        CokluSlotBarGuncelle();
        SecenekButonlariniGizle();
        suankiKurban = null;

        if (diyalogText != null)
        {
            diyalogText.text =
                "<b><color=#FF4D4D>[VURDURAN TEZCAN'IN ADAMLARI SENİ DARP ETTİ VE TÜM PARANI ALDI!]</color></b>\n" +
                "Teklifi reddettiğin için Tezcan'ın adamları seni darp etti ve kasandaki tüm paran sıfırlandı (<b>0 TL</b>)!\n\n" +
                "<b><color=#33E0E0>* YENİ KURBAN LİSTESİ HAZIRLANDI (0/20 Kurban) *</color></b>\n" +
                "• Gizemli adamın listesi bittiği için Envanterdeki listenin adı artık <b>Kurban Listesi</b> oldu! Her biten kurbanın yerine 1 defa yenisi gelir (Toplam 20 kurban sonunda <b>3. Seviye</b> açılır).\n" +
                "• Sağdaki <b><color=#FFB000>Kaçak Bahis Sitesi</color></b> butonundan siteni kurup <b>+5.000 TL pasif gelir</b> elde etmek için <b>[+ Hat 1/2/3]</b> veya <b>Envanter</b>'den hedef seç!";
        }
        UIGuncelle(true);
    }

    public void YeniKurbanListesiModunuBaslat()
    {
        kurbanListesiModuAktif = true;
        tamamlananKurbanListesiSayisi = 0;
        ucuncuSeviyeGosterildi = false;
        ucuncuSeviyeAktif = false;
        kurbanListesiYedekGeldi = new bool[10];
        kolayKurbanTamamlandi = new bool[10];

        KurbanListesi20Hazirla();
        kolayKurbanlar = new KurbanVerisi[10];
        for (int i = 0; i < 10; i++)
        {
            kolayKurbanlar[i] = kurbanListesiIlk10[i];
        }

        AktifSlotlariSifirla();
        hedefHafizasi = new AktifHedefSlotu[10];
        HedefHafizasiniHazirla();
        EnvanterGuncelle();
    }

    // --- KAÇAK BAHİS SİTESİ KURMA (3 ADIMLI GÖREV) & PASİF GELİR SİSTEMİ ---
    public void KacakBahisPaneliniHazirla()
    {
        if (oyunIciGrubu == null) return;

        // Sağ menüde Envanter butonunun üstünde "Kaçak Bahis Sitesi" açma butonu oluştur
        if (kurbanPaneli != null && kacakBahisButonuObjesi == null)
        {
            Transform mevcutBtn = kurbanPaneli.transform.Find("Button_KacakBahis");
            if (mevcutBtn != null)
            {
                kacakBahisButonuObjesi = mevcutBtn.gameObject;
            }
            else
            {
                kacakBahisButonuObjesi = new GameObject("Button_KacakBahis", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                kacakBahisButonuObjesi.transform.SetParent(kurbanPaneli.transform, false);

                var bRt = kacakBahisButonuObjesi.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(280f, -56f);
                bRt.sizeDelta = new Vector2(190f, 28f);

                var bImg = kacakBahisButonuObjesi.GetComponent<Image>();
                Tema.ButonStili2(kacakBahisButonuObjesi.GetComponent<Button>(), Tema.Rol.Normal);

                GameObject bTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                bTxtGo.transform.SetParent(kacakBahisButonuObjesi.transform, false);
                var btRt = bTxtGo.GetComponent<RectTransform>();
                btRt.anchorMin = Vector2.zero;
                btRt.anchorMax = Vector2.one;
                btRt.offsetMin = new Vector2(4f, 2f);
                btRt.offsetMax = new Vector2(-4f, -2f);

                var btTmp = bTxtGo.GetComponent<TextMeshProUGUI>();
                btTmp.enableAutoSizing = true;
                btTmp.fontSizeMin = 8.5f;
                btTmp.fontSizeMax = 12f;
                btTmp.alignment = TextAlignmentOptions.Center;
                btTmp.color = Tema.AnaYazi;
                btTmp.text = "<b>Kaçak Bahis Sitesi</b>";
            }
        }

        if (kacakBahisButonuObjesi != null)
        {
            Button kbBtn = kacakBahisButonuObjesi.GetComponent<Button>();
            if (kbBtn != null)
            {
                kbBtn.onClick = new Button.ButtonClickedEvent();
                kbBtn.onClick.AddListener(() => KacakBahisPaneliAcKapat(true));
            }
            kacakBahisButonuObjesi.SetActive(kacakBahisOzelligiAcildi);
        }

        // Kaçak Bahis Sitesi Kurulum Paneli
        if (kacakBahisPaneli == null)
        {
            Transform mevcutPanel = oyunIciGrubu.transform.Find("Kacak_Bahis_Paneli");
            if (mevcutPanel != null)
            {
                kacakBahisPaneli = mevcutPanel.gameObject;
            }
            else
            {
                kacakBahisPaneli = new GameObject("Kacak_Bahis_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                kacakBahisPaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var pRt = kacakBahisPaneli.GetComponent<RectTransform>();
                pRt.anchorMin = new Vector2(0.5f, 0.5f);
                pRt.anchorMax = new Vector2(0.5f, 0.5f);
                pRt.pivot = new Vector2(0.5f, 0.5f);
                pRt.anchoredPosition = Vector2.zero;
                pRt.sizeDelta = new Vector2(760f, 380f);

                var pImg = kacakBahisPaneli.GetComponent<Image>();
                Tema.PanelStili2(pImg.gameObject);

                // Başlık
                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(kacakBahisPaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(0f, 152f);
                bRt.sizeDelta = new Vector2(700f, 38f);

                var bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true;
                bTmp.fontSizeMin = 13f;
                bTmp.fontSizeMax = 21f;
                bTmp.alignment = TextAlignmentOptions.Center;
                bTmp.color = new Color(0.95f, 0.65f, 1f, 1f);
                bTmp.text = "<b>* KAÇAK BAHİS SİTESİ KURULUM MERKEZİ (PASİF GELİR GÖREVİ) *</b>";

                // Durum ve Görev Açıklaması
                GameObject durumGo = new GameObject("Durum_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                durumGo.transform.SetParent(kacakBahisPaneli.transform, false);
                var dRt = durumGo.GetComponent<RectTransform>();
                dRt.anchorMin = new Vector2(0.5f, 0.5f);
                dRt.anchorMax = new Vector2(0.5f, 0.5f);
                dRt.pivot = new Vector2(0.5f, 0.5f);
                dRt.anchoredPosition = new Vector2(0f, 92f);
                dRt.sizeDelta = new Vector2(700f, 70f);

                kacakBahisDurumText = durumGo.GetComponent<TextMeshProUGUI>();
                kacakBahisDurumText.enableAutoSizing = true;
                kacakBahisDurumText.fontSizeMin = 10f;
                kacakBahisDurumText.fontSizeMax = 14f;
                kacakBahisDurumText.alignment = TextAlignmentOptions.Center;
                kacakBahisDurumText.color = Tema.AnaYazi;

                // 3 Adımlı Görev Butonları
                string[] btnAdlari = { "Btn_Adim1_Sunucu", "Btn_Adim2_Ekipman", "Btn_Adim3_Reklam" };
                float[] btnYLer = { 25f, -30f, -85f };

                for (int i = 0; i < 3; i++)
                {
                    GameObject adimBtnGo = new GameObject(btnAdlari[i], typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                    adimBtnGo.transform.SetParent(kacakBahisPaneli.transform, false);
                    var aRt = adimBtnGo.GetComponent<RectTransform>();
                    aRt.anchorMin = new Vector2(0.5f, 0.5f);
                    aRt.anchorMax = new Vector2(0.5f, 0.5f);
                    aRt.pivot = new Vector2(0.5f, 0.5f);
                    aRt.anchoredPosition = new Vector2(0f, btnYLer[i]);
                    aRt.sizeDelta = new Vector2(620f, 44f);

                    var aImg = adimBtnGo.GetComponent<Image>();
                    aImg.color = new Color(0.18f, 0.25f, 0.38f, 1f);

                    GameObject aTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                    aTxtGo.transform.SetParent(adimBtnGo.transform, false);
                    var atRt = aTxtGo.GetComponent<RectTransform>();
                    atRt.anchorMin = Vector2.zero;
                    atRt.anchorMax = Vector2.one;
                    atRt.offsetMin = new Vector2(10f, 4f);
                    atRt.offsetMax = new Vector2(-10f, -4f);

                    var atTmp = aTxtGo.GetComponent<TextMeshProUGUI>();
                    atTmp.enableAutoSizing = true;
                    atTmp.fontSizeMin = 10f;
                    atTmp.fontSizeMax = 14.5f;
                    atTmp.alignment = TextAlignmentOptions.Center;
                    atTmp.color = Tema.AnaYazi;
                }

                // Çıkış Butonu
                GameObject kapatGo = new GameObject("Button_KacakBahisKapat", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                kapatGo.transform.SetParent(kacakBahisPaneli.transform, false);
                var kpRt = kapatGo.GetComponent<RectTransform>();
                kpRt.anchorMin = new Vector2(0.5f, 0.5f);
                kpRt.anchorMax = new Vector2(0.5f, 0.5f);
                kpRt.pivot = new Vector2(0.5f, 0.5f);
                kpRt.anchoredPosition = new Vector2(0f, -148f);
                kpRt.sizeDelta = new Vector2(260f, 38f);

                var kpImg = kapatGo.GetComponent<Image>();
                kpImg.color = new Color(0.55f, 0.16f, 0.16f, 1f);

                GameObject kpTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                kpTxtGo.transform.SetParent(kapatGo.transform, false);
                var kptRt = kpTxtGo.GetComponent<RectTransform>();
                kptRt.anchorMin = Vector2.zero;
                kptRt.anchorMax = Vector2.one;
                kptRt.offsetMin = Vector2.zero;
                kptRt.offsetMax = Vector2.zero;

                var kptTmp = kpTxtGo.GetComponent<TextMeshProUGUI>();
                kptTmp.enableAutoSizing = true;
                kptTmp.fontSizeMin = 10f;
                kptTmp.fontSizeMax = 14f;
                kptTmp.alignment = TextAlignmentOptions.Center;
                kptTmp.color = Tema.AnaYazi;
                kptTmp.text = "<b>GERİ DÖN (Dolandırıcılığa Devam Et)</b>";
            }
        }

        if (kacakBahisPaneli != null)
        {
            if (kacakBahisDurumText == null)
            {
                Transform dT = kacakBahisPaneli.transform.Find("Durum_Text");
                if (dT != null) kacakBahisDurumText = dT.GetComponent<TMP_Text>();
            }

            Transform b1 = kacakBahisPaneli.transform.Find("Btn_Adim1_Sunucu");
            if (b1 != null)
            {
                bahisSunucuBtn = b1.GetComponent<Button>();
                bahisSunucuBtn.onClick = new Button.ButtonClickedEvent();
                bahisSunucuBtn.onClick.AddListener(BahisSunucuSatinAl);
            }

            Transform b2 = kacakBahisPaneli.transform.Find("Btn_Adim2_Ekipman");
            if (b2 != null)
            {
                bahisEkipmanBtn = b2.GetComponent<Button>();
                bahisEkipmanBtn.onClick = new Button.ButtonClickedEvent();
                bahisEkipmanBtn.onClick.AddListener(BahisEkipmanSatinAl);
            }

            Transform b3 = kacakBahisPaneli.transform.Find("Btn_Adim3_Reklam");
            if (b3 != null)
            {
                bahisReklamBtn = b3.GetComponent<Button>();
                bahisReklamBtn.onClick = new Button.ButtonClickedEvent();
                bahisReklamBtn.onClick.AddListener(BahisReklamAnlasmasiYap);
            }

            Transform bKapat = kacakBahisPaneli.transform.Find("Button_KacakBahisKapat");
            if (bKapat != null)
            {
                Button kpB = bKapat.GetComponent<Button>();
                kpB.onClick = new Button.ButtonClickedEvent();
                kpB.onClick.AddListener(() => KacakBahisPaneliAcKapat(false));
            }
        }
    }

    public void KacakBahisPaneliAcKapat(bool ac)
    {
        KacakBahisPaneliniHazirla();
        if (ac)
        {
            if (kacakBahisPaneli != null)
            {
                SadeceAktifPaneliGoster(kacakBahisPaneli);
                KacakBahisPaneliniGuncelle();
            }
        }
        else
        {
            AnaOyunEkraninaDon();
        }
    }

    public void KacakBahisPaneliniGuncelle()
    {
        if (kacakBahisPaneli == null) return;

        if (kacakBahisDurumText != null)
        {
            if (kacakBahisSitesiKuruldu)
            {
                kacakBahisDurumText.text =
                    "<b><color=#33FF66>* TEBRİKLER! KAÇAK BAHİS SİTESİ AKTİF VE ÇALIŞIYOR! *</color></b>\n" +
                    "Mevcut Kasan: <b><color=#FFB000>" + (int)para + " TL</color></b> | Pasif Gelir: <b><color=#33FF66>Her Dolandırıcılık İşleminde +" + (int)bahisPasifGelirMiktari + " TL</color></b>\n" +
                    "<i>Artık tamamladığın her hedeften sonra ekstra +" + (int)bahisPasifGelirMiktari + " TL bahis geliri otomatik olarak kasana eklenir!</i>";
            }
            else
            {
                int tamamlananAdim = (bahisSunucuAlindi ? 1 : 0) + (bahisEkipmanAlindi ? 1 : 0) + (bahisReklamAlindi ? 1 : 0);
                kacakBahisDurumText.text =
                    "<b>Görev İlerlemesi: <color=#FFB000>" + tamamlananAdim + "/3 Adım Tamamlandı</color></b> | Mevcut Kasan: <b><color=#33FF66>" + (int)para + " TL</color></b>\n" +
                    "Siteyi kurmak için sırasıyla <b>1. Sunucu -> 2. Ekipman -> 3. Reklam Anlaşmalarını</b> tamamla.\n" +
                    "<i>Para biriktirmek için geri dönüp hedefleri dolandırmaya devam et! Site kurulunca her işlemde <b>+" + (int)bahisPasifGelirMiktari + " TL pasif gelir</b> verir.</i>";
            }
        }

        // Adım 1: Sunucu Al (25.000 TL)
        if (bahisSunucuBtn != null)
        {
            TMP_Text t1 = bahisSunucuBtn.GetComponentInChildren<TMP_Text>();
            Image img1 = bahisSunucuBtn.GetComponent<Image>();
            if (bahisSunucuAlindi)
            {
                bahisSunucuBtn.interactable = false;
                if (img1 != null) img1.color = new Color(0.12f, 0.42f, 0.22f, 1f);
                if (t1 != null) t1.text = "<b>[ADIM 1/3 TAMAMLANDI +] Yurt Dışı Korumalı Bahis Sunucusu Alındı</b>";
            }
            else
            {
                bahisSunucuBtn.interactable = true;
                if (img1 != null) img1.color = para >= BAHIS_SUNUCU_FIYAT ? new Color(0.18f, 0.48f, 0.28f, 1f) : new Color(0.25f, 0.25f, 0.35f, 1f);
                if (t1 != null) t1.text = "<b>ADIM 1/3: Yurt Dışı Bahis Sunucusu Satın Al (" + (int)BAHIS_SUNUCU_FIYAT + " TL)</b>" + (para < BAHIS_SUNUCU_FIYAT ? " <color=#FF4D4D>[Para Biriktir]</color>" : " <color=#33FF66>[SATIN AL]</color>");
            }
        }

        // Adım 2: Ekipman Al (50.000 TL)
        if (bahisEkipmanBtn != null)
        {
            TMP_Text t2 = bahisEkipmanBtn.GetComponentInChildren<TMP_Text>();
            Image img2 = bahisEkipmanBtn.GetComponent<Image>();
            if (bahisEkipmanAlindi)
            {
                bahisEkipmanBtn.interactable = false;
                if (img2 != null) img2.color = new Color(0.12f, 0.42f, 0.22f, 1f);
                if (t2 != null) t2.text = "<b>[ADIM 2/3 TAMAMLANDI +] Bahis Altyapı ve Yazılım Ekipmanları Alındı</b>";
            }
            else if (!bahisSunucuAlindi)
            {
                bahisEkipmanBtn.interactable = false;
                if (img2 != null) img2.color = new Color(0.18f, 0.18f, 0.22f, 0.85f);
                if (t2 != null) t2.text = "<color=#2E9E4F><b>ADIM 2/3: Bahis Altyapı Ekipmanları Al (" + (int)BAHIS_EKIPMAN_FIYAT + " TL) [Önce 1. Adımı Tamamla]</b></color>";
            }
            else
            {
                bahisEkipmanBtn.interactable = true;
                if (img2 != null) img2.color = para >= BAHIS_EKIPMAN_FIYAT ? new Color(0.18f, 0.48f, 0.28f, 1f) : new Color(0.25f, 0.25f, 0.35f, 1f);
                if (t2 != null) t2.text = "<b>ADIM 2/3: Bahis Altyapı Ekipmanları Satın Al (" + (int)BAHIS_EKIPMAN_FIYAT + " TL)</b>" + (para < BAHIS_EKIPMAN_FIYAT ? " <color=#FF4D4D>[Para Biriktir]</color>" : " <color=#33FF66>[SATIN AL]</color>");
            }
        }

        // Adım 3: Reklam Anlaşmaları (100.000 TL)
        if (bahisReklamBtn != null)
        {
            TMP_Text t3 = bahisReklamBtn.GetComponentInChildren<TMP_Text>();
            Image img3 = bahisReklamBtn.GetComponent<Image>();
            if (bahisReklamAlindi)
            {
                bahisReklamBtn.interactable = false;
                if (img3 != null) img3.color = new Color(0.12f, 0.42f, 0.22f, 1f);
                if (t3 != null) t3.text = "<b>[ADIM 3/3 TAMAMLANDI +] Reklam Anlaşmaları Yapıldı - Site Yayında!</b>";
            }
            else if (!bahisEkipmanAlindi)
            {
                bahisReklamBtn.interactable = false;
                if (img3 != null) img3.color = new Color(0.18f, 0.18f, 0.22f, 0.85f);
                if (t3 != null) t3.text = "<color=#2E9E4F><b>ADIM 3/3: Reklam Anlaşmalarını Tamamla (" + (int)BAHIS_REKLAM_FIYAT + " TL) [Önce 2. Adımı Tamamla]</b></color>";
            }
            else
            {
                bahisReklamBtn.interactable = true;
                if (img3 != null) img3.color = para >= BAHIS_REKLAM_FIYAT ? new Color(0.18f, 0.48f, 0.28f, 1f) : new Color(0.25f, 0.25f, 0.35f, 1f);
                if (t3 != null) t3.text = "<b>ADIM 3/3: Reklam Anlaşmalarını Tamamla ve Siteyi Kur (" + (int)BAHIS_REKLAM_FIYAT + " TL)</b>" + (para < BAHIS_REKLAM_FIYAT ? " <color=#FF4D4D>[Para Biriktir]</color>" : " <color=#33FF66>[TAMAMLA]</color>");
            }
        }
    }

    public void BahisSunucuSatinAl()
    {
        if (bahisSunucuAlindi) return;
        if (para >= BAHIS_SUNUCU_FIYAT)
        {
            para -= BAHIS_SUNUCU_FIYAT;
            bahisSunucuAlindi = true;
            SesYoneticisi.Cal("onay");
            UIGuncelle(true);
            KacakBahisPaneliniGuncelle();
            EnvanterGuncelle();
        }
        else
        {
            if (kacakBahisDurumText != null)
                kacakBahisDurumText.text = "<color=#FF4D4D><b>[YETERSİZ BAKİYE!]</b> Sunucu almak için <b>" + ((int)BAHIS_SUNUCU_FIYAT).ToString("N0") + " TL</b> gerekiyor! Geri dönüp dolandırıcılık yaparak para biriktir.</color>";
            YetersizBakiyeUyarisiGoster(BAHIS_SUNUCU_FIYAT);
        }
    }

    public void BahisEkipmanSatinAl()
    {
        if (!bahisSunucuAlindi || bahisEkipmanAlindi) return;
        if (para >= BAHIS_EKIPMAN_FIYAT)
        {
            para -= BAHIS_EKIPMAN_FIYAT;
            bahisEkipmanAlindi = true;
            SesYoneticisi.Cal("onay");
            UIGuncelle(true);
            KacakBahisPaneliniGuncelle();
            EnvanterGuncelle();
        }
        else
        {
            if (kacakBahisDurumText != null)
                kacakBahisDurumText.text = "<color=#FF4D4D><b>[YETERSİZ BAKİYE!]</b> Ekipman almak için <b>" + ((int)BAHIS_EKIPMAN_FIYAT).ToString("N0") + " TL</b> gerekiyor! Geri dönüp dolandırıcılık yaparak para biriktir.</color>";
            YetersizBakiyeUyarisiGoster(BAHIS_EKIPMAN_FIYAT);
        }
    }

    public void BahisReklamAnlasmasiYap()
    {
        if (!bahisSunucuAlindi || !bahisEkipmanAlindi || bahisReklamAlindi) return;
        if (para >= BAHIS_REKLAM_FIYAT)
        {
            para -= BAHIS_REKLAM_FIYAT;
            bahisReklamAlindi = true;
            SesYoneticisi.Cal("onay");
            kacakBahisSitesiKuruldu = true;
            UIGuncelle(true);
            KacakBahisPaneliniGuncelle();
            EnvanterGuncelle();
        }
        else
        {
            if (kacakBahisDurumText != null)
                kacakBahisDurumText.text = "<color=#FF4D4D><b>[YETERSİZ BAKİYE!]</b> Reklam anlaşmaları için <b>" + ((int)BAHIS_REKLAM_FIYAT).ToString("N0") + " TL</b> gerekiyor! Geri dönüp dolandırıcılık yaparak para biriktir.</color>";
            YetersizBakiyeUyarisiGoster(BAHIS_REKLAM_FIYAT);
        }
    }

    // --- ENVANTER VE GİZEMLİ LİSTE ---
    public void EnvanterAcKapat(bool ac)
    {
        if (ac)
        {
            if (envanterPaneli != null)
            {
                SadeceAktifPaneliGoster(envanterPaneli);
                if (gizemliListePaneli != null) gizemliListePaneli.SetActive(false);
                EnvanterGuncelle();
            }
        }
        else
        {
            AnaOyunEkraninaDon();
        }
    }

    public void EnvanterGuncelle()
    {
        if (envanterIcerikText != null)
        {
            string vpnDurum = vpnAlindi
                ? "<color=#33FF66>Aktif (" + vpnKalanKurban + "/3 Hak Kaldı)</color>"
                : "<color=#2E9E4F>Yok (Marketten Alınabilir)</color>";

            string sesDurum = sesDegistiriciAlindi
                ? "<color=#33FF66>Aktif (" + sesDegistiriciKalanKurban + "/3 Hak Kaldı)</color>"
                : "<color=#2E9E4F>Yok (Marketten Alınabilir)</color>";

            string evDurum = evAlindi
                ? "<color=#33FF66>Kiralandı + (3 Günde 1 +%10 Mutluluk)</color>"
                : "<color=#2E9E4F>Yok (Lüks Market: 20.000 TL | 3 Günde 1 +%10)</color>";

            string arabaDurum = arabaAlindi
                ? "<color=#33FF66>Satın Alındı + (3 Günde 1 +%20 Mutluluk)</color>"
                : "<color=#2E9E4F>Yok (Lüks Market: 1.000.000 TL | 3 Günde 1 +%20)</color>";

            string listeBaslik = kurbanListesiModuAktif
                ? "<b><color=#FFB000>* Kurban Listesi:</color></b> "
                : "<b><color=#FFB000>* Gizemli Adamın Listesi:</color></b> ";

            string listeDurum = !gizemliAdamAnlasmasiYapildi
                ? "<color=#2E9E4F>Yok</color>"
                : (kurbanListesiModuAktif
                    ? "<color=#FFB000>Aktif + (" + tamamlananKurbanListesiSayisi + "/" + TOPLAM_KURBAN_LISTESI_HEDEFI + " Kurban Tamamlandı - Aşağıdan Seç)</color>"
                    : "<color=#FFB000>Envanterde Mevcut + (Aşağıdaki butondan 10 ismi gör ve seç)</color>");

            string bahisDurum = kacakBahisCoktu
                ? "<color=#FF4D4D>Çöktü! (4. Seviyede Kapatıldı - Pasif Gelir Bitti)</color>"
                : (!kacakBahisOzelligiAcildi
                    ? "<color=#2E9E4F>Kilitli (Vurduran Tezcan Sonrası Açılır)</color>"
                    : (kacakBahisSitesiKuruldu
                        ? "<color=#33FF66>Kuruldu + (Her İşlemde +" + (int)bahisPasifGelirMiktari + " TL Pasif Gelir)</color>"
                        : "<color=#FFB000>Kurulum Aşamasında (" + ((bahisSunucuAlindi ? 1 : 0) + (bahisEkipmanAlindi ? 1 : 0) + (bahisReklamAlindi ? 1 : 0)) + "/3 Adım)</color>"));

            string fonSatiri = yatirimFonuAcildi
                ? "\n\n<b><color=#33FF66>Yatırım Fonu (Ersan Seçil):</color></b> " +
                  (dorduncuSeviyeBitti
                      ? "<color=#FF4D4D>Ersan Seçil Yurt Dışına Kaçtı! (Tüm Para Kaybedildi)</color>"
                      : "<color=#FFB000>" + yatirimFonuAdimIndex + "/10 Adım Tamamlandı (Toplam Yatırılan: " + (int)fonaYatirilanToplamPara + " TL)</color>")
                : "";

            envanterIcerikText.text =
                "<b><color=#33E0E0>VPN:</color></b> " + vpnDurum + "\n\n" +
                "<b><color=#FFB000>Ses Değiştirici:</color></b> " + sesDurum + "\n\n" +
                "<b><color=#33FF66>Lüks Ev (Rezidans):</color></b> " + evDurum + "\n\n" +
                "<b><color=#FFB000>Süper Spor Araba:</color></b> " + arabaDurum + "\n\n" +
                "<b><color=#FFB000>Kaçak Bahis Sitesi:</color></b> " + bahisDurum + fonSatiri + "\n\n" +
                listeBaslik + listeDurum;
        }

        // Envanter içindeki liste açma butonunun adını da güncelle ("Gizemli Adamın 10 Kişilik Listesini Gör" -> "Kurban Listesi")
        if (envanterPaneli != null)
        {
            Transform listeBtnT = envanterPaneli.transform.Find("Button_GizemliListe");
            if (listeBtnT != null)
            {
                // 3. Seviyede Bahaddin Uman henüz aramadıysa (2'li seçim aşamasındaysak) çakışma olmaması için Kurban Listesi butonunu gizle!
                bool listeButonuGorunsun = !(ucuncuSeviyeAktif && !bahaddinUmanAnlasmali);
                listeBtnT.gameObject.SetActive(listeButonuGorunsun);

                TMP_Text lbTmp = listeBtnT.GetComponentInChildren<TMP_Text>();
                if (lbTmp != null)
                {
                    if (ucuncuSeviyeAktif && bahaddinUmanAnlasmali)
                        lbTmp.text = "<b><color=#33FF66>Kurban Listesi (Gün " + suankiGun + " - Sürekli Yenilenen)</color></b>";
                    else if (kurbanListesiModuAktif)
                        lbTmp.text = "<b><color=#33FF66>Kurban Listesi (" + tamamlananKurbanListesiSayisi + "/" + TOPLAM_KURBAN_LISTESI_HEDEFI + ")</color></b>";
                    else
                        lbTmp.text = "<b><color=#33FF66>Gizemli Adamın 10 Kişilik Listesini Gör</color></b>";
                }
            }
        }
    }

    public void GizemliListeyiAcKapat(bool ac)
    {
        if (gizemliListePaneli != null)
        {
            gizemliListePaneli.transform.SetAsLastSibling();
            gizemliListePaneli.SetActive(ac);

            if (ac)
            {
                KolayKurbanlariHazirla();
                HedefHafizasiniHazirla();
                if (kolayKurbanTamamlandi == null || kolayKurbanTamamlandi.Length < 10)
                {
                    kolayKurbanTamamlandi = new bool[10];
                }

                // Başlıkta Gizemli Adamın listesi bittiyse sadece "KURBAN LİSTESİ" olarak göster
                Transform baslikT = gizemliListePaneli.transform.Find("Baslik");
                if (baslikT != null)
                {
                    TMP_Text bTmp = baslikT.GetComponent<TMP_Text>();
                    if (bTmp != null)
                    {
                        if (ucuncuSeviyeAktif && bahaddinUmanAnlasmali)
                        {
                            bTmp.text = "<b><size=18><color=#33FF66>KURBAN LİSTESİ (GÜN " + suankiGun + " | " + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + " Kurban)</color> <color=#FFB000>[Her Bitenin Yerine Yeni Kurban Gelir]</color></size></b>";
                        }
                        else if (kurbanListesiModuAktif)
                        {
                            int aktifSayi = AktifSlotSayisi();
                            float yorg = Mathf.Round((aktifSayi / (float)MAX_ESZAMANLI_HEDEF) * 100f);
                            string yRenk = aktifSayi >= MAX_ESZAMANLI_HEDEF ? "#FF4D4D" : "#33FF66";
                            bTmp.text = "<b><size=18><color=#33FF66>KURBAN LİSTESİ (" + tamamlananKurbanListesiSayisi + "/" + TOPLAM_KURBAN_LISTESI_HEDEFI + " Tamamlandı)</color> <color=" + yRenk + ">[Aktif Hat: " + aktifSayi + "/3 | Yorgunluk: %" + (int)yorg + "]</color></size></b>";
                        }
                        else if (ikinciSeviyeAktif)
                        {
                            int aktifSayi = AktifSlotSayisi();
                            float yorg = Mathf.Round((aktifSayi / (float)MAX_ESZAMANLI_HEDEF) * 100f);
                            string yRenk = aktifSayi >= MAX_ESZAMANLI_HEDEF ? "#FF4D4D" : "#33FF66";
                            bTmp.text = "<b><size=18><color=#33FF66>2. SEVİYE: ÇOKLU HEDEF LİSTESİ</color> <color=" + yRenk + ">[Aktif Hat: " + aktifSayi + "/3 | Yorgunluk: %" + (int)yorg + "]</color></size></b>";
                        }
                        else
                        {
                            bTmp.text = "<b><size=21><color=#33FF66>10 KİŞİLİK HEDEF LİSTESİ (İstediğin İsme Tıklayarak Seç)</color></size></b>";
                        }
                    }
                }

                // 10 hedef butonunun yazılarını ve tıklanabilirliğini güncelle
                for (int i = 0; i < 10; i++)
                {
                    Transform btnT = gizemliListePaneli.transform.Find("HedefBtn_" + i);
                    if (btnT != null && i < kolayKurbanlar.Length)
                    {
                        Button b = btnT.GetComponent<Button>();
                        TMP_Text t = btnT.GetComponentInChildren<TMP_Text>();
                        bool bitti = kolayKurbanTamamlandi[i];
                        bool cokluBarAktif = (!ucuncuSeviyeAktif || bahaddinUmanAnlasmali);
                        int aktifHatNo = cokluBarAktif ? HedefHangiSlotta(i) : -1;
                        bool hafizadaVar = (cokluBarAktif && hedefHafizasi != null && i < hedefHafizasi.Length && hedefHafizasi[i] != null && hedefHafizasi[i].doluMu);
                        bool yedekGelmis = (kurbanListesiModuAktif && !ucuncuSeviyeAktif && kurbanListesiYedekGeldi != null && i < kurbanListesiYedekGeldi.Length && kurbanListesiYedekGeldi[i]);
                        string yeniEtiketi = (yedekGelmis && !bitti) ? " <color=#33FF66>[YENİ]</color>" : "";

                        if (b != null) b.interactable = !bitti;
                        if (t != null)
                        {
                            if (bitti)
                            {
                                t.text = "<color=#2E9E4F>" + (i + 1) + ". " + kolayKurbanlar[i].kurbanTanimi + " [+ Tamamlandı]</color>";
                            }
                            else if (aktifHatNo >= 0)
                            {
                                int adim = aktifSlotlar[aktifHatNo].cokAdimliAsamaIndex + 1;
                                t.text = "<b><color=#33E0E0>" + (i + 1) + ". " + kolayKurbanlar[i].kurbanTanimi + " [* Hat " + (aktifHatNo + 1) + " - Adım " + adim + "/5]</color></b>";
                            }
                            else if (hafizadaVar)
                            {
                                int adim = hedefHafizasi[i].cokAdimliAsamaIndex + 1;
                                t.text = "<b><color=#FFB000>" + (i + 1) + ". " + kolayKurbanlar[i].kurbanTanimi + " [|| Kaldığı Yer: Adım " + adim + "/5]</color></b>";
                            }
                            else
                            {
                                t.text = "<b><color=#FFB000>" + (i + 1) + ".</color> " + kolayKurbanlar[i].kurbanTanimi + yeniEtiketi + "</b>";
                            }
                        }
                    }
                }
            }
        }
    }

    public void ListedenKurbanSec(int index)
    {
        KolayKurbanlariHazirla();
        HedefHafizasiniHazirla();
        if (index < 0 || index >= kolayKurbanlar.Length) return;
        if (kolayKurbanTamamlandi != null && index < kolayKurbanTamamlandi.Length && kolayKurbanTamamlandi[index]) return;

        // --- 2. SEVİYE VE 3. SEVİYE (BAHADDİN UMAN SONRASI): ÇOKLU HEDEF (3 HAT BAR) & KURBANLAR ARASI GEÇİŞ ---
        if (ikinciSeviyeAktif || (ucuncuSeviyeAktif && bahaddinUmanAnlasmali))
        {
            CokluSlotBarHazirla();

            // 1) Zaten aktif bir hatta ise doğrudan o hatta geçiş yap ve kaldığı yerden devam et!
            int mevcutSlot = HedefHangiSlotta(index);
            if (mevcutSlot >= 0)
            {
                AnaOyunEkraninaDon();
                AktifSlotaTiklandi(mevcutSlot);
                return;
            }

            // 2) Boş slot var mı kontrol et; eğer 3 hat da doluysa seçili olan hattaki hedefi hafızaya kaydedip yeni hedefe geçiş yap!
            int hedefSlot = IlkBosSlotuBul();
            if (hedefSlot < 0)
            {
                hedefSlot = (suankiSeciliSlot >= 0 && suankiSeciliSlot < MAX_ESZAMANLI_HEDEF) ? suankiSeciliSlot : 0;
                HedefDurumunuHafizayaKaydet(aktifSlotlar[hedefSlot]);
            }

            // 3) Bu hedef daha önce yarım bırakılmışsa hafızadan kaldığı adımı yükle, yoksa 1. adımdan başlat!
            KurbanVerisi k = kolayKurbanlar[index];
            if (hedefHafizasi != null && index < hedefHafizasi.Length && hedefHafizasi[index] != null && hedefHafizasi[index].doluMu)
            {
                var kayit = hedefHafizasi[index];
                aktifSlotlar[hedefSlot].doluMu = true;
                aktifSlotlar[hedefSlot].listeIndex = index;
                aktifSlotlar[hedefSlot].kurban = k;
                aktifSlotlar[hedefSlot].asama = kayit.asama;
                aktifSlotlar[hedefSlot].cokAdimliAsamaIndex = kayit.cokAdimliAsamaIndex;
                aktifSlotlar[hedefSlot].secilenYontem = kayit.secilenYontem;
                aktifSlotlar[hedefSlot].diyalogMetni = kayit.diyalogMetni;
            }
            else
            {
                aktifSlotlar[hedefSlot].doluMu = true;
                aktifSlotlar[hedefSlot].listeIndex = index;
                aktifSlotlar[hedefSlot].kurban = k;
                aktifSlotlar[hedefSlot].asama = 0;
                aktifSlotlar[hedefSlot].cokAdimliAsamaIndex = 0;
                aktifSlotlar[hedefSlot].secilenYontem = k.dogruRiskSeviyesi;

                string ilkCumle = (k.seviye2Asamalari != null && k.seviye2Asamalari.Length > 0)
                    ? k.seviye2Asamalari[0].kurbanCumlesi
                    : k.baslangicCumlesi;

                // Kurban Fotoğrafı / Detaylı Bilgi sadece Sv 3+ (Bahaddin/Sv 4+) aktifken fotoğraf ipucu gösterilir
                bool fotoDetayAcik = ucuncuSeviyeAktif && (bahaddinUmanAnlasmali || dorduncuSeviyeAktif);
                string notMetni = !string.IsNullOrEmpty(k.hikayeNotu) ? k.hikayeNotu : "Profil metnindeki ipuçlarından doğru seçeneği bul.";
                string ipucuSatiri = fotoDetayAcik
                    ? "<size=11><color=#33FF66><i>[Bilgi almak için sol üstteki Kurban Fotoğrafına tıkla ve istihbarat dosyasını incele]</i></color></size>\n\n"
                    : "<size=12><color=#2E9E4F><i>" + notMetni + "</i></color></size>\n\n";

                aktifSlotlar[hedefSlot].diyalogMetni =
                    "<b><color=#33FF66>[HAT " + (hedefSlot + 1) + " | ADIM 1/5]</color> <color=#FFB000>" + k.kurbanTanimi + "</color></b>\n" +
                    ipucuSatiri +
                    "<b>" + k.kurbanTanimi + ":</b> <i>\"" + ilkCumle + "\"</i>";

                HedefDurumunuHafizayaKaydet(aktifSlotlar[hedefSlot]);
            }

            ucuncuSeviyeTekliHedefAktif = false;
            mafyaGoreviAktif = false;
            UIGuncelle(true);
            AnaOyunEkraninaDon();
            AktifSlotaTiklandi(hedefSlot);
            return;
        }

        // --- 1. SEVİYE: TEKLİ HEDEF SEÇİMİ ---
        seciliKolayKurbanIndex = index;
        suankiKurban = kolayKurbanlar[index];

        AnaOyunEkraninaDon();
        SecenekButonlariniSifirla();
        if (miktarGirisPaneli != null) miktarGirisPaneli.SetActive(false);
        if (devamEtButonu != null) devamEtButonu.SetActive(false);

        if (diyalogText != null)
        {
            diyalogText.text = "<b><color=#33FF66>[LİSTEDEN SEÇİLEN HEDEF: #" + (index + 1) + "]</color></b>\n" +
                               "<b><color=#FFB000>HEDEF ANALİZİ:</color></b> " + suankiKurban.hikayeNotu +
                               "\n\n<b><color=#33FF66>" + suankiKurban.kurbanTanimi + ":</color></b> " +
                               "\n<i>\"" + suankiKurban.baslangicCumlesi + "\"</i>";
        }
    }

    // --- MARKET VE LÜKS MARKET ---
    public void EvAl()
    {
        if (!luksMarketAcildi)
        {
            Debug.Log("Lüks Market henüz açılmadı! Servet Bey'den sonra açılır.");
            return;
        }

        if (evAlindi)
        {
            Debug.Log("Zaten lüks evi kiraladınız!");
            return;
        }

        float evKira = 20000f;
        if (para >= evKira)
        {
            para -= evKira;
            evAlindi = true;
            SesYoneticisi.Cal("onay");
            sonLuksMutlulukGunu = suankiGun;
            UIGuncelle(true);
            MarketButonlariniGuncelle();
            EnvanterGuncelle();
            Debug.Log("Ev kiralandı! Artık her 3 günde 1 +%10 mutluluk (ve Defne'ye +%10 mutluluk) sağlayacak.");
        }
        else
        {
            YetersizBakiyeUyarisiGoster(evKira);
            Debug.Log("Ev kiralamak için 20.000 TL gerekiyor!");
        }
    }

    public void ArabaAl()
    {
        if (!luksMarketAcildi)
        {
            Debug.Log("Lüks Market henüz açılmadı! Servet Bey'den sonra açılır.");
            return;
        }

        if (arabaAlindi)
        {
            Debug.Log("Zaten arabanız var!");
            return;
        }

        float arabaFiyat = 1000000f;
        if (para >= arabaFiyat)
        {
            para -= arabaFiyat;
            arabaAlindi = true;
            SesYoneticisi.Cal("onay");
            sonLuksMutlulukGunu = suankiGun;
            UIGuncelle(true);
            MarketButonlariniGuncelle();
            EnvanterGuncelle();
            Debug.Log("Süper Spor Araba satın alındı! Artık her 3 günde 1 +%20 mutluluk (ve Defne'ye +%20 mutluluk) sağlayacak.");
        }
        else
        {
            YetersizBakiyeUyarisiGoster(arabaFiyat);
            Debug.Log("Araba satın almak için 1.000.000 TL gerekiyor!");
        }
    }

    public void LuksEsyaUcGunlukMutlulukUygula()
    {
        if (!evAlindi && !arabaAlindi) return;
        if ((suankiGun - sonLuksMutlulukGunu) < 3) return;

        sonLuksMutlulukGunu = suankiGun;
        float toplamArtis = (evAlindi ? 10f : 0f) + (arabaAlindi ? 20f : 0f);
        if (toplamArtis <= 0f) return;

        mutluluk = Mathf.Clamp(mutluluk + toplamArtis, 0f, 100f);
        string defneEki = "";
        if (kizArkadasTavlandi)
        {
            defneMutluluk = Mathf.Clamp(defneMutluluk + toplamArtis, 0f, 100f);
            defneEki = " ve <b>Defne Mutluluk +%" + (int)toplamArtis + "</b>";
        }

        string kaynak = (evAlindi && arabaAlindi) ? "Ev (+%10) ve Spor Araba (+%20)" : (evAlindi ? "Ev (+%10)" : "Spor Araba (+%20)");
        sonGelistirmeBildirimi += "<color=#33FF66><b>[3 GÜNLÜK LÜKS MUTLULUK BONUSU]</b></color> " + kaynak + " sayesinde <b>Mutluluk +%" + (int)toplamArtis + "</b>" + defneEki + " arttı!\n";
    }

    public void VpnAl()
    {
        if (!vpnKilidiAcildi)
        {
            Debug.Log("VPN henüz kilitli! 5. kurbanda açılacaktır.");
            return;
        }

        if (vpnAlindi)
        {
            Debug.Log("Zaten aktif bir VPN'iniz var! (" + vpnKalanKurban + "/3 hak kaldı)");
            return;
        }

        float vpnFiyat = VpnFiyati();
        if (para >= vpnFiyat)
        {
            para -= vpnFiyat;
            vpnAlindi = true;
            SesYoneticisi.Cal("onay");
            vpnKalanKurban = MAX_GELISTIRME_HAKKI;
            UIGuncelle(true);
            MarketButonlariniGuncelle();
            Debug.Log("VPN Satın Alındı! (" + (int)vpnFiyat + " TL) 3 kurban boyunca aktif.");
        }
        else
        {
            YetersizBakiyeUyarisiGoster(vpnFiyat);
            Debug.Log("VPN için paranız yetersiz! Gereken: " + (int)vpnFiyat + " TL");
        }
    }

    public void SesDegistiriciAl()
    {
        if (sesDegistiriciAlindi)
        {
            Debug.Log("Zaten aktif bir Ses Değiştiriciniz var! (" + sesDegistiriciKalanKurban + "/3 hak kaldı)");
            return;
        }

        float sesDegistiriciFiyat = SesDegistiriciFiyati();
        if (para >= sesDegistiriciFiyat)
        {
            para -= sesDegistiriciFiyat;
            sesDegistiriciAlindi = true;
            SesYoneticisi.Cal("onay");
            sesDegistiriciKalanKurban = MAX_GELISTIRME_HAKKI;
            UIGuncelle(true);
            MarketButonlariniGuncelle();
            Debug.Log("Ses Değiştirici Satın Alındı! (" + (int)sesDegistiriciFiyat + " TL) 3 kurban boyunca aktif.");
        }
        else
        {
            YetersizBakiyeUyarisiGoster(sesDegistiriciFiyat);
            Debug.Log("Ses Değiştirici için paranız yetersiz! Gereken: " + (int)sesDegistiriciFiyat + " TL");
        }
    }

    public void YetersizBakiyeUyarisiGoster(float gerekenMiktar)
    {
        KisaUyariGoster(
            "<b>Yetersiz bakiye! Gereken: " + ((int)gerekenMiktar).ToString("N0") +
            " TL, Mevcut: " + ((int)para).ToString("N0") + " TL</b>");
    }

    private void KisaUyariGoster(string mesaj)
    {
        SesYoneticisi.Cal("hata");
        if (oyunIciGrubu == null) return;

        if (yetersizBakiyeUyariObjesi == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Yetersiz_Bakiye_Uyari");
            if (mevcut != null)
            {
                yetersizBakiyeUyariObjesi = mevcut.gameObject;
                yetersizBakiyeUyariText = mevcut.GetComponentInChildren<TMP_Text>(true);
            }
            else
            {
                yetersizBakiyeUyariObjesi = new GameObject("Yetersiz_Bakiye_Uyari", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                yetersizBakiyeUyariObjesi.transform.SetParent(oyunIciGrubu.transform, false);

                var rt = yetersizBakiyeUyariObjesi.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0f, -185f);
                rt.sizeDelta = new Vector2(560f, 38f);

                var bg = yetersizBakiyeUyariObjesi.GetComponent<Image>();
                Tema.PanelStili2(yetersizBakiyeUyariObjesi, Tema.Tehlike);
                var uyariOl = yetersizBakiyeUyariObjesi.GetComponent<Outline>();
                if (uyariOl != null) uyariOl.effectColor = Tema.Tehlike;
                bg.raycastTarget = false;

                GameObject txtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                txtGo.transform.SetParent(yetersizBakiyeUyariObjesi.transform, false);

                var trt = txtGo.GetComponent<RectTransform>();
                trt.anchorMin = Vector2.zero;
                trt.anchorMax = Vector2.one;
                trt.offsetMin = new Vector2(12f, 4f);
                trt.offsetMax = new Vector2(-12f, -4f);

                var tmp = txtGo.GetComponent<TextMeshProUGUI>();
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin = 10f;
                tmp.fontSizeMax = 15f;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.color = Tema.Tehlike;
                tmp.raycastTarget = false;
                yetersizBakiyeUyariText = tmp;
            }
        }

        if (yetersizBakiyeUyariText != null)
        {
            yetersizBakiyeUyariText.text = mesaj;
        }

        yetersizBakiyeUyariObjesi.SetActive(true);
        yetersizBakiyeUyariObjesi.transform.SetAsLastSibling();

        if (yetersizBakiyeCoroutine != null)
        {
            StopCoroutine(yetersizBakiyeCoroutine);
            yetersizBakiyeCoroutine = null;
        }
        if (Application.isPlaying)
        {
            yetersizBakiyeCoroutine = StartCoroutine(YetersizBakiyeUyariGizleRoutine());
        }
    }

    private IEnumerator YetersizBakiyeUyariGizleRoutine()
    {
        yield return new WaitForSeconds(2f);
        if (yetersizBakiyeUyariObjesi != null)
        {
            yetersizBakiyeUyariObjesi.SetActive(false);
        }
        yetersizBakiyeCoroutine = null;
    }

    public void MarketAcKapat(bool ac)
    {
        if (ac)
        {
            if (marketPaneli != null)
            {
                SadeceAktifPaneliGoster(marketPaneli);
                MarketButonlariniGuncelle();
            }
        }
        else
        {
            AnaOyunEkraninaDon();
        }
    }

    public void MarketButonlariniGuncelle()
    {
        if (marketPaneli == null) return;

        Transform esya1 = marketPaneli.transform.Find("Esya_1");
        if (esya1 != null)
        {
            TMP_Text t1 = esya1.GetComponentInChildren<TMP_Text>();
            Button b1 = esya1.GetComponent<Button>();
            if (b1 != null)
            {
                Tema.ButonStili2(b1, Tema.Rol.Normal);
                b1.interactable = !sesDegistiriciAlindi;
            }

            if (t1 != null)
            {
                t1.text = sesDegistiriciAlindi
                    ? "Ses Değiştirici (Aktif: " + sesDegistiriciKalanKurban + "/3 Hak)"
                    : "Ses Değiştirici (" + ((int)SesDegistiriciFiyati()).ToString("N0") + " TL)";
            }
        }

        Transform esya2 = marketPaneli.transform.Find("Esya_2");
        if (esya2 != null)
        {
            TMP_Text t2 = esya2.GetComponentInChildren<TMP_Text>();
            Button b2 = esya2.GetComponent<Button>();
            if (b2 != null) Tema.ButonStili2(b2, Tema.Rol.Normal);

            if (!vpnKilidiAcildi)
            {
                if (b2 != null) b2.interactable = false;
                if (t2 != null) t2.text = "VPN (5. Kurbanda Açılır)";
            }
            else
            {
                if (b2 != null) b2.interactable = !vpnAlindi;
                if (t2 != null)
                {
                    t2.text = vpnAlindi
                        ? "VPN (Aktif: " + vpnKalanKurban + "/3 Hak)"
                        : "VPN (" + ((int)VpnFiyati()).ToString("N0") + " TL)";
                }
            }
        }

        Transform marketCikis = marketPaneli.transform.Find("Çıkış_Butonu");
        if (marketCikis != null)
        {
            Button bCikis = marketCikis.GetComponent<Button>();
            if (bCikis != null) Tema.ButonStili2(bCikis, Tema.Rol.Tehlike);
        }

        // Lüks Market Başlığı ve Butonları
        Transform luksBaslik = marketPaneli.transform.Find("Luks_Market_Baslik");
        if (luksBaslik != null)
        {
            TMP_Text lbTxt = luksBaslik.GetComponent<TMP_Text>();
            if (lbTxt != null)
            {
                lbTxt.text = luksMarketAcildi
                    ? "<b><color=#FFB000>* LÜKS MARKET *</color></b>"
                    : "<b><color=#2E9E4F>--- LÜKS MARKET (Servet Bey'den Sonra Açılır) ---</color></b>";
            }
        }

        Transform esyaEv = luksEvButonu != null ? luksEvButonu.transform : marketPaneli.transform.Find("Esya_Ev");
        if (esyaEv != null)
        {
            TMP_Text tEv = esyaEv.GetComponentInChildren<TMP_Text>();
            Button bEv = esyaEv.GetComponent<Button>();
            if (bEv != null) Tema.ButonStili2(bEv, Tema.Rol.Vurgu);

            if (!luksMarketAcildi)
            {
                if (bEv != null) bEv.interactable = false;
                if (tEv != null) tEv.text = "Ev (Kilitli - Servet Bey Sonrası)";
            }
            else
            {
                if (bEv != null) bEv.interactable = !evAlindi;
                if (tEv != null)
                {
                    tEv.text = evAlindi
                        ? "Ev (Aktif + | 3 Günde 1 +%10 Mutluluk)"
                        : "Ev (20.000 TL | 3 Günde 1 +%10 Mutluluk)";
                }
            }
        }

        Transform esyaAraba = luksArabaButonu != null ? luksArabaButonu.transform : marketPaneli.transform.Find("Esya_Araba");
        if (esyaAraba != null)
        {
            TMP_Text tAraba = esyaAraba.GetComponentInChildren<TMP_Text>();
            Button bAraba = esyaAraba.GetComponent<Button>();
            if (bAraba != null) Tema.ButonStili2(bAraba, Tema.Rol.Vurgu);

            if (!luksMarketAcildi)
            {
                if (bAraba != null) bAraba.interactable = false;
                if (tAraba != null) tAraba.text = "Araba (Kilitli - Servet Bey Sonrası)";
            }
            else
            {
                if (bAraba != null) bAraba.interactable = !arabaAlindi;
                if (tAraba != null)
                {
                    tAraba.text = arabaAlindi
                        ? "Spor Araba (Aktif + | 3 Günde 1 +%20 Mutluluk)"
                        : "Spor Araba (1.000.000 TL | 3 Günde 1 +%20 Mutluluk)";
                }
            }
        }

        // 6. Seviye (Şantaj Sonrası): Spora Git & Enerji İçeceği
        AltinciSeviyeMarketEsyalariniHazirla();
        bool sporEnerjiAcik = altinciSeviyeAktif || isimsizSantajOdendi;

        if (sporButonuObjesi != null)
        {
            Button bSpor = sporButonuObjesi.GetComponent<Button>();
            TMP_Text tSpor = sporButonuObjesi.GetComponentInChildren<TMP_Text>();
            if (!sporEnerjiAcik)
            {
                if (bSpor != null) bSpor.interactable = false;
                if (tSpor != null) tSpor.text = "Spora Git (Şantaj Sonrası Açılır)";
            }
            else
            {
                if (bSpor != null) bSpor.interactable = true;
                int temelLimit = 1 + (toplamSporSayisi / 4);
                if (tSpor != null)
                {
                    tSpor.text = "<b>Spora Git (" + ((int)SporFiyati()).ToString("N0") + " TL | +%10 Mutluluk | Gün Biter)</b>\n<size=9>Spor: " + toplamSporSayisi + " | Günlük Event Hakkı: " + temelLimit + " (Her 4 Sporda +1)</size>";
                }
            }
        }

        if (enerjiIcecegiButonuObjesi != null)
        {
            Button bEn = enerjiIcecegiButonuObjesi.GetComponent<Button>();
            TMP_Text tEn = enerjiIcecegiButonuObjesi.GetComponentInChildren<TMP_Text>();
            if (!sporEnerjiAcik)
            {
                if (bEn != null) bEn.interactable = false;
                if (tEn != null) tEn.text = "Enerji İçeceği (Şantaj Sonrası Açılır)";
            }
            else
            {
                if (bEn != null) bEn.interactable = true;
                if (tEn != null)
                {
                    tEn.text = "<b>Enerji İçeceği (" + ((int)EnerjiIcecegiFiyati()).ToString("N0") + " TL | Bugün +1 Event | -%10 Mutluluk)</b>\n<size=9>Bugünkü Bonus: +" + bugunEnerjiIcecegiBonusEvent + " Event (Ertesi Gün Normale Döner)</size>";
                }
            }
        }
    }

    public int GunlukDefneEventLimiti()
    {
        int caylakBonus = (yedinciSeviyeAktif && secilenCaylakIndex == 3) ? 1 : 0; // Emre (Hızlı): +1 kalıcı günlük Defne etkinliği
        return 1 + (toplamSporSayisi / 4) + bugunEnerjiIcecegiBonusEvent + caylakBonus;
    }

    public void AltinciSeviyeMarketEsyalariniHazirla()
    {
        if (marketPaneli == null) return;

        if (sporButonuObjesi == null)
        {
            Transform t = marketPaneli.transform.Find("Esya_Spor");
            if (t != null)
            {
                sporButonuObjesi = t.gameObject;
            }
            else
            {
                sporButonuObjesi = new GameObject("Esya_Spor", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                sporButonuObjesi.transform.SetParent(marketPaneli.transform, false);

                GameObject txtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                txtGo.transform.SetParent(sporButonuObjesi.transform, false);
                var trt = txtGo.GetComponent<RectTransform>();
                trt.anchorMin = Vector2.zero;
                trt.anchorMax = Vector2.one;
                trt.offsetMin = new Vector2(6f, 3f);
                trt.offsetMax = new Vector2(-6f, -3f);

                var tmp = txtGo.GetComponent<TextMeshProUGUI>();
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin = 8f;
                tmp.fontSizeMax = 11.5f;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.color = Tema.AnaYazi;
            }
        }
        if (sporButonuObjesi != null)
        {
            var rt = sporButonuObjesi.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(-193.67f, 82f);
                rt.sizeDelta = new Vector2(260f, 42f);
            }
            Button b = sporButonuObjesi.GetComponent<Button>();
            if (b != null)
            {
                Tema.ButonStili2(b, Tema.Rol.Normal);
                b.onClick = new Button.ButtonClickedEvent();
                b.onClick.AddListener(SporaGit);
            }
        }

        if (enerjiIcecegiButonuObjesi == null)
        {
            Transform t = marketPaneli.transform.Find("Esya_EnerjiIcecegi");
            if (t != null)
            {
                enerjiIcecegiButonuObjesi = t.gameObject;
            }
            else
            {
                enerjiIcecegiButonuObjesi = new GameObject("Esya_EnerjiIcecegi", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                enerjiIcecegiButonuObjesi.transform.SetParent(marketPaneli.transform, false);

                GameObject txtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                txtGo.transform.SetParent(enerjiIcecegiButonuObjesi.transform, false);
                var trt = txtGo.GetComponent<RectTransform>();
                trt.anchorMin = Vector2.zero;
                trt.anchorMax = Vector2.one;
                trt.offsetMin = new Vector2(6f, 3f);
                trt.offsetMax = new Vector2(-6f, -3f);

                var tmp = txtGo.GetComponent<TextMeshProUGUI>();
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin = 8f;
                tmp.fontSizeMax = 11.5f;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.color = Tema.AnaYazi;
            }
        }
        if (enerjiIcecegiButonuObjesi != null)
        {
            var rt = enerjiIcecegiButonuObjesi.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(195.7f, 82f);
                rt.sizeDelta = new Vector2(260f, 42f);
            }
            Button b = enerjiIcecegiButonuObjesi.GetComponent<Button>();
            if (b != null)
            {
                Tema.ButonStili2(b, Tema.Rol.Normal);
                b.onClick = new Button.ButtonClickedEvent();
                b.onClick.AddListener(EnerjiIcecegiAl);
            }
        }
    }

    public void SporaGit()
    {
        if (!(altinciSeviyeAktif || isimsizSantajOdendi) || oyunBittiMi) return;

        float sporUcreti = SporFiyati();
        if (para < sporUcreti)
        {
            YetersizBakiyeUyarisiGoster(sporUcreti);
            Debug.Log("Spora gitmek için " + (int)sporUcreti + " TL gerekiyor!");
            return;
        }

        para -= sporUcreti;
        mutluluk = Mathf.Clamp(mutluluk + 10f, 0f, 100f);
        toplamSporSayisi++;
        int yeniGunlukLimit = 1 + (toplamSporSayisi / 4);

        sonGelistirmeBildirimi +=
            "<color=#33FF66><b>[SPORA GİDİLDİ!]</b></color> Mutluluğun <b>+%10</b> arttı (Toplam Spor: <b>" + toplamSporSayisi + "</b> | Günlük Defne Etkinlik Hakkı: <b>" + yeniGunlukLimit + "</b>). <i>(Spor yaptığın için gün bitti!)</i>\n";

        if (marketPaneli != null) marketPaneli.SetActive(false);
        UIGuncelle(true);

        // Spora gitmenin bedeli: Gün direkt biter!
        if (Application.isPlaying)
        {
            StartCoroutine(GunBittiGecisRoutine(suankiGun, suankiGun + 1));
        }
        else
        {
            suankiGun++;
            gunIcindeTamamlananKurban = 0;
            bugunEnerjiIcecegiBonusEvent = 0;
            bugunYapilanDefneEventSayisi = 0;
            gunIcindeBagisSayisi = 0;
            UIGuncelle(true);
            UcuncuSeviyeAkisiniYonet();
        }
    }

    public void EnerjiIcecegiAl()
    {
        if (!(altinciSeviyeAktif || isimsizSantajOdendi) || oyunBittiMi) return;

        float enerjiUcreti = EnerjiIcecegiFiyati();
        if (para < enerjiUcreti)
        {
            YetersizBakiyeUyarisiGoster(enerjiUcreti);
            Debug.Log("Enerji içeceği için " + (int)enerjiUcreti + " TL gerekiyor!");
            return;
        }

        para -= enerjiUcreti;
        bugunEnerjiIcecegiBonusEvent++;
        SesYoneticisi.Cal("onay");
        mutluluk = Mathf.Clamp(mutluluk - 10f, 0f, 100f);

        sonGelistirmeBildirimi +=
            "<color=#FFB000><b>[ENERJİ İÇECEĞİ İÇİLDİ!]</b></color> Sadece <b>bugün için +1 Defne etkinliği</b> kazandın (Bugünkü Toplam Hak: <b>" + GunlukDefneEventLimiti() + "</b>), ancak <b>Mutluluk -%10</b> düştü! <i>(Ertesi gün normale döner.)</i>\n";

        UIGuncelle(true);
        MarketButonlariniGuncelle();

        if (mutluluk <= 0f)
        {
            DelirdinSonu();
        }
    }

    public void YakalanmaSorgusu()
    {
        if (oyunBittiMi) return;

        // 6. Seviye: Şantaj sonrası "Sorgu" özelliği!
        // 1. sefer -> 4 diyaloglu sorgu; 2. sefer -> 6 diyaloglu daha zor sorgu; 3. sefer -> direkt tutuklanma!
        if (altinciSeviyeAktif && !sorguAktif)
        {
            if (sorguGecirmeSayisi == 0)
            {
                SorguBaslat(1);
                return;
            }
            else if (sorguGecirmeSayisi == 1)
            {
                SorguBaslat(2);
                return;
            }
            else
            {
                OyunBittiEkraniGoster(
                    "TUTUKLANDIN!",
                    "3. kez emniyet kıskacına yakalandın!\nSavcılık artık sorguya gerek görmeden doğrudan tutuklama kararı çıkardı.\n\nDemir parmaklıklar ardındasın. Oyun Bitti!"
                );
                return;
            }
        }

        OyunBittiEkraniGoster(
            "YAKALANDIN!",
            "POLİS KAPIDA!\nSiber Suçlarla Mücadele ekipleri IP adresini tespit edip operasyon düzenledi.\n\nDemir parmaklıklar ardındasın. Oyun Bitti!"
        );
    }

    public void DelirdinSonu()
    {
        OyunBittiEkraniGoster(
            "DELİRDİN!",
            "Mutluluğun %0'a düştü!\nVicdan azabı, yoğun paranoya ve uykusuzluk yüzünden akıl sağlığını kaybettin.\n\nHastaneye yatırıldın. Oyun Bitti!"
        );
    }

    private void OyunBittiEkraniGoster(string baslik, string aciklama, bool finalSonuMu = false)
    {
        DuraklatmaVeAyarlariKapatSifirla();
        oyunBittiMi = true;
        SesYoneticisi.MuzikDurdur(1f);
        SesYoneticisi.Cal(finalSonuMu ? "onay" : "oyun_sonu");
        if (finalSonuMu && !testModuAktif) KayitSil();

        // Ekranda kalan diğer tüm buton ve panelleri tamamen gizle
        if (kurbanPaneli != null) kurbanPaneli.SetActive(false);
        if (marketPaneli != null) marketPaneli.SetActive(false);
        if (miktarGirisPaneli != null) miktarGirisPaneli.SetActive(false);
        if (devamEtButonu != null) devamEtButonu.SetActive(false);
        if (kurbanSecimPaneli != null) kurbanSecimPaneli.SetActive(false);
        if (gizemliAdamPaneli != null) gizemliAdamPaneli.SetActive(false);
        if (envanterPaneli != null) envanterPaneli.SetActive(false);
        if (gizemliListePaneli != null) gizemliListePaneli.SetActive(false);
        if (envanterButonuObjesi != null) envanterButonuObjesi.SetActive(false);
        if (rusvetButonuObjesi != null) rusvetButonuObjesi.SetActive(false);
        if (bagisButonuObjesi != null) bagisButonuObjesi.SetActive(false);
        if (rusvetText != null) rusvetText.gameObject.SetActive(false);
        if (vurduranTezcanPaneli != null) vurduranTezcanPaneli.SetActive(false);
        if (kacakBahisPaneli != null) kacakBahisPaneli.SetActive(false);
        if (kacakBahisButonuObjesi != null) kacakBahisButonuObjesi.SetActive(false);
        if (ikiliSecimPaneli != null) ikiliSecimPaneli.SetActive(false);
        if (bahaddinTelefonPaneli != null) bahaddinTelefonPaneli.SetActive(false);
        if (bahaddinGorusmePaneli != null) bahaddinGorusmePaneli.SetActive(false);
        if (kurbanProfilPaneli != null) kurbanProfilPaneli.SetActive(false);
        if (kurbanFotoButonuObjesi != null) kurbanFotoButonuObjesi.SetActive(false);
        if (bahaddinOlumHaberPaneli != null) bahaddinOlumHaberPaneli.SetActive(false);
        if (ersanSecilTanitimPaneli != null) ersanSecilTanitimPaneli.SetActive(false);
        if (yatirimFonuPaneli != null) yatirimFonuPaneli.SetActive(false);
        if (yatirimFonuButonuObjesi != null) yatirimFonuButonuObjesi.SetActive(false);
        if (ersanSecilSonucPaneli != null) ersanSecilSonucPaneli.SetActive(false);
        if (askTanismaPaneli != null) askTanismaPaneli.SetActive(false);
        if (kizArkadasBilgiPaneli != null) kizArkadasBilgiPaneli.SetActive(false);
        if (kizArkadasButonuObjesi != null) kizArkadasButonuObjesi.SetActive(false);
        if (gunSayaciObjesi != null) gunSayaciObjesi.SetActive(false);
        if (isimsizSantajPaneli != null) isimsizSantajPaneli.SetActive(false);
        if (santajOdeButonuObjesi != null) santajOdeButonuObjesi.SetActive(false);
        if (sorguPaneli != null) sorguPaneli.SetActive(false);
        if (caylakSecimPaneli != null) caylakSecimPaneli.SetActive(false);
        if (sayginlikSecimPaneli != null) sayginlikSecimPaneli.SetActive(false);
        if (ponziPaneli != null) ponziPaneli.SetActive(false);
        if (ponziButonuObjesi != null) ponziButonuObjesi.SetActive(false);
        if (sistemGuvenBarBg != null) sistemGuvenBarBg.SetActive(false);
        FinalPanelleriniGizle();
        if (cokluSlotBarObjesi != null) cokluSlotBarObjesi.SetActive(false);

        if (yakalandinPaneli != null)
        {
            // Panel içindeki diğer tüm kardeş objeleri kapat (Atmosfer_Katmani hariç)
            Transform parent = yakalandinPaneli.transform.parent;
            if (parent != null)
            {
                for (int i = 0; i < parent.childCount; i++)
                {
                    Transform sibling = parent.GetChild(i);
                    if (sibling != yakalandinPaneli.transform &&
                        (atmosferKatmaniObjesi == null || sibling != atmosferKatmaniObjesi.transform))
                    {
                        sibling.gameObject.SetActive(false);
                    }
                }
            }

            yakalandinPaneli.transform.SetAsLastSibling();
            if (atmosferKatmaniObjesi != null && atmosferKatmaniObjesi.transform.parent == parent)
                atmosferKatmaniObjesi.transform.SetAsLastSibling();
            yakalandinPaneli.SetActive(true);

            bool zaferMi = baslik.Contains("TEBRİKLER");
            Color vurguRengi = zaferMi ? Tema.AnaYazi : Tema.Tehlike;
            string baslikHex = zaferMi ? Tema.HEX_ANA : Tema.HEX_TEHLIKE;

            // Tam ekran koyu terminal zemini (#0A0F0A)
            Image panelImg = yakalandinPaneli.GetComponent<Image>();
            if (panelImg != null)
            {
                panelImg.sprite = null;
                panelImg.color = Tema.Zemin;
            }

            // Ortalanmış Tema 2.0 terminal çerçeve kutusu (720x410)
            Transform kutuT = yakalandinPaneli.transform.Find("OyunSonu_Kutu");
            GameObject kutuGo = kutuT != null
                ? kutuT.gameObject
                : new GameObject("OyunSonu_Kutu", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            if (kutuT == null) kutuGo.transform.SetParent(yakalandinPaneli.transform, false);
            RectTransform kutuRt = kutuGo.GetComponent<RectTransform>();
            kutuRt.anchorMin = new Vector2(0.5f, 0.5f);
            kutuRt.anchorMax = new Vector2(0.5f, 0.5f);
            kutuRt.pivot = new Vector2(0.5f, 0.5f);
            kutuRt.anchoredPosition = Vector2.zero;
            kutuRt.sizeDelta = new Vector2(720f, 410f);
            Tema.PanelStili2(kutuGo, vurguRengi);
            Image kutuImg = kutuGo.GetComponent<Image>();
            if (kutuImg != null) kutuImg.raycastTarget = false;
            kutuGo.transform.SetAsFirstSibling();

            // Üst terminal durum etiketi
            Transform durumT = yakalandinPaneli.transform.Find("OyunSonu_Durum_Text");
            GameObject durumGo = durumT != null
                ? durumT.gameObject
                : new GameObject("OyunSonu_Durum_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            if (durumT == null) durumGo.transform.SetParent(yakalandinPaneli.transform, false);
            RectTransform durumRt = durumGo.GetComponent<RectTransform>();
            durumRt.anchorMin = new Vector2(0.5f, 0.5f);
            durumRt.anchorMax = new Vector2(0.5f, 0.5f);
            durumRt.pivot = new Vector2(0.5f, 0.5f);
            durumRt.anchoredPosition = new Vector2(0f, 182f);
            durumRt.sizeDelta = new Vector2(660f, 20f);
            TextMeshProUGUI durumTmp = durumGo.GetComponent<TextMeshProUGUI>();
            Tema.MetinStili(durumTmp, false);
            durumTmp.color = zaferMi ? Tema.SolukYazi : new Color(Tema.Tehlike.r, Tema.Tehlike.g, Tema.Tehlike.b, 0.85f);
            durumTmp.enableAutoSizing = true;
            durumTmp.fontSizeMin = 8f;
            durumTmp.fontSizeMax = 10f;
            durumTmp.alignment = TextAlignmentOptions.Center;
            durumTmp.raycastTarget = false;
            durumTmp.text = zaferMi
                ? "// SESSION_COMPLETE // STATUS: SUCCESS"
                : "// SYSTEM_HALT // STATUS: TERMINATED";

            // Sahnedeki eski legacy ana mesaj Text'i varsa gizle (IBM Plex Mono TMP kullanılacak)
            Text[] legacyMetinler = yakalandinPaneli.GetComponentsInChildren<Text>(true);
            for (int i = 0; i < legacyMetinler.Length; i++)
            {
                if (legacyMetinler[i] != null && legacyMetinler[i].GetComponentInParent<Button>() == null)
                    legacyMetinler[i].gameObject.SetActive(false);
            }

            // Tema 2.0 IBM Plex Mono ana oyun sonu metni
            Transform mesajT = yakalandinPaneli.transform.Find("OyunSonu_Mesaj_Text");
            GameObject mesajGo = mesajT != null
                ? mesajT.gameObject
                : new GameObject("OyunSonu_Mesaj_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            if (mesajT == null) mesajGo.transform.SetParent(yakalandinPaneli.transform, false);
            RectTransform mesajRt = mesajGo.GetComponent<RectTransform>();
            mesajRt.anchorMin = new Vector2(0.5f, 0.5f);
            mesajRt.anchorMax = new Vector2(0.5f, 0.5f);
            mesajRt.pivot = new Vector2(0.5f, 0.5f);
            mesajRt.anchoredPosition = new Vector2(0f, 68f);
            mesajRt.sizeDelta = new Vector2(660f, 190f);
            TextMeshProUGUI mesajTmp = mesajGo.GetComponent<TextMeshProUGUI>();
            Tema.MetinStili(mesajTmp, false);
            mesajTmp.color = vurguRengi;
            mesajTmp.alignment = TextAlignmentOptions.Center;
            mesajTmp.textWrappingMode = TextWrappingModes.Normal;
            mesajTmp.overflowMode = TextOverflowModes.Truncate;
            mesajTmp.enableAutoSizing = true;
            mesajTmp.fontSizeMin = 11f;
            mesajTmp.fontSizeMax = 20f;
            mesajTmp.raycastTarget = false;
            mesajTmp.text = "<size=130%><b><color=" + baslikHex + ">" + baslik + "</color></b></size>\n\n" + aciklama;

            // Yeniden Başlat butonunu Tema 2.0 stiline uyarla
            Transform btn = yakalandinPaneli.transform.Find("Button_YenidenBaslat");
            if (btn != null)
            {
                Button btnComp = btn.GetComponent<Button>();
                Tema.Rol btnRol = zaferMi ? Tema.Rol.Vurgu : Tema.Rol.Tehlike;
                Color btnYaziRengi = zaferMi ? Tema.VurguAmber : Tema.Tehlike;
                if (btnComp != null) Tema.ButonStili2(btnComp, btnRol);

                string btnEtiket = zaferMi ? "TEKRAR OYNA" : "YENİDEN DENE";
                TMP_Text btnTmp = btn.GetComponentInChildren<TMP_Text>(true);
                if (btnTmp != null) btnTmp.text = btnEtiket;
                Text btnText = btn.GetComponentInChildren<Text>(true);
                if (btnText != null)
                {
                    btnText.text = btnEtiket;
                    btnText.color = btnYaziRengi;
                    btnText.fontStyle = FontStyle.Bold;
                }
            }

            GameOverDevamEtButonunuGuncelle(finalSonuMu);

            // Son Kayıttan Devam Et butonunu da Tema 2.0 stiline uyarla
            if (gameOverDevamEtButonuObjesi != null)
            {
                Button devComp = gameOverDevamEtButonuObjesi.GetComponent<Button>();
                if (devComp != null) Tema.ButonStili2(devComp, Tema.Rol.Vurgu);
                Text devLeg = gameOverDevamEtButonuObjesi.GetComponentInChildren<Text>(true);
                if (devLeg != null)
                {
                    devLeg.color = Tema.VurguAmber;
                    devLeg.fontStyle = FontStyle.Bold;
                }
            }
        }
    }

    // Oyunu Baştan Başlatma (Restart)
    public void OyunuYenidenBaslat()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RusvetVer()
    {
        float rusvetBedeli = besinciSeviyeAktif ? 50000f : 5000f;
        if (yedinciSeviyeAktif && secilenCaylakIndex == 2) rusvetBedeli *= 0.75f; // Tarık: %25 pazarlık indirimi

        if (para >= rusvetBedeli)
        {
            float basariSans = 100f;
            if (rusvetSayisi == 3) basariSans = 75f;
            else if (rusvetSayisi >= 4) basariSans = 50f;

            float zar = Random.Range(0f, 100f);
            para -= rusvetBedeli;

            if (zar < basariSans)
            {
                if (besinciSeviyeAktif)
                {
                    // 5. Seviyede artan emniyet denetimi nedeniyle rüşvet riski tek seferde sıfırlamaz, -%25 düşürür
                    riskSeviyesi = Mathf.Clamp(riskSeviyesi - 25f, 0f, 100f);
                }
                else
                {
                    riskSeviyesi = 0f;
                }
                rusvetSayisi++;
                UIGuncelle(true);
                Debug.Log("Rüşvet başarılı! Emniyet dosyası hafifletildi.");
            }
            else
            {
                UIGuncelle(true);
                Debug.Log("Polis parayı aldı ama dosyayı silmedi! Yakalandın.");
                YakalanmaSorgusu();
            }
        }
        else
        {
            YetersizBakiyeUyarisiGoster(rusvetBedeli);
            Debug.Log("Rüşvet verecek paran yok! Gereken: " + (int)rusvetBedeli + " TL");
        }
    }

    public void BagisYap()
    {
        if (gunIcindeBagisSayisi >= GUNLUK_BAGIS_LIMITI)
        {
            KisaUyariGoster("<b>Günlük bağış hakkı doldu (" + GUNLUK_BAGIS_LIMITI + "/" + GUNLUK_BAGIS_LIMITI + ")</b>");
            return;
        }

        float bagisBedeli = besinciSeviyeAktif ? 30000f : 3000f;
        if (yedinciSeviyeAktif && secilenCaylakIndex == 2) bagisBedeli *= 0.75f; // Tarık: %25 pazarlık indirimi

        if (para >= bagisBedeli)
        {
            float carpan = gunIcindeBagisSayisi == 0 ? 1f : 0.5f;
            para -= bagisBedeli;
            gunIcindeBagisSayisi++;
            riskSeviyesi -= (besinciSeviyeAktif ? 15f : 30f) * carpan;
            mutluluk += (besinciSeviyeAktif ? 15f : 20f) * carpan;

            riskSeviyesi = Mathf.Clamp(riskSeviyesi, 0, 100);
            mutluluk = Mathf.Clamp(mutluluk, 0, 100);
            SayginlikBagisBonusuUygula(carpan);
            UIGuncelle(true);

            Debug.Log("Bağış yapıldı, imaj tazelendi ve vicdan rahatladı.");
        }
        else
        {
            YetersizBakiyeUyarisiGoster(bagisBedeli);
            Debug.Log("Bağış yapmak için paran yok! Gereken: " + (int)bagisBedeli + " TL");
        }
    }

    public void AdayKurbanlariHazirla()
    {
        if (adayKurbanlar == null || adayKurbanlar.Length < 2)
        {
            adayKurbanlar = new KurbanVerisi[2];

            // 1. Kurban: Safiye Hanım
            adayKurbanlar[0] = new KurbanVerisi
            {
                kurbanTanimi = "Ev Hanımı Safiye Hanım (52)",
                baslangicCumlesi = "Alo buyrun kimsiniz? Gün hazırlığı yapıyordum.",
                dogruRiskSeviyesi = 2, // Banka / Altın Hesabı
                temelOdul = 6000f,
                hikayeNotu = "Mutfak masrafları için para biriktiren, gün paralarını toplayan tipik ev hanımı. Altın hesabı açmayı düşünüyor.",
                secenek1Tepkisi = "İnternetle SMS ile işim olmaz evladım, beni böyle çekiliş mesajlarıyla rahatsız etmeyin.",
                secenek2Tepkisi = "X Bankası'ndan mı arıyorsunuz? Tam da altınlarımı güvenli bir altın hesabına yatırmayı düşünüyordum, ne gibi avantajlarınız var?",
                secenek3Tepkisi = "Aman Allah'ım polis mi! Beyim duymasın tansiyonu fırlar, bizim suçla ne işimiz olur kapatıyorum!"
            };

            // 2. Kurban: Taksici Kemal Usta
            adayKurbanlar[1] = new KurbanVerisi
            {
                kurbanTanimi = "Taksici Kemal Usta (48)",
                baslangicCumlesi = "Alo, duraktayım müşteri bekliyorum, kimsiniz?",
                dogruRiskSeviyesi = 3, // Polis
                temelOdul = 5000f,
                hikayeNotu = "Gece gündüz takside direksiyon sallayan, birikimini arabaya bağlamış, trafik cezalarından ve polis denetimlerinden çok korkan bir taksi şoförü.",
                secenek1Tepkisi = "Taksiye müşteri mi bindi hediye mi geldi belli değil, boş SMS'lerle kafamı şişirmeyin!",
                secenek2Tepkisi = "Bankalara borcum gırtlağa kadar zaten, yeni kredi falan istemiyorum birader.",
                secenek3Tepkisi = "Memur bey valla kırmızıda geçmedim! Ne oldu, plakamıza bir ceza mı kesildi, emredin dinliyorum..."
            };
        }
    }

    public void AltinciKurbaniHazirla()
    {
        if (altinciKurban == null || altinciKurban.asamalar == null || altinciKurban.asamalar.Length < 3)
        {
            altinciKurban = new CokAdimliKurban
            {
                kurbanTanimi = "Holding Patronu Servet Bey (58)",
                hikayeNotu = "Büyük bir holdingin yönetim kurulu başkanı. Aşırı şüpheci, zeki ve otoriter biri. Tek bir açık verirseniz telefonu kapatır! 3 aşamalı ikna gerektirir.",
                temelOdul = 35000f,
                asamalar = new CokAdimliAsama[]
                {
                    new CokAdimliAsama
                    {
                        kurbanCumlesi = "Alo, kimsiniz? Şahsi hattımı şirket sekreterliğim haricinde kimse bilmez! Derhal neden aradığınızı açıklayın!",
                        secenek1Yazi = "Holdinginize özel VIP hediye paketi tanımlandı.",
                        secenek2Yazi = "Özel Bankacılık yöneticinizim. Şirket hesabınızda 5 Milyon TL şüpheli transfer var!",
                        secenek3Yazi = "Polisiz, hakkınızda yakalama kararı var teslim olun!",
                        dogruSecenek = 2, // Banka
                        basariliTepki = "Ne?! 5 Milyon TL mi? Hangi şirket hesabı bu, detay verin derhal!",
                        basarisizTepki = "Ben holding patronuyum, hediye veya kuru gürültüyle mi uğraşacağım! Kapatıyorum!"
                    },
                    new CokAdimliAsama
                    {
                        kurbanCumlesi = "Böyle bir para transferinden haberim yok! Genel müdürümü arayıp teyit ettireceğim, ayrıca nereden bileyim resmi bir kurum olduğunuzu?",
                        secenek1Yazi = "Doğrulama SMS'i attım, hemen onaylayın.",
                        secenek2Yazi = "Şubeye gelin kahve eşliğinde detayları konuşalım.",
                        secenek3Yazi = "MASAK ve Siber Şube operasyonu devraldı Servet Bey. Dosyada gizlilik kararı var, kimseyi arayamazsınız!",
                        dogruSecenek = 3, // Polis
                        basariliTepki = "MASAK mı?! Tamam memur bey, kimseye haber vermiyorum. Olayın aslı nedir?",
                        basarisizTepki = "Telefonda bu işler olmaz, avukatımı gönderiyorum! (Telefonu kapattı)"
                    },
                    new CokAdimliAsama
                    {
                        kurbanCumlesi = "Ben saygın bir iş insanıyım, adımın böyle bir soruşturmaya karışması holdingi bitirir! Bu beladan nasıl kurtulacağız?!",
                        secenek1Yazi = "Gönderdiğim linke tıklayıp formu onaylayın.",
                        secenek2Yazi = "Holding kredinizi artıralım.",
                        secenek3Yazi = "Şirket fonlarını bloke edilmekten kurtarmak için geçici devlet koruma emanet havuzuna aktarmalıyız!",
                        dogruSecenek = 3, // Polis
                        basariliTepki = "Haklısınız memur bey, holdingin hesapları dondurulmadan emanet havuzuna aktarımı yapalım. Ne kadar aktarmam gerekiyor?",
                        basarisizTepki = "Bana masal anlatmayın, siz dolandırıcısınız! (Telefonu kapattı)"
                    }
                }
            };
        }
    }

    public void OrjinalButonYazilariniKaydet()
    {
        if (hediyeButonu != null)
        {
            var tmp = hediyeButonu.GetComponentInChildren<TMP_Text>();
            if (tmp != null) orjHediyeYazi = tmp.text;
        }
        if (bankaButonu != null)
        {
            var tmp = bankaButonu.GetComponentInChildren<TMP_Text>();
            if (tmp != null) orjBankaYazi = tmp.text;
        }
        if (polisButonu != null)
        {
            var tmp = polisButonu.GetComponentInChildren<TMP_Text>();
            if (tmp != null) orjPolisYazi = tmp.text;
        }
    }

    public void ButonYazilariniAyarla(string hediye, string banka, string polis)
    {
        // Uzun ve detaylı seçeneklerin hiçbir kelimesi yarım kalmadan tam okunabilmesi için geniş ve yüksek butonlar
        Vector2 buyukBoyut = new Vector2(146f, 82f);
        float yKonum = -104f;

        GameObject[] butonlar = { hediyeButonu, bankaButonu, polisButonu };
        float[] xKonumlar = { -205f, -55f, 95f };
        string[] yazilar = { hediye, banka, polis };

        for (int i = 0; i < 3; i++)
        {
            if (butonlar[i] == null) continue;
            var rt = butonlar[i].GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(xKonumlar[i], yKonum);
                rt.sizeDelta = buyukBoyut;
            }

            var tmp = butonlar[i].GetComponentInChildren<TMP_Text>();
            if (tmp != null)
            {
                var tRt = tmp.GetComponent<RectTransform>();
                if (tRt != null)
                {
                    tRt.anchorMin = Vector2.zero;
                    tRt.anchorMax = Vector2.one;
                    tRt.offsetMin = new Vector2(5f, 4f);
                    tRt.offsetMax = new Vector2(-5f, -4f);
                }
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin = 6.5f;
                tmp.fontSizeMax = 12.5f;
                tmp.textWrappingMode = TextWrappingModes.Normal;
                tmp.overflowMode = TextOverflowModes.Overflow;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.text = yazilar[i];
            }
        }
    }

    private CokAdimliAsama AsamaOlustur(string soru, string s1, string s2, string s3, int dogru, string basarili, string basarisiz)
    {
        return new CokAdimliAsama
        {
            kurbanCumlesi = soru,
            secenek1Yazi = s1,
            secenek2Yazi = s2,
            secenek3Yazi = s3,
            dogruSecenek = dogru,
            basariliTepki = basarili,
            basarisizTepki = basarisiz
        };
    }

    public void KolayKurbanlariHazirla()
    {
        bool yenidenOlustur = (
            kolayKurbanlar == null ||
            kolayKurbanlar.Length < 10 ||
            kolayKurbanlar[0] == null ||
            kolayKurbanlar[0].seviye2Asamalari == null ||
            kolayKurbanlar[0].seviye2Asamalari.Length < 5 ||
            string.IsNullOrEmpty(kolayKurbanlar[0].seviye2Asamalari[0].secenek2Yazi) ||
            kolayKurbanlar[0].seviye2Asamalari[0].secenek2Yazi.Length < 35
        );
        if (yenidenOlustur)
        {
            kolayKurbanlar = new KurbanVerisi[10];

            kolayKurbanlar[0] = new KurbanVerisi {
                kurbanTanimi = "Saf Safi Efendi (45)",
                baslangicCumlesi = "Alo? Milli piyangodan aradığınızı söylemişlerdi, doğru mu?",
                dogruRiskSeviyesi = 1,
                temelOdul = 8000f,
                hikayeNotu = "Piyangodan büyük ikramiye kazandığına hemen inanan, her çekiliş SMS'ine atlayan saf bir devlet memuru.",
                secenek1Tepkisi = "İnanamıyorum! Büyük yılbaşı ikramiyesi bana mı çıktı?! Hemen ne yapmam gerektiğini söyleyin!",
                secenek2Tepkisi = "Bankayla kredilerle işim olmaz, ben ikramiye haberini bekliyorum.",
                secenek3Tepkisi = "Aman memur bey ne polisi, ben suçsuz günahsız bir vatandaşım!",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Alo? Milli piyangodan aradığınızı söylediler, gerçekten büyük ikramiye bana mı çıktı?",
                        "Evet Safi Bey, 5 Milyon TL'lik yılbaşı çekilişinin resmi talihlisi sizsiniz!",
                        "İkramiyeniz onaylandı ancak önce Ankara genel merkezimize şahsen gelmelisiniz.",
                        "Çekiliş sonuçları henüz noter onayında, haftaya resmi gazeteden kontrol edin.", 1,
                        "Elim ayağım titriyor! 5 Milyon TL mi?!", "Ankara'ya şahsen gelemem ki, haftaya da kim öle kim kala!"),
                    AsamaOlustur("Ama ben biletimi geçen hafta ceketimin cebinde yıkamıştım, yine de alabilir miyim?",
                        "Yıpranmış biletlerde önce genel müdürlüğe ıslak imzalı dilekçe göndermeniz şart.",
                        "T.C. kimlik numaranız dijital sistemde kayıtlı olduğu için kağıt bilete gerek yok!",
                        "Barkodu okunmayan biletler geçersiz sayılır, ancak mahkeme kararıyla alabilirsiniz.", 2,
                        "Oh şükürler olsun! Dijital sistem ne güzel şeymiş!", "Mahkemeyle dilekçeyle uğraşacaksak işimiz zor..."),
                    AsamaOlustur("Peki komşum 'telefondakilere hemen inanma' dedi, gerçekten genel merkezden misiniz?",
                        "İsterseniz telefonu kapatıp yarın mesai saatinde şubemizden teyit edebilirsiniz.",
                        "Komşunuzu da hattımıza bağlayın, noter yetkilimiz kendisine durumu izah etsin.",
                        "Noter huzurunda sesli kayıttayız, 5 dakikada onaylamazsanız hak yedek talihliye geçer!", 3,
                        "Aman yedek talihliye geçmesin! Hemen onaylıyorum!", "Doğru dediniz, ben yarın şubeye gidip bir sorayım en iyisi..."),
                    AsamaOlustur("Parayı hangi hesabıma yatıracaksınız? Hemen bugün geçer mi?",
                        "İkramiyeniz 30 iş günü içinde devlet tahvili olarak taksit taksit aktarılacak.",
                        "Maaş hesabınıza tek seferde yatacak ancak önce Merkez Bankası bloke harcını açmalıyız.",
                        "Zırhlı kuryemiz parayı nakit getirecek, kapıda teslim tutanağı imzalayacaksınız.", 2,
                        "Bloke harcı mı? Emekli maaşım yeni yattı, hemen ödeyebilirim!", "30 gün bekleyemem, kapıda nakit para da tehlikeli olur!"),
                    AsamaOlustur("İnternet bankacılığımı açtım evladım, bloke harcını gönderince 5 Milyon hemen yatacak değil mi?",
                        "Harç tutarını şimdi sisteme giriyorum, onayladığınız saniye ikramiye hesabınıza geçecek!",
                        "Önce vergi dairesinden borcu yoktur yazısı alıp dekontla birlikte bize fakslayın.",
                        "Şimdi sadece ön başvuru kaydı açalım, harcı yarın sabah gişeden memura yatırırsınız.", 1,
                        "Hemen onaylıyorum evladım, yaşasın zengin oldum!", "Vergi dairesine gişeye gidersem memurlar beni vazgeçirir!")
                }
            };

            kolayKurbanlar[1] = new KurbanVerisi {
                kurbanTanimi = "Mirasyedi Tolga (24)",
                baslangicCumlesi = "Selam, kim arıyor? Partideyim şu an ses gelmiyor.",
                dogruRiskSeviyesi = 2,
                temelOdul = 20000f,
                hikayeNotu = "Dededen kalan mirası gece kulüplerinde ezen, sahte VIP yatırım fonu ve yüksek faiz duyunca sorgulamayan zengin çocuk.",
                secenek1Tepkisi = "SMS çekilişi mi? Abi 5 bin liralık telefona mı kaldım ben, dalga mı geçiyorsun?",
                secenek2Tepkisi = "VIP özel yatırım fonu ve garanti %50 getiri mi? Tam aradığım şey, hesabımı hemen tanımlayın!",
                secenek3Tepkisi = "Polis mi? Benim babam kim biliyor musun sen, kimi arıyorsun!",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Selam, kulüpteyim müzik çok yüksek. Kimsin, ne için aradın?",
                        "Bankamızın uzun vadeli bireysel emeklilik ve birikim fonu kampanyası için arıyorum.",
                        "İsviçre Özel Portföy Yönetimi'nden arıyorum, elit mirasyedilere özel gizli VIP fon açıldı.",
                        "Borsa İstanbul halka arz departmanından arıyorum, yeni sanayi hisselerimiz satışa çıktı.", 2,
                        "İsviçre VIP fonu mu? Bak bu ilgimi çekti, dışarı çıktım anlat!", "Bireysel emeklilikle sanayi hissesiyle işim olmaz birader!"),
                    AsamaOlustur("Dedemin mirasını ikiye katlamak istiyorum, bu fonun getirisi ve ayrıcalıkları ne?",
                        "Yıllık %45 devlet tahvili getirisi ve havalimanı iç hatlar ücretsiz lounge kullanımı.",
                        "5 yıl vadeli altın endeksli koruma fonu ve şirket genel kurulunda oy kullanma hakkı.",
                        "Haftalık net %60 döviz bazlı garanti getiri ve Monaco VIP yat kulübü özel üyeliği!", 3,
                        "Monaco yat kulübü ve haftalık %60 mı?! Tam benlik iş!", "5 yıl kim bekleyecek birader, iç hatlar lounge neyime!"),
                    AsamaOlustur("Ama ailemizin mali müşaviri 'imzasız fona para yollama' demişti...",
                        "Bu gizli milyarderler kulübüne sadece referans koduyla girilir, sıradan müşavirler bilmez!",
                        "Haklısınız, sözleşmeyi yarın mali müşavirinizin ofisine kargolayalım birlikte inceleyin.",
                        "Müşavirinizle konferans görüşmesi yapalım, bilanço tablolarımızı kendisine sunalım.", 1,
                        "Doğru söylüyorsun, o yaşlı adam ne anlar VIP yat kulübünden!", "Tamam o zaman, müşavirim evrakları incelemeden kuruş yollamam!"),
                    AsamaOlustur("Kontenjan dolmadan beni de listeye yaz dostum, ne yapmam lazım?",
                        "Pasaport ve ikametgah belgelerinizi İsviçre konsolosluğundan onaylatıp bize postalamanız lazım.",
                        "Son 1 kişilik VIP koltuk kaldı, ön katılım teminatını şimdi onaylarsanız koltuk sizindir!",
                        "Önümüzdeki ay Zürih'te yapılacak yönetim kurulu mülakatına bizzat katılmanız gerekiyor.", 2,
                        "Son 1 koltuk mu?! Kimseye kaptırmam o koltuğu!", "Konsoloslukla mülakatla kim uğraşacak şimdi ya, soğudum valla..."),
                    AsamaOlustur("Limitim açık dostum, kulüp katılım teminatını hemen geçiyorum!",
                        "Önce aile holdinginizin yönetim kurulundan resmi yetki belgesi alıp sisteme yükleyin.",
                        "Transferi yarın sabah şubeye gidip uluslararası SWIFT formu doldurarak yapabilirsiniz.",
                        "VIP üyeliğinizi anında başlatıyorum Tolga Bey, şimdi aktaracağınız teminatı onaylayın!", 3,
                        "Tamamdır dostum, parayı geçtim bile, Monaco'da görüşürüz!", "Babamın holdinginden belge istersem mirası bloke ederler, kapat!")
                }
            };

            kolayKurbanlar[2] = new KurbanVerisi {
                kurbanTanimi = "Korkak Muhasebeci Necmi (50)",
                baslangicCumlesi = "Buyrun efendim, şirket muhasebesindeyim...",
                dogruRiskSeviyesi = 3,
                temelOdul = 15000f,
                hikayeNotu = "Şirket hesaplarında ufak oynamalar yapmış, mali polisten ve teftişten ödü kopan panik bir muhasebeci.",
                secenek1Tepkisi = "SMS falan atmayın, meşgulüm şirket denetimi var zaten!",
                secenek2Tepkisi = "Kredi istemiyorum, şirketin nakit akışı iyi durumda.",
                secenek3Tepkisi = "Mali Suçlar ve Polis mi?! Aman Allah'ım! Ne oldu memur bey, teftişe mi geldiniz? Ne emrederseniz yaparım!",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Buyrun efendim, şirket bilançolarını kapatıyordum, kiminle görüşüyorum?",
                        "Ticaret Odası sicil servisinden arıyoruz, yıllık aidat ödemenizde gecikme görünüyor.",
                        "Vergi Dairesi arşiv bölümünden arıyoruz, geçen yılki beyannamenizde imza eksikliği var.",
                        "Mali Suçlar Başmüfettişliği'nden arıyoruz, şirket bilançolarınızda naylon fatura tespit edildi!", 3,
                        "N-naylon fatura mı?! Aman müfettiş bey, elim ayağım buz kesti!", "Aidat veya imza eksikliği kolay iş, ben de korktum bir an..."),
                    AsamaOlustur("Vallahi sadece ufak bir kasa farkıydı müfettiş bey, patronun haberi bile yok!",
                        "Her şey MASAK ekranımızda kayıtlı, dosya savcılığa sevk edilirse 10 yıl hapis cezası var!",
                        "Şirket patronunuzu hemen arayıp tüm kasa kayıtlarını bizzat kendisine inceleteceğiz.",
                        "Haftaya3 kişilik denetim heyetiyle şirketinize gelip tüm klasörleri mühürleyeceğiz.", 1,
                        "10 yıl hapis mi?! Çoluğum çocuğum var müfettiş bey, ocağım söner!", "Patronu ararsanız veya şirkete gelirseniz ben hemen avukat tutayım!"),
                    AsamaOlustur("Kurban olayım bir çıkış yolu gösterin müfettiş bey, sicilim tertemizdi benim!",
                        "Avukatınızla birlikte nöbetçi mahkemeye gidip etkin pişmanlık dilekçesi vermelisiniz.",
                        "Dosya henüz savcı ekranına düşmedi, 'Vergi Uzlaşma Harcı' yatırırsanız dosyayı kapatırız.",
                        "Tüm şirket ortaklarının imzasıyla vergi mahkemesine itiraz davası açabilirsiniz.", 2,
                        "Uzlaşma harcı mı?! Allah sizden razı olsun, ne gerekiyorsa öderim!", "Mahkemeye veya ortaklara gidersem her şey ortaya çıkar, bittim ben!"),
                    AsamaOlustur("Vergi dairesine gidip vezneye mi yatırayım bu uzlaşma harcını?",
                        "Sakın daireye gitmeyin sicilinize işlenir, doğrudan teftiş kurulu emanet hesabına atacaksınız!",
                        "Evet, şirket kaşesiyle vergi dairesi veznesine gidip resmi uzlaşma makbuzu kestirin.",
                        "Önce resmi gazetede düzeltme ilanı yayınlatıp harcı devlet bankası gişesine yatırın.", 1,
                        "Çok haklısınız, daireye gidersem patron duyar! Emanet hesabına atayım!", "Tamam, ben hemen vergi dairesi veznesine gidip memura sorayım..."),
                    AsamaOlustur("Hesap ekranını açtım müfettiş bey, yeter ki dosyam silinsin, hemen gönderiyorum!",
                        "Önce şirket genel müdürünüze telefon açıp bu transfer için yazılı onay isteyin.",
                        "Dosyanızı sistemden kalıcı olarak siliyorum, şimdi uzlaşma harcını aktarabilirsiniz!",
                        "İsterseniz işlemi durduralım, yarın sabah savcılık kaleminde ifade verdikten sonra ödeyin.", 2,
                        "Hemen gönderdim müfettiş bey, lütfen dosyayı kapatın!", "Genel müdüre veya savcılığa gidersem kelepçeyi takarlar, kapatıyorum!")
                }
            };

            kolayKurbanlar[3] = new KurbanVerisi {
                kurbanTanimi = "Kriptocu Can (22)",
                baslangicCumlesi = "Alo kanka kimsin? Yeni coin projesi mi?",
                dogruRiskSeviyesi = 1,
                temelOdul = 9000f,
                hikayeNotu = "Airdrop, bedava token ve hediye bağlantılara sorgusuz sualsiz tıklayan öğrenci kripto sevdalısı.",
                secenek1Tepkisi = "Ücretsiz VIP token airdrop linki mi geldi? Hemen tıklayıp onaylıyorum, kaçırmam!",
                secenek2Tepkisi = "Bankacılık sistemi mi kaldı abi, biz kriptocuyuz geleneksel parayla işimiz yok.",
                secenek3Tepkisi = "Polis mi? Kripto ticareti yasal kardeşim, ne anlatıyorsunuz?",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Alo kanka, grafik takip ediyordum. Hangi borsa için aradın?",
                        "Global Launchpad'den arıyoruz, cüzdanın 100.000$'lık Mega Airdrop whitelist'ine seçildi!",
                        "Yerel borsa müşteri hizmetlerinden arıyoruz, hesabında rutin KYC kimlik güncellemesi var.",
                        "Sermaye Piyasası kripto vergi biriminden arıyoruz, yıllık alım satım beyanın eksik.", 1,
                        "100.000$ Mega Airdrop mu?! Ciddi misin kanka?!", "KYC veya vergi beyanıyla uğraşamam şu an kanka ya!"),
                    AsamaOlustur("Hangi ağ üzerinde dağıtılıyor bu tokenlar? Kontrat hazır mı?",
                        "Geleneksel SWIFT banka havalesiyle merkez borsamızdaki vadeli hesabına tanımlanacak.",
                        "Testnet ağında deneme tokenı olarak dağıtılacak, gerçek paraya çevrilmesi 2 yıl sürecek.",
                        "Layer-2 Zero-Knowledge akıllı kontrat havuzundan doğrudan soğuk cüzdanına aktarılacak!", 3,
                        "Vay be Layer-2 ZK kontratı! Teknolojiye bak!", "SWIFT havalesi veya 2 yıllık Testnet coin işime yaramaz birader!"),
                    AsamaOlustur("Ama geçen gün arkadaşım sahte linke tıklayıp cüzdanını sıfırlattı, güvenli mi?",
                        "Cüzdan güvenliği için 12 kelimelik gizli seed phrase şifreni bize söylemen gerekiyor.",
                        "Senden seed phrase istemiyoruz, sadece akıllı kontrat likidite kilidini doğrulayacağız!",
                        "Güvenmiyorsan cüzdanını silip devlet bankasından vadeli mevduat hesabı açabilirsin.", 2,
                        "Seed phrase istemiyorsanız %100 güvenlidir o zaman!", "Seed phrase mi istiyorsun?! Scammer mısın birader kapatıyorum!"),
                    AsamaOlustur("Süper! Peki 100.000$ değerindeki tokenlar ne zaman cüzdanıma düşer?",
                        "Havuz kapanmadan önce Bridge ve Gas Fee teminatını yatırdığın saniye otomatik düşecek!",
                        "Önümüzdeki yıl yapılacak borsa listelemesinden sonra 24 ay taksitle cüzdanına yatacak.",
                        "Noterden onaylı kripto varlık beyannamesi gönderdiğin zaman sıraya alınacaksın.", 1,
                        "Gas Fee teminatı mı? Hemen hallederim, yeter ki havuz kapanmasın!", "24 ay taksitle veya noterle airdrop mu olur abi, vazgeçtim."),
                    AsamaOlustur("Borsa cüzdanımı açtım kanka, Gas Fee ve likidite teminatını hemen yolluyorum!",
                        "İşlemi durdurduk, cüzdan adresin kara listede olduğu için airdrop hakkın iptal edildi.",
                        "Kontrat adresini senin için aktif ettim Can, şimdi göndereceğin teminat tutarını onayla!",
                        "Teminatı göndermeden önce MASAK kripto denetim kurulundan izin belgesi alman şart.", 2,
                        "Gönderdim gitti kanka, to the moon!", "Kara liste mi? MASAK izni mi? Kapat abi uğraşamam!")
                }
            };

            kolayKurbanlar[4] = new KurbanVerisi {
                kurbanTanimi = "Emekli Mualla Hanım (67)",
                baslangicCumlesi = "Alo? Evladım kimsin? Gözlüğümü arıyordum.",
                dogruRiskSeviyesi = 2,
                temelOdul = 18000f,
                hikayeNotu = "Bankadaki emekli ikramiyesini enflasyona kaptırmaktan korkan, yüksek faizli altın hesabı arayan yaşlı teyze.",
                secenek1Tepkisi = "Gözlerim görmüyor evladım, SMS falan okuyamam ben.",
                secenek2Tepkisi = "X Bankası devlet garantili altın koruma hesabı mı? Ay çok sağol evladım, hemen paramı aktarayım güvende kalsın.",
                secenek3Tepkisi = "Polis mi? Tansiyon ilacımı almam lazım, bayılacağım şimdi!",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Alo evladım, gözlüğümü takayım... Kimsin, nereden arıyorsun?",
                        "Özel bir kripto para borsasından arıyorum teyzeciğim, birikiminle kaldıraçlı işlem yapalım.",
                        "Merkez Bankası Yaşlıları Koruma Birimi'nden arıyorum Mualla Teyzeciğim, hayırlı günler.",
                        "İcra müdürlüğünden arıyoruz Mualla Hanım, ödenmemiş senetleriniz için hacze geliyoruz.", 2,
                        "Ay sağol evladım, ne kadar kibar bir memursun!", "Ne kriptosu ne icrası evladım, tansiyonumu yükseltmeyin!"),
                    AsamaOlustur("Emekli maaşıma zam mı geldi yoksa evladım, neden aradın?",
                        "Bankadaki birikiminiz erimesin diye devletimiz emeklilere %100 altın koruma bonusu veriyor.",
                        "Emekli maaşınız sistem hatası nedeniyle 6 aylığına donduruldu, şubeye gelmeniz lazım.",
                        "Birikiminizi yurt dışı hisse senedi fonlarına yatırmanız için kampanya başlatıldı.", 1,
                        "Altın koruma bonusu mu?! Vallahi rahmetli beyimin bıraktığı birikimim vardı!", "Maaşım mı donduruldu?! Yurt dışı hissesi neymiş, kapatıyorum!"),
                    AsamaOlustur("Ama oğlum 'anne telefonda kimseye para yollama' diye sıkı sıkı tembihledi...",
                        "O zaman hemen telefonu kapatıp oğlunuzu arayın, kendisi şubemize gelip işlem yapsın.",
                        "Oğlunuza haber verirseniz emekli maaşınız iptal olur, bu işlemi kimseye söylememelisiniz.",
                        "Oğlunuz çok haklı yabancılara yollamayın, ben devletin başveznedarıyım ona sürpriz yapacağız!", 3,
                        "Canım evladım benim, oğlum altınların ikiye katlandığını görünce çok sevinecek!", "Dur ben önce oğlumu arayıp sorayım o zaman evladım..."),
                    AsamaOlustur("Nasıl geçireceğiz birikimimi bu devlet garantili altın hesabına evladım?",
                        "Evdeki tüm nakit parayı ve bilezikleri poşete koyup apartman görevlisine teslim edin.",
                        "Paranız kendi hesabınızda kalacak, sadece devlet altın sigorta mührü için teminat yatıracaksınız.",
                        "Şubeye gelip 20 sayfalık yabancı dilde yatırım sözleşmesini imzalamanız gerekiyor.", 2,
                        "Kendi hesabımda kalacaksa içim çok rahat etti evladım!", "Apartman görevlisine bilezik mi verilirmiş evladım, şüphelendim senden!"),
                    AsamaOlustur("Tamam evladım, Allah devletimize zeval vermesin, hemen yatırıyorum sigorta parasını!",
                        "Önce e-Devlet şifrenizi ve kredi kartınızın arkasındaki güvenlik kodunu bana okuyun.",
                        "İsterseniz bugün işlem yapmayalım, haftaya oğlunuzla birlikte merkez şubemize gelin.",
                        "Allah razı olsun Mualla Teyzem, şimdi aktaracağınız altın sigorta tutarını onaylayalım!", 3,
                        "Hemen onayladım evladım, dualarım seninle!", "Oğlum kart şifreni kimseye okuma dedi, haftaya şubeye geliriz!")
                }
            };

            kolayKurbanlar[5] = new KurbanVerisi {
                kurbanTanimi = "Fırsatçı Müteahhit Rıza (44)",
                baslangicCumlesi = "Alo, şantiyedeyim ne vardı?",
                dogruRiskSeviyesi = 3,
                temelOdul = 35000f,
                hikayeNotu = "Kaçak kat çıkan, imar usulsüzlüğü yapan ve siber/mali polis operasyonunu duyunca dizleri titreyen fırsatçı müteahhit.",
                secenek1Tepkisi = "Çekiliş mesajı atanları şantiyeden kovuyorum ben, kapat!",
                secenek2Tepkisi = "Banka kredimiz açık zaten, ihtiyacımız yok.",
                secenek3Tepkisi = "İmar ve Mali Suçlar Başkanlığı mı?! Başkomiserim vallahi yanlış anlaşılma var! Dosyamı temizleyin, ne gerekiyorsa hemen öderim!",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Alo! Şantiyede beton döküyoruz gürültü var, kimsin çabuk söyle!",
                        "Belediye park ve bahçeler müdürlüğünden arıyoruz, şantiye önündeki ağaçları budayacağız.",
                        "Bakanlık Kaçak Yapı ve Mali Suçlar Komisyonu'ndan arıyoruz, şantiyenize yıkım ekibi çıkıyor!",
                        "Yapı denetim laboratuvarından arıyoruz, geçen haftaki beton numuneniz standartlara uygun çıktı.", 2,
                        "Y-yıkım ekibi mi?! Aman başkomiserim bir saniye gürültüden uzaklaştım!", "Ağaç budamasıyla beton numunesiyle beni meşgul etmeyin kardeşim!"),
                    AsamaOlustur("Aman amirim, sadece çatı katına 2 daire fazladan çıktık, piyasadaki herkes yapıyor!",
                        "Dron kayıtları savcılık dosyasına girdi Rıza Bey, tüm mal varlığınıza tedbir konulmak üzere!",
                        "O zaman sorun yok Rıza Bey, kaçak katların inşaatına kaldığınız yerden devam edebilirsiniz.",
                        "Yarın zabıta ekiplerimiz şantiyeye gelip 500 TL idari çevre kirletme cezası kesecek.", 1,
                        "Mal varlığıma tedbir mi?! 30 daireyi topraktan sattım, batarım ben amirim!", "500 lira zabıta cezasıysa kolay iş canım, ben de korktum!"),
                    AsamaOlustur("Elimizi ayağımızı öpeyim amirim, bu yıkım kararını durdurmanın bir yolu yok mu?!",
                        "Topraktan sattığınız 30 dairenin parasını müşterilere faiziyle iade edip inşaatı durdurun.",
                        "Belediye meclisine dilekçe verip 6 ay sonraki imar komisyonu toplantısını bekleyin.",
                        "Binayı 'Acil Kentsel Dönüşüm Muafiyeti' listesine sokarsak yıkım ve tedbir kararı iptal olur!", 3,
                        "Muafiyet listesi mi?! Hemen sokalım amirim, ne gerekiyorsa yaparım!", "6 ay beklersem veya paraları iade edersem iflas ederim, kapat!"),
                    AsamaOlustur("Belediyedeki tanıdık memuru arayıp evrak göndereyim mi amirim?",
                        "Evet, hemen belediyedeki tanıdığınızı arayın, resmi yıkım dosyasını kendisiyle görüşün.",
                        "Sakın! Belediye şu an müfettiş kıskacında, doğrudan Ankara özel komisyon fonuna harç yatırın!",
                        "Evrakları şantiye şefinizle birlikte ilçe emniyet müdürlüğü danışmasına elden gönderin.", 2,
                        "Anlaşıldı amirim, kimseye çıt çıkarmam, doğrudan Ankara fonuna yatırırım!", "Dur ben belediyedeki tanıdığa veya emniyete bir sorayım önce..."),
                    AsamaOlustur("Şirket hesabını açtım amirim, muafiyet komisyon harcını hemen geçiyorum!",
                        "Yıkım emrini sistemden durduruyorum Rıza Bey, şimdi yatıracağınız muafiyet bedelini onaylayın!",
                        "Parayı yatırsanız bile çatıdaki 2 kaçak katı yarın sabah dozerlerle yıkacağız.",
                        "Şirket avukatınız ve muhasebecinizle birlikte Ankara'ya gelip bakanlıkta imza atın.", 1,
                        "Hemen havale geçtim amirim, sağ olun var olun!", "Yine de yıkacaksanız veya avukatla Ankara'ya geleceksek niye para yollayayım!")
                }
            };

            kolayKurbanlar[6] = new KurbanVerisi {
                kurbanTanimi = "Influencer Melis (26)",
                baslangicCumlesi = "Hiii, hikaye çekiyordum kim arıyor?",
                dogruRiskSeviyesi = 1,
                temelOdul = 12000f,
                hikayeNotu = "Bedava marka hediyesi ve lüks otel tatil çekilişi görünce hiç düşünmeden kişisel verilerini paylaşan sosyal medya heveslisi.",
                secenek1Tepkisi = "İnanmıyorum! Paris moda haftası ve lüks makyaj seti çekilişini ben mi kazandım?! Hemen bilgileri atıyorum!",
                secenek2Tepkisi = "Bankacılık konuşacak enerjim yok şu an, menajerimle görüşün.",
                secenek3Tepkisi = "Polis mi? Storylerimde telifli müzik mi kullandım yoksa?! Ne cezası bu?!",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Hiii selam! Reels videosu editliyordum, PR ajansından mı arıyorsunuz?",
                        "Paris Luxury PR Ajansı'ndan arıyoruz Melis Hanım, yılın yükselen moda ikonu seçildiniz!",
                        "Yerel bir temizlik ürünleri firmasından arıyoruz, storyde deterjan tanıtımı yaptırmak istiyoruz.",
                        "Sosyal medya vergi denetim biriminden arıyoruz, sponsorlu paylaşımlarınız incelemeye alındı.", 1,
                        "Oha şaka mı?! Paris Luxury PR mı?! Çığlık atacağım şimdi!", "Üf ne deterjanı ne vergisi be, modumu düşürdün kapat!"),
                    AsamaOlustur("Beni gerçekten takip ediyor muydunuz?! Kampanya detayları nedir?",
                        "Hesabınızdaki takipçilerin bot olduğunu tespit ettik, sayfanızın kapatılması için rapor hazırlıyoruz.",
                        "Aylık 500 TL karşılığında yerel mağazamızın indirim broşürlerini paylaşmanızı istiyoruz.",
                        "Kreatif direktörümüz profilinize bayıldı! 50.000 Euro sponsorluk ve Paris Moda Haftası VIP daveti hazır!", 3,
                        "50.000 Euro ve Paris Moda Haftası mı?! Storylerim yıkılacak!", "500 liraya broşür mü paylaşırım be, takipçilerim de organik hepsi!"),
                    AsamaOlustur("Ama geçen ay sahte bir ajans 'kargo parası' deyip beni kandırmıştı, biraz korkuyorum...",
                        "Endişeleniyorsanız davetiyenizi iptal edip doğrudan rakibiniz olan diğer influencer'a devredelim.",
                        "O amatörleri unutun! Adınıza özel Fransız VIP vizesi ve Business Class uçak biletiniz ayrıldı bile!",
                        "Sözleşmeyi menajerinize ve avukatınıza gönderelim, 15 günlük incelemeden sonra karar verin.", 2,
                        "Business Class bilet mi?! Sakın o kıza vermeyin, ben gidiyorum!", "Menajerime giderse komisyon keser, yine aynı numaraysa uğraşamam!"),
                    AsamaOlustur("Harikasınız! Peki Paris'e gitmeden önce ne yapmam gerekiyor?",
                        "Size gönderilen 15.000 Euro'luk tasarım çanta koleksiyonunun VIP gümrük sigortasını onaylamanız yeterli!",
                        "Mevcut Instagram hesabınızı tamamen silip sıfırdan yeni bir hesap açmanız gerekiyor.",
                        "Fransızca dil sınavına girip konsolosluktan ticari çalışma izni belgesi almalısınız.", 1,
                        "15.000 Euro'luk tasarım çantalar mı?! Gümrük sigortasını hemen öderim!", "Hesabımı niye sileyim, Fransızca sınavıyla ne işim olur deli misiniz!"),
                    AsamaOlustur("Kredi kartım elimde şekerim, VIP gümrük sigortasını hemen onaylıyorum!",
                        "Maalesef Paris uçuşları iptal edildi, kampanyayı gelecek yıla ertelemek zorunda kaldık.",
                        "Paris biletiniz ve çantalarınız kuryeye teslim ediliyor, şimdi sigorta tutarını onaylayın!",
                        "Ödeme yapmadan önce menajerinizle birlikte Ticaret Bakanlığı'ndan sponsorluk izni alın.", 2,
                        "Onayladım gitti tatlım, Paris bekle beni!", "Gelecek yıla mı ertelendi? Bakanlık izniyle kim uğraşacak, kapat!")
                }
            };

            kolayKurbanlar[7] = new KurbanVerisi {
                kurbanTanimi = "Galerici Fikret (39)",
                baslangicCumlesi = "Alo, dükkandayım buyur usta.",
                dogruRiskSeviyesi = 2,
                temelOdul = 25000f,
                hikayeNotu = "Oto galerisine acil nakit düşük faizli ticari filo kredisi arayan esnaf galerici.",
                secenek1Tepkisi = "Bana boş mesaj atmayın hemşerim, araba satıyoruz burada.",
                secenek2Tepkisi = "Oto galericilere özel sıfır faizli filo kredisi mi? Kralsın müdürüm, hemen evrakları hazır edelim!",
                secenek3Tepkisi = "Polis amirime selamlar, bizim vergi levhamız duvarda asılıdır.",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Alo, galeride müşteri var usta, araba mı alacaksın satacak mısın?",
                        "Sigorta şirketinden arıyoruz usta, galerinizdeki araçların kasko poliçelerini yenileyelim.",
                        "Ticaret Bakanlığı Gümrük Tasfiye Finansmanı'ndan arıyorum, galerilere özel ihalesiz 10 lüks araç düştü!",
                        "İlçe belediyesinden arıyoruz Fikret Bey, kaldırıma park ettiğiniz araçlar için zabıta gönderiyoruz.", 2,
                        "Gümrükten ihalesiz 10 lüks araç mı?! Müşteriyi savdım müdürüm, hemen anlat!", "Kaskoyla zabıtayla uğraştırmayın birader müşteri var dükkanda!"),
                    AsamaOlustur("Piyasanın yarı fiyatınadır o araçlar! Ödeme ve kredi şartları nedir müdürüm?",
                        "Sadece yetkili galericilere özel %0 faizli, 2 yıl ödemesiz devlet destekli filo kredisiyle teslim!",
                        "Araçların tamamı ağır hasar ve pert kayıtlıdır, bedelini bugün nakit olarak ödemeniz gerekir.",
                        "Yıllık %85 ticari kredi faiziyle ve galerinizin tapusunu ipotek göstererek alabilirsiniz.", 1,
                        "%0 faiz ve 2 yıl ödemesiz mi?! İlaç gibi gelir vallahi!", "Pert araçla veya %85 faizli ipotekle işim olmaz usta kapat!"),
                    AsamaOlustur("Yandaki galerici Nuri duymadan bu 10 aracın hepsini ben kapatayım! Evrak işi uzun sürer mi?",
                        "Resmi ihale ilanı haftaya tüm galericiler sitesinde yayınlanacak, açık artırmaya gireceksiniz.",
                        "Evrak onayı yaklaşık 6 ay sürer, bu sürede araçlar gümrük otoparkında bekletilir.",
                        "Nuri Bey az önce başvurdu bile! Ön tahsis teminatını ilk yatıran galeri araçları bugün çekiciyle alır!", 3,
                        "Vay çakal Nuri vay! Ona tek bir jant kapağı bile kaptırmam müdürüm!", "6 ay bekleyemem, açık artırmaya girerse karı kalmaz bu işin!"),
                    AsamaOlustur("Nuri'den önce yatırayım hemen! Nereye geçiyoruz bu ön tahsis teminatını?",
                        "Yandaki galerici Nuri Bey ile ortak hesap açıp teminatı yarı yarıya paylaşarak yatırın.",
                        "Doğrudan Tasfiye Kurulu Merkez Bloke hesabına ekspertiz teminatını geçin, tırlar yola çıksın!",
                        "Ankara gümrük müdürlüğüne şahsen gelip vezneye nakit teminat mektubu teslim etmeniz lazım.", 2,
                        "Tamamdır müdürüm, Merkez Bloke hesabına hemen geçiyorum!", "Nuri'yle ortak mı olacağım?! Ankara'ya gidene kadar araçlar kaçar!"),
                    AsamaOlustur("Çekicileri benim galerinin önüne yanaştırın müdürüm, teminatı hemen havale ediyorum!",
                        "Araçların motor ve şanzımanları sökülmüş durumda, sadece kaporta olarak teslim edeceğiz.",
                        "Önce noterden tüm galeri esnafı odası üyelerinin muvafakatname imzasını toplamanız şart.",
                        "Tırlar galeriniz için çıkış yapıyor Fikret Bey, şimdi ön tahsis teminat tutarını onaylayın!", 3,
                        "Havale tamam müdürüm, çayları demledim tırları bekliyorum!", "Motorsuz arabayı ne yapayım birader, esnaf odası imzasıyla kim uğraşır!")
                }
            };

            kolayKurbanlar[8] = new KurbanVerisi {
                kurbanTanimi = "Korsan Yayıncı Cenk (31)",
                baslangicCumlesi = "Alo? Maç saatinde neden arıyorsunuz?",
                dogruRiskSeviyesi = 3,
                temelOdul = 22000f,
                hikayeNotu = "İnternetten kaçak maç ve dizi yayını yapan, Siber Polis baskınından ödü patlayan genç yayıncı.",
                secenek1Tepkisi = "Spam SMS göndermeyin sunucular meşgul.",
                secenek2Tepkisi = "Banka hesaplarım zaten kripto üzerinden, kredi falan istemem.",
                secenek3Tepkisi = "Siber Suçlar Şube Müdürlüğü mü?! Abi lütfen sunucuları kapatmayın, tüm zararı tazmin etmeye hazırım ne kadar ceza varsa yatırayım!",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Alo? Derbi maçının yayını var şu an sunucu yoğun, kim arıyor?",
                        "İnternet servis sağlayıcınızdan arıyoruz, fiber modem güncellemesi için bağlantınızı keseceğiz.",
                        "Spor kanalı abonelik merkezinden arıyoruz, indirimli taraftar paketi kampanyamız başladı.",
                        "Siber Suçlar ve Telif Hakları Üst Kurulu'ndan arıyoruz, kaçak yayın sunucu IP adresini tespit ettik!", 3,
                        "N-ne?! Siber Suçlar mı?! Abi elim ayağım titredi yayını durdurdum!", "Maç saatinde abonelik veya modem araması yapmayın kardeşim!"),
                    AsamaOlustur("Abi vallahi VPN açıktı nasıl buldunuz?! Sadece birkaç arkadaşa izletiyordum!",
                        "Yurt dışı sunucu logların elimizde, yayıncı kuruluş 4 Milyon TL tazminat ve gözaltı kararı çıkarttı!",
                        "Biz de karakolda derbi maçını izlemek istiyoruz, bize reklamsız VIP yayın linki gönderir misin?",
                        "Sadece birkaç arkadaşa izlettiysen sorun yok, yayına kaldığın yerden devam edebilirsin.", 1,
                        "4 Milyon TL tazminat mı?! Abi ben o parayı ömrümde bir arada görmedim!", "Karakoldan maç linki mi istiyorsun? Polis değilsin sen be, kapat!"),
                    AsamaOlustur("Ekip kapıya mı geliyor şu an?! Kurban olayım bir çaresi yok mu komiserim?!",
                        "Avukatını arayıp yarın sabah fikri ve sınai haklar mahkemesinde savunma hazırlayabilirsin.",
                        "Siber ekip sokağın başında bekliyor, 'Dijital Telif Uzlaşma Fonu'na teminat yatırırsan geri çekeriz!",
                        "Bilgisayar kasalarını ve modemleri hemen pencereden aşağı atarsan delilleri yok edebilirsin.", 2,
                        "Uzlaşma fonu mu?! Abi hemen geri çekin ekibi, ne varsa yatırayım!", "Avukatımı arayayım veya kasaları saklayayım o zaman, telefonda para yollamam!"),
                    AsamaOlustur("Annem evde, polis görürse kalpten gider abi! Nereye yatırıyorum uzlaşma bedelini?",
                        "Anneni telefona ver, hakkındaki 4 Milyon TL'lik telif davasını bizzat kendisine tebliğ edelim.",
                        "Yarın sabah yayıncı kuruluşun genel müdürlüğüne gidip hukuk servisine nakit ödeme yap.",
                        "Sadece 3 dakikan var, Merkez Telif Emanet hesabına makbuz düşmezse ekip kapıyı çalıyor!", 3,
                        "3 dakika mı?! Tamam abi giriyorum mobil bankacılığa hemen!", "Anneme söylerseniz mahvolurum, yarın genel müdürlüğe gidip sorarım!"),
                    AsamaOlustur("Reklam gelirlerimin hepsini topladım komiserim, hemen emanet hesabına yolluyorum!",
                        "Ekibi beklemede tutuyorum Cenk, şimdi uzlaşma tutarını onayla ve soruşturma dosyasını kapatalım!",
                        "Parayı göndersen bile siber ekip birazdan eve girip tüm bilgisayarlarına el koyacak.",
                        "İşlemi durdurduk, önce emniyet siber suçlar şubesine gelip parmak izi vermen gerekiyor.", 1,
                        "Yolladım komiserim, tövbeler olsun bir daha kaçak yayın açarsam!", "Yine de eve girecekseniz veya şubeye geleceksem niye para yollayayım, kapat!")
                }
            };

            kolayKurbanlar[9] = new KurbanVerisi {
                kurbanTanimi = "Sosyetik Berrin Hanım (51)",
                baslangicCumlesi = "Alo, kuafördeyim tatlım, kimsiniz?",
                dogruRiskSeviyesi = 2,
                temelOdul = 40000f,
                hikayeNotu = "Pırlanta gerdanlıklarını ve dövizlerini banka özel kasasında sigortalatmak isteyen sosyetik zengin kadın.",
                secenek1Tepkisi = "Bana böyle ucuz promosyon SMS'leri göndermeyin rica ederim.",
                secenek2Tepkisi = "Özel Bankacılık VIP Kasa ve Mücevher Sigortası mı? Harika! Değerli taşlarımı hemen güvenceye alalım, işlem ücretini söyleyin.",
                secenek3Tepkisi = "Polis mi? Avukatım Burak Bey ile görüşün lütfen, benim böyle şeylerle ilgim olamaz.",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Alo tatlım, Nişantaşı'nda cilt bakımındayım, kimsiniz?",
                        "Belediye hayvan barınağından arıyoruz Berrin Hanım, kermesimiz için bağış topluyoruz.",
                        "Private Banking VIP Kasa Güvenlik Direktörlüğü'nden arıyorum, özel mücevher kasanızla ilgili acil durum var.",
                        "Kuaför malzemeleri toptancısından arıyoruz, saç boyası siparişlerinizde indirim kampanyamız var.", 2,
                        "Ay pırlanta gerdanlığım ve dövizlerim o kasada! Ne oldu kasama?!", "Saç boyası toptancısıyla kermesle benim ne ilgim var tatlım, kapatıyorum!"),
                    AsamaOlustur("Yoksa kasama bir şey mi oldu?! Kalbim sıkışıyor, çabuk söyleyin!",
                        "Maalesef kasanızdaki tüm mücevherler dün gece çalındı, karakola gelip tutanak tutmalısınız.",
                        "Kasa anahtarınızın yedeği kayboldu, çilingir çağırmak için şubeye gelip dilekçe vermelisiniz.",
                        "VIP kasa dairesi zırhlı sisteme taşınıyor, mücevherlerinizin 10 Milyon TL'lik Lloyd sigortası bugün yenilenmeli!", 3,
                        "Ay ödüm koptu! Zırhlı sisteme taşınıyorsa hemen yenileyelim sigortayı!", "Çalındı mı?! Çilingir mi?! Hemen avukatlarımı bankaya yolluyorum!"),
                    AsamaOlustur("Peki eşim Hakan Bey'i aradınız mı? Banka işleriyle genelde o ilgilenir...",
                        "Kasa sizin şahsi adınıza kayıtlı, VIP gizlilik protokolü gereği eşiniz dahil kimseyle paylaşamayız!",
                        "Evet Hakan Bey'i aradık, kendisi kasanızdaki tüm pırlantaları satıp hesabına aktarmamızı istedi.",
                        "İsterseniz işlemi bekletelim, siz önce Hakan Bey'i ve aile avukatınızı arayıp danışın.", 1,
                        "Çok doğru, o pırlantalar benim şahsi servetim! Hakan hiç karışmasın!", "Dur ben Hakan'ı ve avukatımı arayıp bir sorayım tatlım..."),
                    AsamaOlustur("Şimdi kuaförden çıkıp şubeye mi gelmem gerekiyor poliçe yenilemesi için?",
                        "Evet, Nişantaşı'ndan çıkıp merkez şubemize gelerek gişe sırası numarası almanız gerekiyor.",
                        "Sizi şubeye hiç yormuyoruz, VIP poliçe teminatını buradan onayladığınız an kraliyet kasasına taşınıyor!",
                        "Mücevherlerinizi bankamızın motorlu kuryesine teslim edin, ekspertiz sonrası tekrar kasaya koyalım.", 2,
                        "Kraliyet kasası mı?! Bakın bu VIP hizmete bayıldım, sıra beklemekten nefret ederim!", "Ben gişe sırası mı bekleyeceğim, motorlu kuryeye pırlanta mı verilir!"),
                    AsamaOlustur("Platin kartım elimde tatlım, kraliyet kasası poliçe teminatını hemen onaylıyorum!",
                        "Platin kartınızın limiti yetersiz görünüyor, işlemi iptal edip hesabınızı donduruyoruz.",
                        "Ödemeyi yapmadan önce vergi dairesinden mücevher veraset beyannamesi alıp şubeye getirin.",
                        "Kraliyet kasanız zırhlı dairede hazırlandı Berrin Hanım, şimdi poliçe teminat tutarını onaylayın!", 3,
                        "Onayladım tatlım, pırlantalarıma iyi bakın!", "Ne demek limit yetersiz, vergi dairesiyle benim ne işim olur!")
                }
            };
        }
    }

    // Vurduran Tezcan sonrası "Kurban Listesi" için 10 ilk + 10 yedek (toplam 20) yeni kurban ve dengeli 5'er adımlı diyaloglar
    public void KurbanListesi20Hazirla()
    {
        if (kurbanListesiIlk10 != null && kurbanListesiIlk10.Length == 10 && kurbanListesiYedek10 != null && kurbanListesiYedek10.Length == 10)
            return;

        kurbanListesiIlk10 = new KurbanVerisi[10];
        kurbanListesiYedek10 = new KurbanVerisi[10];

        // --- İLK 10 KURBAN ---
        kurbanListesiIlk10[0] = new KurbanVerisi {
            kurbanTanimi = "Kuyumcu Nevzat Bey (54)",
            baslangicCumlesi = "Alo, Kapalıçarşı'da dükkandayım, kiminle görüşüyorum?",
            dogruRiskSeviyesi = 3,
            temelOdul = 38000f,
            hikayeNotu = "Dükkanda faturasız külçe altın tutan, MASAK ve kaçakçılık denetiminden çok çekinen varlıklı bir kuyumcu.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Alo, Kapalıçarşı'da müşterim var, nereden arıyorsunuz?",
                    "Çarşı yönetiminden arıyoruz Nevzat Bey, vitrin camlarınızın temizlik aidatı gecikmiş.",
                    "Darphane ve MASAK Kaçak Altın Denetim Kurulu'ndan arıyoruz, kasanızda sertifikasız külçe ihbarı var!",
                    "Alarm güvenlik firmasından arıyoruz, dükkanınızın gece sensör bakımını haftaya yapacağız.", 2,
                    "S-sertifikasız külçe ihbarı mı?! Aman müfettiş bey, müşteriyi gönderdim hemen dinliyorum!", "Aidatla bakımla şimdi uğraşamam kardeşim müşteri var!"),
                AsamaOlustur("Vallahi sadece birkaç tane emanet külçe vardı amirim, kim ihbar etti bizi?",
                    "Baskın ekibimiz çarşı girişinde bekliyor, dükkana girilirse tüm altınlara el konulup mühürlenecek!",
                    "İhbarı kimin yaptığını öğrenmek için yarın savcılığa dilekçe verip sıraya girebilirsiniz.",
                    "Birkaç külçeden bir şey olmaz Nevzat Bey, satışlarınıza kaldığınız yerden devam edebilirsiniz.", 1,
                    "Dükkana mühür mü?! Aman amirim 40 yıllık esnafım, çarşıya rezil olurum!", "Savcılığa dilekçe vereyim o zaman, ben de önemli bir şey sandım!"),
                AsamaOlustur("Çarşı esnafının içinde polis baskını olursa itibarım biter! Nasıl durduracağız bu ekibi?",
                    "Kuyumcular odası başkanını arayıp durumu anlatın, belki sizin için kefil olur.",
                    "Dükkandaki tüm altınları çantaya doldurup arka kapıdan kaçmaya çalışabilirsiniz.",
                    "Altınları 'Darphane Kayıt Dışı Varlık Barışı' sistemine kaydettirip teminat yatırırsanız baskın iptal olur!", 3,
                    "Varlık barışı mı?! Hemen kaydedelim amirim, yeter ki ekip çarşıya girmesin!", "Oda başkanını ararsam dedikodu yayılır, kaçmak da olmaz!"),
                AsamaOlustur("Varlık barışı harcını çarşıdaki banka şubesine gidip gişeden mi yatırayım?",
                    "Sakın şubeye gitmeyin! Gişeden yapılırsa inceleme başlar, doğrudan Merkez Darphane emanet hesabına geçin!",
                    "Evet, külçeleri de yanınıza alıp banka gişe memuruna tek tek tarttırarak yatırın.",
                    "Önce vergi dairesinden geçmişe dönük 5 yıllık stok affı belgesi alıp bize fakslayın.", 1,
                    "Çok doğru amirim, şubeye gidersem memurlar sorar, hemen emanet hesabına geçeyim!", "Tamam, ben şubedeki müdür arkadaşıma gidip bir danışayım..."),
                AsamaOlustur("Mobil bankacılığı açtım amirim, Darphane varlık barışı teminatını şimdi onaylıyorum!",
                    "İşlemi durdurduk, ekip yine de dükkana gelip vitrindeki tüm bilezikleri sayacak.",
                    "Baskın ekibini çarşı kapısından geri çekiyorum Nevzat Bey, şimdi teminat tutarını onaylayın!",
                    "Onaylamadan önce dükkan ortağınız ve muhasebecinizle birlikte emniyete gelip ifade verin.", 2,
                    "Hemen onayladım amirim, Allah razı olsun dükkana zeval gelmedi!", "Yine de dükkana gelecekseniz veya ifade vereceksek para yollamam!")
            }
        };

        kurbanListesiIlk10[1] = new KurbanVerisi {
            kurbanTanimi = "Estetik Doktoru Selim (47)",
            baslangicCumlesi = "Buyrun, klinikte operasyon hazırlığındayım, kimsiniz?",
            dogruRiskSeviyesi = 3,
            temelOdul = 42000f,
            hikayeNotu = "Kliniğinde gümrüksüz botoks malzemesi kullanan, Sağlık Bakanlığı müfettişlerinden ödü kopan ünlü doktor.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Buyrun, klinikte hastam var, neden aradınız?",
                    "Tıbbi tekstil firmasından arıyoruz hocam, yeni sezon doktor önlüklerimizde kampanya var.",
                    "Sağlık Bakanlığı Tıbbi Cihaz ve Kaçak İlaç Teftiş Kurulu'ndan arıyoruz, kliniğinizde bandrolsüz ürün tespit edildi!",
                    "Hastane randevu sisteminden arıyoruz, gelecek haftaki izin günlerinizi teyit edecektik.", 2,
                    "B-bandrolsüz ürün mü?! Bir saniye müfettiş bey, odama geçtim kapıyı kapattım!", "Önlükle randevuyla şimdi ilgilenemem, asistanımı arayın!"),
                AsamaOlustur("Müfettiş bey sadece yurt dışından birkaç kutu dolgu malzemesi getirmiştim, cezası ağır mı?",
                    "Ruhsat iptali ve kliniğin süresiz mühürlenmesi kararı çıktı, basın mensupları da ekiple yolda!",
                    "Sadece birkaç kutuysa önemli değil hocam, hastalarınıza uygulamaya devam edebilirsiniz.",
                    "Gelecek ay yapılacak tıp kongresinde bu konuyla ilgili savunma sunumu yapmanız yeterli.", 1,
                    "Basın mensupları ve mühür mü?! Aman müfettiş bey, sosyetedeki tüm hastalarımı kaybederim!", "Önemli değilse içim rahatladı, iyi günler dilerim!"),
                AsamaOlustur("Klinik mühürlenirse kariyerim biter! Bu dosyayı basına yansımadan kapatamaz mıyız?",
                    "Tabipler odası disiplin kuruluna gidip gümrüksüz ürün kullandığınızı itiraf edin.",
                    "Ürünleri 'Uluslararası Klinik Araştırma Numunesi' statüsüne alıp bakanlık harcını yatırırsak dosya kapanır!",
                    "Hastalarınızın hepsini tek tek arayıp kullandığınız malzemelerin kaçak olduğunu açıklayın.", 2,
                    "Klinik araştırma numunesi mi?! Harika fikir müfettiş bey, hemen o statüye alalım!", "Hastalara veya odaya itiraf edersem beni meslekten atarlar!"),
                AsamaOlustur("Klinik muhasebecime söyleyeyim de bakanlık harcını resmi hesaptan mı geçsin?",
                    "Evet, muhasebeciniz açıklamaya 'kaçak botoks cezası' yazarak vergi dairesine göndersin.",
                    "Önce gümrük muhafaza müdürlüğüne gidip yurt dışı faturalarınızı ibraz etmeniz gerekiyor.",
                    "Muhasebeciniz duyarsa kayıtlara geçer! Şahsi hesabınızdan doğrudan Teftiş Emanet Fonu'na aktaracaksınız!", 3,
                    "Haklısınız, muhasebeci bilmesin, şahsi hesabımdan hemen emanet fonuna aktarayım!", "Durun muhasebecime ve gümrüğe bir sorayım o zaman..."),
                AsamaOlustur("Şahsi hesabımı açtım müfettiş bey, araştırma numunesi teminatını hemen gönderiyorum!",
                    "Teftiş ekibini durdurdum Selim Bey, şimdi aktaracağınız muafiyet teminat tutarını onaylayın!",
                    "Parayı yatırsanız da yarın sabah kliniğinizin kapısına kırmızı mühür vurulacak.",
                    "Transferden önce İl Sağlık Müdürü ile yüz yüze görüşüp ıslak imza almanız şart.", 1,
                    "Onayladım müfettiş bey, çok teşekkür ederim kariyerimi kurtardınız!", "Mühür vurulacaksa veya müdüre gideceksek transferi iptal ediyorum!")
            }
        };

        kurbanListesiIlk10[2] = new KurbanVerisi {
            kurbanTanimi = "Dizi Oyuncusu Berkay (29)",
            baslangicCumlesi = "Alo, sette karavandayım, menajerim mi yönlendirdi?",
            dogruRiskSeviyesi = 2,
            temelOdul = 32000f,
            hikayeNotu = "Hollywood dizisinde başrol ve uluslararası ödül vaadine hemen kapılan, şöhret düşkünü genç oyuncu.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Alo, sette sahne sıramı bekliyorum, kimsiniz?",
                    "Los Angeles Global Casting Direktörlüğü'nden arıyoruz Berkay Bey, yeni dijital platform dizisi başrolüne seçildiniz!",
                    "Yerel bir tiyatro kulübünden arıyoruz, çocuk oyunumuzda ücretsiz ağaç rolü oynar mısınız?",
                    "Set yemek firmasından arıyoruz, bugünkü öğle yemeği menüsünden memnun kaldınız mı?", 1,
                    "Los Angeles Global Casting mi?! İnanmıyorum, Hollywood hayalim gerçek oluyor!", "Çocuk tiyatrosuyla yemek firmasıyla vaktimi harcamayın lütfen!"),
                AsamaOlustur("Başrol için beni mi seçtiniz?! Peki proje bütçesi ve şartları nasıl?",
                    "Bölüm başı 2.000 TL telif vereceğiz, çekimler 3 yıl boyunca taşrada çadırda yapılacak.",
                    "Önce 500 kişinin katılacağı açık seçmelere gelip 3 saat sırada beklemeniz gerekiyor.",
                    "Bölüm başı 250.000 Dolar kaşe, Cannes Film Festivali kırmızı halı daveti ve özel jet tahsisi!", 3,
                    "Bölüm başı 250.000 Dolar ve Cannes kırmızı halı mı?! Hemen kabul ediyorum!", "500 kişiyle sırada mı bekleyeceğim, ben başrol oyuncusuyum kapat!"),
                AsamaOlustur("Menajerim şu an sette yanımda, telefonu ona vereyim sözleşmeyi konuşun isterseniz?",
                    "Tabii, menajerinize ve yapım şirketinize verin, komisyon şartlarını 1 ay müzakere edelim.",
                    "Hollywood gizlilik sözleşmesi gereği menajeriniz duyarsa rol rakibiniz olan jöne devredilir!",
                    "Menajerinizle birlikte Amerika konsolosluğuna gidip çalışma vizesi sırasına girin.", 2,
                    "Sakın o rakibim olan jöne vermeyin! Menajerime tek kelime bile etmem!", "O zaman menajerimle yapım şirketim incelesin, ben karışmayayım..."),
                AsamaOlustur("O jöne rol falan kaptırmam! Sözleşmeyi hemen bağlamak için ne yapıyoruz?",
                    "Uluslararası Oyuncular Sendikası (SAG) sigorta ve VIP vize teminatını şimdi onaylamanız yeterli!",
                    "Mevcut oynadığınız dizinin yönetmenine gidip işi bıraktığınızı basının önünde açıklayın.",
                    "İngilizce aksan kursuna yazılıp 6 ay sonra yapılacak dil sınavını geçmeniz gerekiyor.", 1,
                    "Sendika sigorta teminatı mı? Hemen öderim, yeter ki başrol benim olsun!", "6 ay dil sınavı bekleyemem, yönetmene de şimdi söyleyemem!"),
                AsamaOlustur("Banka uygulamamı açtım dostum, sendika ve VIP vize teminatını hemen geçiyorum!",
                    "Yapımcımız fikrini değiştirdi, başrolü rakibiniz olan oyuncuya vermeye karar verdik.",
                    "Hollywood sözleşmenizi ve özel jet biletinizi onaylıyorum Berkay Bey, şimdi tutarı girin!",
                    "Önce menajerinizden noter onaylı feragatname alıp Los Angeles ofisimize postayla gönderin.", 2,
                    "Gönderdim gitti dostum, Hollywood bekle beni!", "Rakibime verdiyseniz veya noterle uğraşacaksak kapatıyorum!")
            }
        };

        kurbanListesiIlk10[3] = new KurbanVerisi {
            kurbanTanimi = "Antikacı Hüseyin Bey (63)",
            baslangicCumlesi = "Buyrun efendim, müzayede kataloğunu inceliyordum...",
            dogruRiskSeviyesi = 1,
            temelOdul = 28000f,
            hikayeNotu = "Nadir Osmanlı eserleri ve gizli saray müzayedeleri duyunca heyecanlanan koleksiyoner antikacı.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Buyrun efendim, dükkanda eski el yazmalarını inceliyordum, kimsiniz?",
                    "Hurda metal toplayıcısıyım amca, dükkanda eski bakır kazan varsa kilosundan alayım.",
                    "İsviçre Saray Koleksiyonları Müzayede Evi'nden arıyoruz, kayıp Osmanlı altın saat koleksiyonu satışa çıktı!",
                    "Belediye ilaçlama ekibinden arıyoruz, dükkanınızdaki ahşap kurtları için ilaçlama yapacağız.", 2,
                    "Kayıp Osmanlı altın saat koleksiyonu mu?! Yıllardır o parçaların peşindeydim!", "Hurdayla ilaçlamayla işim olmaz evladım, antikacıyım ben!"),
                AsamaOlustur("O saatler paha biçilemezdir! Müzayedeye nasıl katılabilirim, katalog hazır mı?",
                    "Müzayede halka kapalıdır, sadece özel davetli 3 koleksiyonere ekspertiz fiyatının dörtte birine verilecek!",
                    "Açık artırma gelecek yıl Paris'te yapılacak, 500 antikacıyla birlikte salonda yarışacaksınız.",
                    "Eserler sahte replika olduğu için sadece dekoratif amaçlı hediyelik eşya olarak satılıyor.", 1,
                    "Değerinin dörtte birine ve sadece 3 özel davetliye mi?! Bu fırsatı kaçıramam!", "Replika eşyayla veya 500 kişilik açık artırmayla ilgilenmiyorum!"),
                AsamaOlustur("Fiyat muazzam! Ama eserlerin orijinallik sertifikasını görmeden nasıl emin olacağım?",
                    "Eserlerin sertifikası yok, aldıktan sonra kendiniz müzeye götürüp kontrol ettirebilirsiniz.",
                    "İsterseniz Kültür Bakanlığı müze müdürlüğünü arayıp eserlerin kaydını resmi olarak sorgulayın.",
                    "Topkapı ve Cenevre arşiv mühürlü sertifikalar dijital sistemde adına tescillendi, 10 dakikada onaylanmalı!", 3,
                    "Arşiv mühürlü sertifika hazırsa hiç şüphe kalmadı, 10 dakikayı kaçırmayalım!", "Durun ben önce müze müdürlüğünü arayıp bir sorgulatayım o zaman..."),
                AsamaOlustur("Peki bu nadide koleksiyonu İstanbul'daki dükkanıma nasıl ulaştıracaksınız?",
                    "Normal posta kargosuyla kutuya koyup göndereceğiz, kırılırsa sorumluluk kabul etmeyiz.",
                    "Diplomatik zırhlı kurye ile bugün teslim edilecek, sadece uluslararası müzayede sigorta harcını yatırmalısınız!",
                    "İsviçre'ye bizzat gelip gümrük beyannamesi doldurarak bavulunuzda getirmeniz gerekiyor.", 2,
                    "Diplomatik zırhlı kurye mi?! Çok güvenli, sigorta harcını hemen yatırırım!", "Posta kargosuyla antika mı taşınır, İsviçre'ye de gidemem şimdi!"),
                AsamaOlustur("Hesabımı açtım evladım, müzayede sigorta ve teminat harcını hemen yolluyorum!",
                    "Koleksiyonu sizin adınıza tescilledim Hüseyin Bey, şimdi sigorta teminat tutarını onaylayın!",
                    "Maalesef koleksiyonu az önce başka bir antikacıya sattık, işleminiz iptal edildi.",
                    "Parayı göndermeden önce Arkeoloji Müzesi'nden koleksiyonerlik yeterlilik belgesi alıp getirin.", 1,
                    "Onayladım evladım, zırhlı kuryeyi dört gözle bekliyorum!", "Başkasına sattıysanız veya müzeden belge alınacaksa vazgeçtim!")
            }
        };

        kurbanListesiIlk10[4] = new KurbanVerisi {
            kurbanTanimi = "Lojistikçi Harun Bey (49)",
            baslangicCumlesi = "Alo, tır filosu sevkiyat ekranındayım, çabuk söyleyin!",
            dogruRiskSeviyesi = 3,
            temelOdul = 36000f,
            hikayeNotu = "Uluslararası tır filosunda gümrük beyanı eksikleri olan, sınır kapısında tırlarının bağlanmasından korkan patron.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Alo, 40 tırın sevkiyatını yönetiyorum, neden aradınız?",
                    "Lastik kaplama firmasından arıyoruz Harun Bey, çıkma tır lastiği kampanyamız var.",
                    "Gümrükler Genel Müdürlüğü Kaçakçılık İstihbarat Dairesi'nden arıyoruz, sınırda 12 tırınıza el konuldu!",
                    "Otoyol işletmesinden arıyoruz, geçen ayki HGS geçişlerinizde 50 TL bakiye eksikliği var.", 2,
                    "12 tırıma sınırda el mi konuldu?! Aman müdürüm, içindeki mallar bozulursa batarım!", "Çıkma lastikle 50 liralık HGS ile vaktimi almayın kardeşim!"),
                AsamaOlustur("Müdürüm şoförlerin hatasıdır, benim gümrüksüz malla işim olmaz! Durum nedir?",
                    "Savcılık tüm filonuzun trafikten men edilip şirketinize 15 Milyon TL kaçakçılık cezası kesilmesini istedi!",
                    "Şoförlerinizle konuştuk, yanlış anlaşılma çözüldü, tırlarınız yoluna devam ediyor.",
                    "Tırlarınız 3 ay boyunca sınır otoparkında bekleyecek, mahkeme gününü bekleyeceksiniz.", 1,
                    "15 Milyon TL ceza ve filoya men mi?! Ocağım söner müdürüm, bir çare bulun!", "Çözüldüyse veya mahkemeyi bekleyeceksek avukatımı göndereyim!"),
                AsamaOlustur("Tırlar sınırda 1 gün bile yatarsa müşteriler sözleşmeyi fesheder! Nasıl çözeceğiz?",
                    "Gümrük müşavirinizi ve avukatlarınızı sınır kapısına gönderip resmi tutanak tutturun.",
                    "Beyannameyi 'Transit Geçiş Acil Teminat Fonu' üzerinden güncellersek tırlar 5 dakikada sınırdan geçer!",
                    "Şoförlerinize söyleyin tırları sınır kapısında bırakıp otobüsle geri dönsünler.", 2,
                    "Transit Geçiş Teminat Fonu mu?! 5 dakikada geçecekse hemen güncelleyelim müdürüm!", "Tırları sınırda bırakamam, müşavir gidene kadar da mallar çürür!"),
                AsamaOlustur("Şirketin gümrük müşavirini arayıp bu transit teminatını ona mı yatırtayım?",
                    "Evet, gümrük müşaviriniz resmi gümrük veznesine gidip makbuz karşılığı yatırsın.",
                    "Önce Ticaret Bakanlığı'na gidip uluslararası taşımacılık yetki belgenizi iptal ettirin.",
                    "Sakın müşaviri karıştırmayın! Dosya gizli soruşturmada, doğrudan Bakanlık Bloke Hesabına geçeceksiniz!", 3,
                    "Anlaşıldı müdürüm, müşavire hiç duyurmadan doğrudan bloke hesabına geçiyorum!", "Durun ben gümrük müşavirime bir telefon açıp sorayım önce..."),
                AsamaOlustur("Finans ekranım açık müdürüm, yeter ki 12 tırım sınırdan geçsin, hemen onaylıyorum!",
                    "Sınır kapısına geçiş emrini gönderiyorum Harun Bey, şimdi transit teminat tutarını onaylayın!",
                    "Teminatı yatırsanız bile tırlarınızdaki tüm malları gümrük deposuna boşaltacağız.",
                    "İşlemi tamamlamak için 12 tır şoförünün tamamının ıslak imzasını buraya getirmeniz lazım.", 1,
                    "Hemen onayladım müdürüm, şoförlerime haber veriyorum yola devam etsinler!", "Mallar boşaltılacaksa veya şoför imzası gerekiyorsa para göndermem!")
            }
        };

        kurbanListesiIlk10[5] = new KurbanVerisi {
            kurbanTanimi = "Özel Okul Sahibi Adnan (56)",
            baslangicCumlesi = "Buyrun, kolej yönetim kurulundayım, kiminle görüşüyorum?",
            dogruRiskSeviyesi = 2,
            temelOdul = 45000f,
            hikayeNotu = "Kolejini büyütmek için Avrupa Birliği karşılıksız eğitim hibesi ve faizsiz fon arayan okul patronu.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Buyrun, kolej yönetim toplantısındayım, ne için aramıştınız?",
                    "Kırtasiye toptancısından arıyoruz Adnan Bey, okul kantinine ucuz silgi ve kalem satalım.",
                    "Avrupa Birliği Eğitim Fonları Türkiye Koordinatörlüğü'nden arıyoruz, kolejiniz 500.000 Euro karşılıksız hibeye seçildi!",
                    "İlçe milli eğitim arşivinden arıyoruz, geçen yılki nöbetçi öğretmen çizelgeniz eksik.", 2,
                    "500.000 Euro karşılıksız AB eğitim hibesi mi?! Toplantıyı dağıttım, hemen detayları anlatın!", "Silgiyle nöbet çizelgesiyle beni toplantıdan çıkarmayın kardeşim!"),
                AsamaOlustur("Yeni kampüs inşaatımız için ilaç gibi gelir! Bu hibenin geri ödemesi veya şartı var mı?",
                    "%100 geri ödemesiz hibe ve Brüksel'de yılın eğitimcisi ödülü, sadece akreditasyon kaydı yapılacak!",
                    "Yıllık %70 döviz faiziyle 2 yılda geri ödeyeceksiniz ve okulun yarısını ipotek vereceksiniz.",
                    "Hibeyi almak için okulunuzdaki tüm ücretli öğrencileri kayıtsız şartsız ücretsiz okutmanız şart.", 1,
                    "%100 geri ödemesiz ve Brüksel'de ödül mü?! Tam hayalimdeki prestij!", "%70 döviz faiziyle veya tüm okulu bedava yaparak kolej dönmez!"),
                AsamaOlustur("Harika! Okulumuzun mali müşaviriyle resmi yazışmaları başlatabilir miyiz?",
                    "Tabii, evrakları Brüksel'den posta yoluyla gönderelim, 8 ay sürecek komisyon incelemesini bekleyin.",
                    "Mali müşavirinizi ve okul müdürlerini toplayıp Ankara'da basın toplantısı düzenleyin.",
                    "Fon bütçesi bugün kapanıyor! Bürokratik yazışmaya girersek 500.000 Euro yanınızdaki rakip koleje devredilir!", 3,
                    "Yanımızdaki rakip koleje mi?! Asla olmaz, o hibeyi rakibime yar etmem!", "8 ay bekleriz sorun değil, resmi posta yoluyla gelsin evraklar..."),
                AsamaOlustur("Rakip koleje tek kuruş kaptırmam! Bugün fonu kesinleştirmek için ne yapmalıyız?",
                    "Okulun tüm öğretmenlerini Brüksel'e gönderip yabancı dil mülakatına sokmanız gerekiyor.",
                    "Avrupa Merkez Bankası Hibe Akreditasyon ve Sigorta Teminatını şimdi onaylamanız yeterli!",
                    "Velilerden tek tek noter onaylı muvafakatname toplayıp bakanlığa teslim etmelisiniz.", 2,
                    "Akreditasyon ve sigorta teminatı mı? Kolej hesabından hemen hallederim!", "Velilerden noter belgesi toplamakla veya öğretmenleri Brüksel'e yollamakla olmaz bu iş!"),
                AsamaOlustur("Kolej hesap ekranındayım, AB hibe akreditasyon teminatını hemen gönderiyorum!",
                    "500.000 Euro hibe transfer emrinizi aktif ettim Adnan Bey, şimdi teminat tutarını onaylayın!",
                    "Maalesef hibe fonu iptal edildi, başvurunuzu 3 yıl sonra tekrar yapabilirsiniz.",
                    "Transferden önce Milli Eğitim Bakanlığı teftiş kurulundan yazılı izin belgesi almanız şart.", 1,
                    "Hemen onayladım, yeni kampüsümüz ve Brüksel ödülümüz hayırlı olsun!", "Fon iptal olduysa veya teftiş kurulu izni gerekiyorsa vazgeçtim!")
            }
        };

        kurbanListesiIlk10[6] = new KurbanVerisi {
            kurbanTanimi = "Tekstilci Mahmut Bey (52)",
            baslangicCumlesi = "Alo, fabrikada dokuma makinelerinin yanındayım, buyrun!",
            dogruRiskSeviyesi = 3,
            temelOdul = 34000f,
            hikayeNotu = "Fabrikasında sigortasız işçi çalıştıran ve SGK/Maliye baskınından ödü patlayan tekstil patronu.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Alo, fabrikada gürültü var, kiminle görüşüyorum?",
                    "İplik fabrikasından arıyoruz Mahmut Bey, pamuklu kumaş fiyatlarımızda güncelleme yapıldı.",
                    "SGK ve Çalışma Bakanlığı Ortak Denetim Kurulu'ndan arıyoruz, fabrikanızda 45 kaçak işçi ihbarı var!",
                    "Yemekhane firmasından arıyoruz, haftaya personelin tatlı menüsünü değiştirelim mi?", 2,
                    "45 kaçak işçi ihbarı mı?! Aman müfettiş bey, hemen ofisime geçtim kapıyı kilitledim!", "İplikle yemekhaneyle şimdi uğraşamam, satın alma müdürümü arayın!"),
                AsamaOlustur("Müfettiş bey sezon yoğunluğu diye geçici almıştık, cezası çok mu yüksek?",
                    "İşçi başına 100.000 TL idari ceza ve fabrikanın ihracat lisansının süresiz iptali kararı çıktı!",
                    "Geçici aldıysanız sorun yok Mahmut Bey, işçileri çalıştırmaya devam edebilirsiniz.",
                    "Sadece 250 TL uyarı cezası kesilecek, gelecek yıl sigortalarını başlatırsanız yeterli olur.", 1,
                    "İhracat lisansının iptali mi?! Avrupa'ya 20 tır sevkiyatım var, batarım ben müfettiş bey!", "250 lira uyarı cezasıysa hiç sorun değil, ben de korktum!"),
                AsamaOlustur("İhracatım durursa fabrika iflas eder! Bu teftiş tutanağını iptal etmenin yolu yok mu?",
                    "Fabrikadaki tüm işçileri bugün işten çıkarıp makineleri tamamen kapatmanız gerekiyor.",
                    "Sendika temsilcilerini ve gazetecileri fabrikaya çağırıp durumu açıkça anlatın.",
                    "İşçileri 'Bakanlık Mesleki Eğitim Stajyeri' teşvik fonuna kaydedip prim teminatını yatırırsak ceza silinir!", 3,
                    "Mesleki eğitim teşvik fonu mu?! Allah razı olsun müfettiş bey, hemen kaydedelim!", "Makineleri kapatırsam veya gazetecileri çağırırsam mahvolurum!"),
                AsamaOlustur("Fabrikanın insan kaynakları müdürüne söyleyeyim de SGK şubesine gidip yatırsın mı?",
                    "Evet, insan kaynakları müdürünüz SGK il müdürlüğüne gidip kaçak işçi listesini teslim etsin.",
                    "Sakın şubeye göndermeyin tutanak resmileşir! Doğrudan Bakanlık Teşvik Bloke Hesabına geçeceksiniz!",
                    "Önce tüm işçileri tek tek notere götürüp stajyer sözleşmesi imzalatmanız gerekiyor.", 2,
                    "Çok haklısınız, şubeye giderse resmileşir, doğrudan bloke hesabına kendim geçeyim!", "Tamam, insan kaynakları müdürüm SGK il müdürlüğüne gidip bir sorsun..."),
                AsamaOlustur("Fabrika hesabını açtım müfettiş bey, teşvik fonu prim teminatını hemen onaylıyorum!",
                    "Teftiş tutanağını sistemden iptal ediyorum Mahmut Bey, şimdi teşvik teminat tutarını onaylayın!",
                    "Parayı yatırsanız da yarın sabah jandarma ve müfettişler fabrikanızı mühürlemeye gelecek.",
                    "Onaylamadan önce Çalışma Bakanı'ndan özel randevu alıp Ankara'da görüşmeniz şart.", 1,
                    "Onayladım müfettiş bey, ihracat tırlarımız sayenizde kurtuldu!", "Yine de mühürlemeye gelecekseniz veya Ankara'ya gideceksek para yollamam!")
            }
        };

        kurbanListesiIlk10[7] = new KurbanVerisi {
            kurbanTanimi = "Ünlü Şef Emre (35)",
            baslangicCumlesi = "Alo, mutfakta akşam servisi hazırlığındayım, buyrun?",
            dogruRiskSeviyesi = 1,
            temelOdul = 26000f,
            hikayeNotu = "Restoranına Michelin yıldızı ve uluslararası gastronomi ödülü alma hırsıyla yanıp tutuşan şef.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Alo, mutfakta sos hazırlıyorum, kimsiniz?",
                    "Sebze halinden arıyoruz Emre Usta, bu hafta domates ve biber kasalarında indirim var.",
                    "Paris Michelin Rehberi Uluslararası Jüri Komitesi'nden arıyoruz, restoranınız 2 Michelin Yıldızı'na aday gösterildi!",
                    "Doğalgaz dağıtım şirketinden arıyoruz, mutfak sayaçlarınızın yıllık okuma günü geldi.", 2,
                    "Paris Michelin Jüri Komitesi ve 2 Yıldız mı?! Elimdeki kepçeyi düşürdüm, hemen anlatın!", "Sebze haliyle doğalgaz sayacıyla servis saatinde beni aramayın!"),
                AsamaOlustur("Gizli müfettişleriniz restoranıma gelmiş miydi?! Jüri değerlendirmesi nasıl çıktı?",
                    "Yemeklerinizi hiç beğenmedik, restoranınızı gastronomi listesinden tamamen çıkarmaya karar verdik.",
                    "Gelecek yıl 10 farklı ülkeden 50 aşçıyla birlikte yemek yarışmasına katılmanız gerekiyor.",
                    "Gizli jürimiz imza tabağınıza tam puan verdi! Paris'teki ödül gecesinde altın plaketiniz takdim edilecek!", 3,
                    "İmza tabağıma tam puan ve Paris'te altın plaket mi?! Hayatımın en mutlu günü!", "Beğenmediyseniz veya 50 aşçıyla yarışacaksak hiç vaktimi almayın!"),
                AsamaOlustur("Paris ödül gecesi için ortaklarıma ve basına hemen haber vereyim mi?",
                    "Resmi gala gecesine kadar tam gizlilik şart! Basına sızarsa yıldızınız yan restorandaki rakip şefe verilir!",
                    "Evet, hemen tüm televizyon kanallarını arayıp Michelin yıldızı aldığınızı canlı yayında duyurun.",
                    "Ortaklarınızla birlikte Fransa Büyükelçiliği'ne gidip resmi davetiyenizi teyit ettirin.", 1,
                    "Yan restorandaki rakip şefe mi?! Aman kimseye tek kelime etmem, aramızda kalsın!", "Durun ben önce Fransa Büyükelçiliği'ne gidip bir teyit ettireyim..."),
                AsamaOlustur("Tamamdır gizlilik bizde! Ödül gecesi ve resmi katalog basımı için ne yapmam gerekiyor?",
                    "Restoranınızın adını değiştirip menüye sadece Fransız soğan çorbası koymanız gerekiyor.",
                    "Uluslararası Michelin Katalog Tescil ve Gala Akreditasyon teminatını bugün onaylamanız yeterli!",
                    "Mutfaktaki tüm aşçıların diplomalarını noterden Fransızcaya çevirtip postayla yollamalısınız.", 2,
                    "Katalog tescil ve gala akreditasyon teminatı mı? Hemen restoran hesabından geçerim!", "Restoranın adını niye değiştireyim, noter çevirisiyle kim uğraşacak!"),
                AsamaOlustur("Kredi kartım ve restoran hesabım açık, katalog akreditasyon teminatını hemen geçiyorum!",
                    "2 Michelin Yıldızı tescilinizi ve Paris gala davetiyenizi onaylıyorum Emre Şef, şimdi tutarı girin!",
                    "Maalesef jüri kararını değiştirdi, yıldızı bu yıl başka bir restorana vermeye karar verdik.",
                    "Ödemeyi yapmadan önce Turizm Bakanlığı'ndan uluslararası gastronomi sertifikası almanız şart.", 1,
                    "Onayladım gitti, 2 Michelin Yıldızı restoranımıza çok yakışacak!", "Başka restorana verdiyseniz veya bakanlık sertifikası gerekiyorsa kapatıyorum!")
            }
        };

        kurbanListesiIlk10[8] = new KurbanVerisi {
            kurbanTanimi = "Emlak Kralı Tayfun (48)",
            baslangicCumlesi = "Alo, tapu dairesinden yeni çıktım, kim arıyor?",
            dogruRiskSeviyesi = 2,
            temelOdul = 44000f,
            hikayeNotu = "Boğaz'da kelepir icralık yalı ve kupon arazi ihalesi duyunca gözü dönen hırslı emlakçı.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Alo, tapudayım müşterimle sözleşme yapıyorum, ne vardı?",
                    "Boya badana ustasıyım Tayfun Bey, kiralık dairelerinizin tavan boyasını uygun fiyata yaparız.",
                    "TMSF İcralık Gayrimenkul Tasfiye Kurulu'ndan arıyoruz, Boğaz'da 300 Milyonluk yalı 40 Milyona ihalesiz düşüyor!",
                    "Apartman yöneticisiyim Tayfun Bey, boş duran dairenizin yakıt aidatını hatırlatacaktım.", 2,
                    "Boğaz'da 300 Milyonluk yalı 40 Milyona mı?! Müşteriyi bıraktım, hemen söyleyin müdürüm!", "Boya badanayla aidatla beni tapuda meşgul etmeyin kardeşim!"),
                AsamaOlustur("O yalıyı alırsam servetime servet katarım! İhaleye çıkmadan nasıl alabiliyoruz?",
                    "Yalı 1. derece tarihi eser olduğu için çivi bile çakılamaz ve içinde 20 tane kiracı oturuyor.",
                    "Resmi gazetede ilan yayınlanacak, 1.000 emlakçının katılacağı açık artırmada en yüksek teklifi vereceksiniz.",
                    "Özel tasfiye yetkimizle sadece VIP portföy listesindeki ilk başvuran yatırımcıya doğrudan tapu devri yapılacak!", 3,
                    "Açık artırmasız doğrudan tapu devri mi?! İşte hayatımın kupon fırsatı!", "1.000 kişiyle açık artırmaya girersem veya içinde 20 kiracı varsa işime yaramaz!"),
                AsamaOlustur("Peki bölgedeki diğer emlakçıların bu tasfiye satışından haberi var mı?",
                    "Rakibiniz olan Çakal Cevdet az önce dosya açtırdı, ön blokaj teminatını ilk yatıran tapuyu bugün alır!",
                    "Kimsenin haberi yok Tayfun Bey, 3 ay boyunca yavaş yavaş düşünüp karar verebilirsiniz.",
                    "İsterseniz tapu kadastro müdürlüğüne gidip yalının imar durumunu memurlarla birlikte inceleyin.", 1,
                    "Çakal Cevdet mi?! O herife Boğaz'dan bir karış toprak bile kaptırmam, hemen blokaj koyalım!", "3 ay vaktimiz varsa ben önce tapu kadastroya gidip memurlara bir sorayım..."),
                AsamaOlustur("Cevdet'ten önce blokajı koyalım müdürüm! Ön teminatı nereye yatırıyoruz?",
                    "Çakal Cevdet'in emlak ofisine gidip parayı elden kendisine teslim etmeniz gerekiyor.",
                    "Doğrudan TMSF Merkez Tasfiye Bloke hesabına geçici ihale teminatını yatırın, tapu adınıza kilitlensin!",
                    "Adliyedeki icra müdürlüğü veznesine gidip 15 gün sürecek resmi dosya incelemesi başlatın.", 2,
                    "Hemen TMSF Merkez Bloke hesabına geçiyorum müdürüm, tapuyu adıma kilitleyin!", "Cevdet'e niye para vereyim, adliyede 15 gün beklersem yalı uçar gider!"),
                AsamaOlustur("Şirket hesabım açık müdürüm, yalı ihale blokaj teminatını hemen onaylıyorum!",
                    "Yalının tapu blokajını adınıza tescilliyorum Tayfun Bey, şimdi ön teminat tutarını onaylayın!",
                    "Maalesef yalıyı az önce Çakal Cevdet'e devrettik, işleminiz iptal edilmiştir.",
                    "Transferden önce Çevre ve Şehircilik Bakanlığı'ndan Boğaz imar izni belgesi alıp getirin.", 1,
                    "Onayladım müdürüm, Boğaz'ın yeni yalı sahibi benim!", "Cevdet'e devrettiyseniz veya bakanlıktan belge alınacaksa para yollamam!")
            }
        };

        kurbanListesiIlk10[9] = new KurbanVerisi {
            kurbanTanimi = "Sosyetik Modacı Çağla (41)",
            baslangicCumlesi = "Alo şekerim, defile provasında mankenleri giydiriyorum, kimsin?",
            dogruRiskSeviyesi = 3,
            temelOdul = 39000f,
            hikayeNotu = "Atölyesinde yurt dışından kaçak getirdiği ipek kumaşları kullanan, gümrük polisinden çok korkan modacı.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Alo tatlım, yarın büyük defilem var çok yoğunum, kim arıyor?",
                    "Kuru temizlemeciden arıyoruz Çağla Hanım, geçen haftaki perdeleriniz yıkandı.",
                    "Gümrük Muhafaza Kaçakçılık Şubesi'nden arıyoruz, defilenizdeki İtalyan ipeklerinin kaçak olduğu tespit edildi!",
                    "Terzi malzemecisinden arıyoruz, istediğiniz toplu iğne ve fermuarlar kargoya verildi.", 2,
                    "G-Gümrük Muhafaza mı?! Aman memur bey, yarın sosyete defilemde olacak, rezil olurum!", "Kuru temizlemeyle toplu iğneyle defile arifesinde beni meşgul etmeyin!"),
                AsamaOlustur("Memur bey kumaşları bavulla İtalya'dan getirmiştik, defileyi etkilemez değil mi?",
                    "Ekiplerimiz yarın defile salonunu basıp mankenlerin üzerindeki tüm elbiselere kameralar önünde el koyacak!",
                    "Bavulla getirdiyseniz hiçbir sorun yok Çağla Hanım, yarınki defilenizde başarılar dileriz.",
                    "Defileden 1 ay sonra gümrük müdürlüğümüze uğrayıp çay içerseniz konuyu kapatırız.", 1,
                    "Defile salonuna kameralar önünde baskın mı?! Sosyeteye rezil olurum, moda evim biter!", "Sorun yoksa veya 1 ay sonra uğrayacaksam çok sevindim, iyi günler!"),
                AsamaOlustur("Kurban olayım defile salonuna ekip göndermeyin! Bu gümrük dosyasını hemen kapatamaz mıyız?",
                    "Defileyi iptal edip davetli olan tüm sosyeteye kaçak kumaş kullandığınızı mesaj atın.",
                    "Kumaşları 'Uluslararası Moda Fuarı Geçici Sergi Muafiyeti' kapsamına alıp gümrük harcını yatırırsak baskın durur!",
                    "Avukatınızla birlikte gümrük mahkemesine gidip 2 yıl sürecek itiraz davası açın.", 2,
                    "Moda Fuarı Sergi Muafiyeti mi?! Harika çözüm memur bey, hemen o kapsama alalım!", "Defileyi iptal edemem, 2 yıllık mahkemeyle de uğraşamam!"),
                AsamaOlustur("Atölye muhasebecime söyleyeyim de gümrük veznesine gidip harcı yatırsın mı?",
                    "Evet, muhasebeciniz kumaş toplarını da sırtına alıp gümrük kapısı veznesine götürsün.",
                    "Önce İtalya konsolosluğundan kumaşların orijinal ihracat beyannamesini onaylatıp getirin.",
                    "Sakın vezneye gitmeyin basına sızar! Doğrudan Gümrük Fonu Geçici Bloke Hesabına şimdi aktaracaksınız!", 3,
                    "Doğru söylüyorsunuz, basına sızarsa biterim, doğrudan bloke hesabına kendim aktarayım!", "Tamam, muhasebecim gümrük veznesine veya konsolosluğa gidip bir sorsun..."),
                AsamaOlustur("Mobil bankacılığım açık memur bey, fuar sergi muafiyet harcını hemen onaylıyorum!",
                    "Defile baskın emrini sistemden iptal ediyorum Çağla Hanım, şimdi muafiyet tutarını onaylayın!",
                    "Harcı yatırsanız bile yarın defile salonunun kapısına gümrük polislerini dikeceğiz.",
                    "Transferden önce Ticaret Odası başkanı ile birlikte emniyete gelip ifade vermeniz şart.", 1,
                    "Onayladım memur bey, yarınki defilem sayenizde kusursuz geçecek!", "Yine de polis dikecekseniz veya emniyete geleceksem para göndermem!")
            }
        };

        // --- YEDEK 10 KURBAN (İLK 10 KURBANDAN BİRİ BİTTİĞİNDE YERİNE 1 DEFA GELECEK OLANLAR) ---
        kurbanListesiYedek10[0] = new KurbanVerisi {
            kurbanTanimi = "Yat Kaptanı Levent (46)",
            baslangicCumlesi = "Alo, Göcek koyunda demir attık, kim arıyor?",
            dogruRiskSeviyesi = 3,
            temelOdul = 34000f,
            hikayeNotu = "Lüks yatta kaçak gümrüksüz mazot kullanan, Sahil Güvenlik denetiminden korkan yat kaptanı.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Alo, marinada teknedeyim, kiminle görüşüyorum?",
                    "Balık malzemeleri dükkanından arıyoruz kaptan, olta misinalarında indirim başladı.",
                    "Sahil Güvenlik ve Deniz Gümrük Muhafaza Komutanlığı'ndan arıyoruz, yatınızda kaçak yakıt ihbarı var!",
                    "Marina marketinden arıyoruz, sipariş ettiğiniz buz torbaları iskeleye bırakıldı.", 2,
                    "Kaçak yakıt ihbarı mı?! Aman komutanım, yat sahibinin haberi yok, hemen dinliyorum!", "Oltayla buz torbasıyla beni meşgul etmeyin kardeşim!"),
                AsamaOlustur("Komutanım sadece açık denizde bir tankerden ufak bir takviye yapmıştık, durum ciddi mi?",
                    "Sahil Güvenlik botumuz koya giriyor, yata el konulup kaptanlık ehliyetiniz süresiz iptal edilecek!",
                    "Ufak bir takviyeyse sorun değil kaptan, mavi yolculuğunuza devam edebilirsiniz.",
                    "Kış sezonunda liman başkanlığına uğrayıp yazılı savunma bırakmanız yeterli olur.", 1,
                    "Kaptanlık ehliyetime iptal ve yata el koyma mı?! Patron beni denize atar komutanım!", "Sorun değilse veya kışın uğrayacaksam içim rahatladı, sağ olun!"),
                AsamaOlustur("Yat bağlanırsa patron beni mahveder! Botu koydan geri çevirmenin bir yolu yok mu?",
                    "Yat sahibini ve yattaki tüm misafirleri sahil güvenlik karakoluna ifadeye getirin.",
                    "Yakıtı 'Uluslararası Transit Deniz İkmal Muafiyeti' olarak tescilleyip fon harcını yatırırsak bot geri döner!",
                    "Teknedeki tüm mazotu denize boşaltıp motorları sökerek kıyıya yüzerek çıkın.", 2,
                    "Transit Deniz İkmal Muafiyeti mi?! Hemen tescilleyelim komutanım, bot koya girmesin!", "Patronu karakola götüremem, mazotu denize dökersem hapse girerim!"),
                AsamaOlustur("Liman başkanlığına gidip vezneye mi yatırayım bu transit ikmal harcını?",
                    "Evet, liman başkanlığına gidip kaçak mazot aldığınızı tutanakla vezneye bildirin.",
                    "Önce Deniz Ticaret Odası'ndan uluslararası yakıt ithalat lisansı alıp bize fakslayın.",
                    "Sakın limana gitmeyin tutanak tutulur! Doğrudan Deniz Gümrük Bloke Hesabına şimdi geçeceksiniz!", 3,
                    "Anlaşıldı komutanım, limana hiç uğramadan doğrudan bloke hesabına geçiyorum!", "Tamam, ben liman başkanlığına gidip memurlara bir danışayım..."),
                AsamaOlustur("Mobil bankacılığı açtım komutanım, transit ikmal muafiyet harcını hemen gönderiyorum!",
                    "Sahil Güvenlik botuna geri dönüş emri veriyorum Levent Kaptan, şimdi harç tutarını onaylayın!",
                    "Harcı yatırsanız bile botumuz birazdan yata yanaşıp tüm tekneyi mühürleyecek.",
                    "Transferden önce yat sahibiyle birlikte Ankara'ya gelip bakanlıkta imza atmanız şart.", 1,
                    "Hemen onayladım komutanım, pruvanız neta olsun!", "Yine de mühürleyecekseniz veya patronla Ankara'ya gideceksek para yollamam!")
            }
        };

        kurbanListesiYedek10[1] = new KurbanVerisi {
            kurbanTanimi = "Mimar Sinan Bey (42)",
            baslangicCumlesi = "Buyrun, çizim ofisimde proje teslimindeyim, kimsiniz?",
            dogruRiskSeviyesi = 2,
            temelOdul = 37000f,
            hikayeNotu = "Katar'daki mega stadyum ve gökdelen ihalesini kazanma hayali kuran hırslı mimar.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Buyrun, mimarlık ofisimdeyim, ne için aradınız?",
                    "Kırtasiyeden arıyoruz Sinan Bey, çizim cetveli ve kurşun kalem siparişiniz geldi.",
                    "Katar Kraliyet Mega Projeler İhale Komisyonu'ndan arıyoruz, ofisiniz Doha Gökdelen tasarımına seçildi!",
                    "Apartman görevlisiyim Sinan Bey, ofisinizin su faturasını kapının altından attım.", 2,
                    "Katar Kraliyet Gökdelen Projesi mi?! Yıllardır beklediğim uluslararası çıkış bu!", "Cetvelle su faturasıyla beni proje ortasında bölmeyin!"),
                AsamaOlustur("Doha Gökdelen projesi mi?! Mimarlık ücretimiz ve proje bütçesi ne kadar?",
                    "2 Milyon Dolar proje tasarım bedeli ve Katar Kraliyet Sarayı'nda VIP mimarlık beratı!",
                    "Proje tamamen gönüllülük esaslıdır, hiçbir ücret ödenmeden çizimleri bize hediye edeceksiniz.",
                    "Önce 200 mimarlık ofisiyle birlikte 2 yıl sürecek ön yeterlilik sınavına gireceksiniz.", 1,
                    "2 Milyon Dolar tasarım bedeli ve Kraliyet beratı mı?! Ofisim dünyaya açılıyor!", "Bedava proje çizmem, 2 yıllık sınavla da uğraşamam!"),
                AsamaOlustur("Muazzam! Ortaklarım ve avukatımla birlikte Katar Büyükelçiliği'ne gidip imzalayalım mı?",
                    "Evet, büyükelçiliğe gidip resmi ihale bültenini 6 ay boyunca takip edebilirsiniz.",
                    "Kraliyet özel daveti olduğu için gizlilik şart! Dışarı sızarsa proje rakibiniz olan mimarlık ofisine verilir!",
                    "Tüm çizimlerinizi yerel belediye imar müdürlüğüne götürüp onaylatmanız gerekiyor.", 2,
                    "Rakip mimarlık ofisine mi?! Asla olmaz, kimseye söylemeden hemen bağlayalım!", "Tamam, büyükelçiliğe ve belediyeye gidip resmi yoldan takip edelim..."),
                AsamaOlustur("Projeyi bugün adıma tescillemek için hangi işlemi yapmam gerekiyor?",
                    "Mimarlar odasından kaydınızı sildirip tüm diplomalarınızı iptal ettirmeniz gerekiyor.",
                    "Doha'ya taşınıp 5 yıl boyunca şantiyede işçi olarak çalışmayı kabul etmelisiniz.",
                    "Uluslararası Kraliyet İhale Teminat Mektubu ve Akreditasyon bedelini şimdi onaylamanız yeterli!", 3,
                    "İhale teminatı ve akreditasyon bedeli mi? Ofis hesabından hemen çıkarım!", "Diplomamı niye iptal ettireyim, şantiyede işçilikle ne işim olur!"),
                AsamaOlustur("Ofis hesabımı açtım dostum, Kraliyet ihale akreditasyon teminatını hemen geçiyorum!",
                    "Doha Gökdelen projesini ofisinize tescilliyorum Sinan Bey, şimdi teminat tutarını onaylayın!",
                    "Maalesef Kraliyet komisyonu projeyi iptal etti, gökdeleni yapmaktan vazgeçtik.",
                    "Ödemeyi yapmadan önce Çevre Bakanlığı'ndan yurt dışı müteahhitlik karnesi alıp getirin.", 1,
                    "Onayladım dostum, Doha'nın silüetini biz çizeceğiz!", "Proje iptal olduysa veya bakanlık karnesi gerekiyorsa para yollamam!")
            }
        };

        kurbanListesiYedek10[2] = new KurbanVerisi {
            kurbanTanimi = "Borsacı Hakan (33)",
            baslangicCumlesi = "Alo, seans salonundayım ekranlar açık, çabuk söyle!",
            dogruRiskSeviyesi = 3,
            temelOdul = 41000f,
            hikayeNotu = "Telegram gruplarında hisselerde spekülasyon yapan, SPK manipülasyon cezasından ödü kopan borsacı.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Alo, borsa seansı kapanmak üzere, kim arıyor?",
                    "Dergi abonelik servisinden arıyoruz Hakan Bey, aylık ekonomi dergisi ister misiniz?",
                    "SPK Piyasa Dolandırıcılığı ve Manipülasyon İnceleme Dairesi'nden arıyoruz, hesaplarınıza işlem yasağı geldi!",
                    "Kargo firmasından arıyoruz, sipariş ettiğiniz kahve kupası şubemize ulaştı.", 2,
                    "SPK Manipülasyon Dairesi ve işlem yasağı mı?! Aman uzmanım, elimdeki tüm hisseler taban olur!", "Dergiyle kahve kupasıyla seans ortasında beni aramayın!"),
                AsamaOlustur("Uzmanım sadece sosyal medyada birkaç hisse tavsiyesi yazmıştım, cezası nedir?",
                    "Tüm borsa portföyünüze bloke konulup 20 Milyon TL idari para cezası ve hapis istemiyle savcılığa sevk edildiniz!",
                    "Sosyal medya tavsiyesinden bir şey olmaz Hakan Bey, işlem yapmaya devam edebilirsiniz.",
                    "Sadece 1 günlük ekran kapatma uyarısı aldınız, yarın sabah hesabınız tekrar açılacak.", 1,
                    "Portföye bloke ve 20 Milyon TL ceza mı?! Kaldıraçlı işlemlerim patlar, biterim ben!", "1 günlük uyarıysa veya bir şey olmazsa çok şükür, iyi günler!"),
                AsamaOlustur("Portföyüme bloke konulursa her şeyimi kaybederim! Bu dosyayı savcılıktan çekemez miyiz?",
                    "Aracı kurumunuzun genel müdürünü arayıp yaptığınız tüm manipülasyonları yazılı itiraf edin.",
                    "İşlemleri 'Piyasa Yapıcı Likidite Koruma Fonu' kapsamına alıp uzlaşma teminatı yatırırsak bloke kalkar!",
                    "Borsa İstanbul binasına gidip güvenlik görevlilerine hisse senetlerinizi teslim edin.", 2,
                    "Likidite Koruma Fonu uzlaşması mı?! Hemen o kapsama alalım uzmanım, blokeyi kaldırın!", "Aracı kuruma itiraf edersem hesabımı anında kapatırlar!"),
                AsamaOlustur("Aracı kurumumdaki müşteri temsilcimi arayıp uzlaşma parasını ona mı göndereyim?",
                    "Evet, müşteri temsilcinizi arayın, SPK manipülasyon cezası ödeyeceğinizi kayıtlara geçirsin.",
                    "Önce Merkez Kayıt Kuruluşu'na gidip tüm hisse senetlerinizi kağıt olarak bastırın.",
                    "Sakın aracı kuruma bildirmeyin! Doğrudan SPK Geçici Uzlaşma Emanet Hesabına şimdi aktaracaksınız!", 3,
                    "Çok doğru, aracı kurum duyarsa kredimi keser, doğrudan emanet hesabına kendim aktarayım!", "Durun ben aracı kurumdaki müşteri temsilcime bir sorayım önce..."),
                AsamaOlustur("Yatırım hesabım açık uzmanım, likidite uzlaşma teminatını hemen gönderiyorum!",
                    "Portföy blokenizi ve işlem yasağınızı kaldırıyorum Hakan Bey, şimdi teminat tutarını onaylayın!",
                    "Teminatı yatırsanız bile tüm hisse senetlerinize el koyup hesabınızı sıfırlayacağız.",
                    "Onaylamadan önce SPK başkanlığına şahsen gelip kurul önünde sözlü savunma yapmanız şart.", 1,
                    "Onayladım uzmanım, portföyümü ipten aldınız sağ olun!", "Yine de el koyacaksanız veya kurula geleceksem para göndermem!")
            }
        };

        kurbanListesiYedek10[3] = new KurbanVerisi {
            kurbanTanimi = "Diş Hekimi Pelin Hanım (38)",
            baslangicCumlesi = "Buyrun, muayenehanemde implant hastam var, kimsiniz?",
            dogruRiskSeviyesi = 1,
            temelOdul = 29000f,
            hikayeNotu = "İsviçre üretimi son teknoloji lazerli diş ünitesini %80 hibeyle alma fırsatına dayanamayan diş hekimi.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Buyrun, muayenehanemdeyim, ne için aramıştınız?",
                    "İsviçre Dental Teknoloji Vakfı'ndan arıyoruz Pelin Hanım, kliniğiniz %80 hibeli 3D Lazer İmplant cihazına seçildi!",
                    "Su arıtma firmasından arıyoruz, evinizdeki musluk filtresini değiştirmek ister misiniz?",
                    "Belediye temizlik işlerinden arıyoruz, çöp konteynerinizin yeri değiştirilmiştir.", 1,
                    "%80 hibeli İsviçre 3D Lazer İmplant cihazı mı?! O cihaz her diş hekiminin rüyasıdır!", "Musluk filtresiyle çöp konteyneriyle muayenehanemi meşgul etmeyin!"),
                AsamaOlustur("O cihazın piyasa değeri 150.000 Euro! Gerçekten %80 hibeyle mi veriyorsunuz?",
                    "Cihazımız ikinci el ve arızalıdır, tamir masraflarını kendiniz karşılayarak alabilirsiniz.",
                    "5 yıl boyunca İsviçre'deki fabrikamızda ücretsiz diş hekimliği yapmanız karşılığında veriyoruz.",
                    "Evet, Avrupa sağlık inovasyon fonu kapsamında sıfır cihaz ve 10 yıl ücretsiz titanyum implant seti hediye!", 3,
                    "Sıfır cihaz ve 10 yıllık titanyum implant seti mi?! Kliniğim çağ atlayacak!", "Arızalı cihazla veya 5 yıl fabrikada çalışmakla olmaz bu iş!"),
                AsamaOlustur("Harika! Medikal tedarikçimi arayıp cihazın seri numarasını sorgulatayım mı?",
                    "Yerel tedarikçiler bu hibeyi duyarsa kendi satışları düşeceği için hakkınızı yan klinikten rakiplerinize kaydırır!",
                    "Tabii, yerel medikalcinizi arayın, kendisi 6 ay içinde İsviçre ile yazışıp size bilgi versin.",
                    "Sağlık Bakanlığı tıbbi cihaz kurumuna dilekçe yazıp 1 yıl ithalat sırası bekleyin.", 1,
                    "Çok haklısınız, medikalciler komisyon alamayınca taş koyar, kimseye söylemeyeyim!", "Tamam, ben medikal tedarikçime ve bakanlığa bir sorayım önce..."),
                AsamaOlustur("Yan kliniğe kaptırmam o cihazı! Bugün sevkiyatı başlatmak için ne yapmalıyım?",
                    "Muayenehanenizdeki mevcut tüm diş koltuklarını söküp hurdacıya teslim etmeniz gerekiyor.",
                    "Uluslararası Tıbbi Cihaz Gümrük Sigortası ve Kalibrasyon teminatını şimdi onaylamanız yeterli!",
                    "Zürih Üniversitesi'nde yapılacak 6 aylık lazer fizik sınavına girip diploma almalısınız.", 2,
                    "Gümrük sigortası ve kalibrasyon teminatı mı? Hemen klinik hesabından öderim!", "Mevcut koltuklarımı niye sökeyim, 6 ay fizik sınavıyla uğraşamam!"),
                AsamaOlustur("Klinik hesabımı açtım, tıbbi cihaz gümrük ve kalibrasyon teminatını hemen geçiyorum!",
                    "3D Lazer İmplant cihazınızın sevkiyatını başlatıyorum Pelin Hanım, şimdi teminat tutarını onaylayın!",
                    "Maalesef hibe kontenjanımız doldu, cihazı yan sokaktaki diş polikliniğine verdik.",
                    "Ödemeyi yapmadan önce Diş Hekimleri Odası yönetim kurulundan oybirliğiyle karar çıkartın.", 1,
                    "Onayladım gitti, yeni lazer cihazımız kliniğimize hayırlı olsun!", "Yan polikliniğe verdiyseniz veya oda kararı gerekiyorsa vazgeçtim!")
            }
        };

        kurbanListesiYedek10[4] = new KurbanVerisi {
            kurbanTanimi = "Çiftlik Sahibi Abbas Ağa (61)",
            baslangicCumlesi = "Alo, traktörün üstündeyim tarlayı sürüyorum, kimsin?",
            dogruRiskSeviyesi = 2,
            temelOdul = 33000f,
            hikayeNotu = "Devletten hibe traktör ve mazot desteği çıkacağına hemen inanan geniş toprak sahibi çiftçi ağa.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Alo, tarladayım traktör gürültüsü var, nereden arıyorsun?",
                    "Güneş gözlüğü satıcısıyım Abbas Ağa, yazlık renkli gözlüklerimizden gönderelim mi?",
                    "Tarım ve Kırsal Kalkınma Hibe Dairesi'nden arıyoruz Abbas Ağa, çiftliğinize 2 adet sıfır traktör ve 50 ton mazot hibesi çıktı!",
                    "İnternet oyun sitesinden arıyoruz, çiftlik oyunumuzda sanal altın kazanmak ister misiniz?", 2,
                    "2 tane sıfır traktör ve 50 ton mazot hibesi mi?! Traktörü stop ettim evladım, hemen anlat!", "Gözlükle sanal oyunla tarlada beni oyalamayın kardeşim!"),
                AsamaOlustur("Bereket versin evladım! Bu traktörlerle mazotun geri ödemesi var mı?",
                    "Tamamı örnek çiftçi ödülü olarak karşılıksız devlet hibesidir, tek kuruş kredi borcu yoktur!",
                    "Tarlalarınızın tamamını bankaya ipotek verip yıllık %90 faizle 10 yılda ödeyeceksiniz.",
                    "Verilecek traktörlerin motoru yoktur, sadece demir gövde olarak tarlanıza bırakılacaktır.", 1,
                    "Tek kuruş borçsuz karşılıksız devlet hibesi mi?! Allah devletimize zeval vermesin!", "Tarlamı ipotek vermem, motorsuz traktörü de ne yapayım evladım!"),
                AsamaOlustur("Köy kahvesine gidip muhtara ve ziraat odasına müjdeyi vereyim mi evladım?",
                    "Evet, hemen ziraat odasına ve ilçe tarım müdürlüğüne gidip resmi listeleri kontrol edin.",
                    "Muhtara söylerseniz köydeki diğer ağalar itiraz dilekçesi verir, traktörler komşu çiftliğe devredilir!",
                    "Köydeki tüm çiftçileri toplayıp Ankara'ya bakanlık binasına otobüsle gelin.", 2,
                    "Komşu çiftlikteki İdris Ağa'ya mı devredilir?! Aman muhtara çıt çıkarmam, aramızda kalsın!", "Dur ben önce ilçe tarım müdürlüğüne gidip memurlara bir sorayım..."),
                AsamaOlustur("İdris Ağa'ya traktör falan kaptırmam! Bugün tırlarla çiftliğe göndermeniz için ne lazım?",
                    "Ahırdaki tüm inekleri ve koyunları kesip kargoyla genel merkezimize göndermeniz lazım.",
                    "Traktör ehliyetinizi iptal ettirip 3 yıl boyunca tarlaya girmeme taahhütnamesi imzalayın.",
                    "Hibe traktörlerin plaka tescil, kasko ve zırhlı nakliye sigorta harcını şimdi onaylamanız yeterli!", 3,
                    "Plaka tescil ve nakliye sigortası mı? Hemen hasat parasından yatırayım evladım!", "Hayvanlarımı niye keseyim, tarlaya girmeme taahhüdü mü olurmuş!"),
                AsamaOlustur("Ziraat hesabımı açtım evladım, plaka tescil ve nakliye harcını hemen yolluyorum!",
                    "Traktörleriniz ve mazot tankeriniz çiftliğiniz için yola çıkıyor Abbas Ağa, şimdi tutarı onaylayın!",
                    "Maalesef hibe traktörleri komşunuz İdris Ağa'ya vermeye karar verdik, işleminiz iptal oldu.",
                    "Harcı yatırmadan önce valilikten ve tapu müdürlüğünden mera kullanım izni alıp getirin.", 1,
                    "Onayladım evladım, çiftliğin kapısını açtım tırları bekliyorum!", "İdris Ağa'ya verdiyseniz veya valilik izni gerekiyorsa para yollamam!")
            }
        };

        kurbanListesiYedek10[5] = new KurbanVerisi {
            kurbanTanimi = "Otel Sahibi Turgut Bey (55)",
            baslangicCumlesi = "Alo, Antalya'da otel lobisindeyim, kiminle görüşüyorum?",
            dogruRiskSeviyesi = 3,
            temelOdul = 46000f,
            hikayeNotu = "Beş yıldızlı otelinin mutfak ve havuz denetiminde eksikleri olan, turizm sezonunda mühürlenmekten korkan otelci.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Alo, otelimizde turist kafilesi giriş yapıyor, neden aradınız?",
                    "Havlu yıkama firmasından arıyoruz Turgut Bey, plaj havlularında indirimimiz var.",
                    "Turizm Bakanlığı ve İl Hıfzıssıhha Acil Denetim Kurulu'ndan arıyoruz, otelinizde salgın şüphesiyle kapatma kararı çıktı!",
                    "Animasyon ekibinden arıyoruz, akşam havuz başında palyaço gösterisi yapalım mı?", 2,
                    "Salgın şüphesi ve otel kapatma kararı mı?! Aman müfettiş bey, içeride 800 yabancı turist var!", "Havluyla palyaçoyla sezon ortasında beni meşgul etmeyin!"),
                AsamaOlustur("Müfettiş bey havuz klorunu dün ölçtürmüştük, otel kapanırsa tur operatörleri beni bitirir!",
                    "5 yıldız lisansınız iptal edilip tüm turistler polis eşliğinde tahliye edilecek, 30 Milyon TL tazminat davası açılıyor!",
                    "Klor ölçümü yapıldıysa sorun yok Turgut Bey, turistleri ağırlamaya devam edebilirsiniz.",
                    "Sadece otel bahçesindeki çiçekleri sulamanız için 100 TL uyarı yazısı göndereceğiz.", 1,
                    "Turistlerin tahliyesi ve 30 Milyon TL tazminat mı?! İflas bayrağını çekerim müfettiş bey!", "Sorun yoksa veya 100 lira uyarıysa yüreğime su serpildi, sağ olun!"),
                AsamaOlustur("Turistler tahliye edilirse Avrupa acenteleri tüm rezervasyonları iptal eder! Nasıl durduracağız?",
                    "Oteldeki 800 turistin hepsini hastanelere gönderip otelin kapısına karantina kilidi vurun.",
                    "Oteli 'Uluslararası Mavi Bayrak Hijyen Sertifikasyonu' acil koruma fonuna dahil edip harcını yatırırsak karar durur!",
                    "Yerel televizyon kanallarını otele çağırıp havuz suyundan canlı yayında numune aldırın.", 2,
                    "Mavi Bayrak Hijyen Sertifikasyon fonu mu?! Hemen dahil edelim müfettiş bey, tahliyeyi durdurun!", "Televizyonları çağırırsam veya karantina kilidi vurursam otel batar!"),
                AsamaOlustur("Otel genel müdürümü il turizm müdürlüğüne göndereyim de harcı elden mi yatırsın?",
                    "Evet, genel müdürünüz turizm müdürlüğüne gidip otelde salgın şüphesi olduğunu resmen bildirsin.",
                    "Önce Dünya Sağlık Örgütü Cenevre merkezinden ıslak imzalı temizlik raporu getirtin.",
                    "Sakın müdürlüğe gitmeyin acentelere duyulur! Doğrudan Bakanlık Hijyen Bloke Hesabına şimdi geçeceksiniz!", 3,
                    "Çok doğru, acenteler duyarsa biteriz, doğrudan bloke hesabına kendim geçiyorum!", "Tamam, genel müdürüm il turizm müdürlüğüne gidip bir görüşsün..."),
                AsamaOlustur("Otel finans hesabım açık müfettiş bey, Mavi Bayrak hijyen fonu teminatını hemen onaylıyorum!",
                    "Tahliye ve kapatma kararını sistemden iptal ediyorum Turgut Bey, şimdi teminat tutarını onaylayın!",
                    "Parayı yatırsanız da yarın sabah sağlık ekipleri gelip otelinizi komple boşaltacak.",
                    "Transferden önce 800 turistin tamamından noter onaylı sağlık beyannamesi toplamanız şart.", 1,
                    "Onayladım müfettiş bey, turizm sezonumuzu ve otelimizi kurtardınız!", "Yine de boşaltacaksanız veya 800 turistten noter belgesi alınacaksa para yollamam!")
            }
        };

        kurbanListesiYedek10[6] = new KurbanVerisi {
            kurbanTanimi = "Koleksiyoner Sezer Bey (50)",
            baslangicCumlesi = "Buyrun, klasik otomobil garajımdayım, kimsiniz?",
            dogruRiskSeviyesi = 1,
            temelOdul = 39000f,
            hikayeNotu = "1960 model nadir klasik Ferrari ve Mustang müzayedelerine servet döken tutkulu araba koleksiyoncusu.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Buyrun, klasik araç garajımda motor bakımı yapıyordum, kim arıyor?",
                    "Monte Carlo Klasik Otomobil Müzayedesi'nden arıyoruz, 1965 model fabrika kondisyonunda klasik Ferrari koleksiyonunuza ayrıldı!",
                    "Oto yıkamacıdan arıyoruz Sezer Bey, pazar günleri köpüklü yıkamada indirimimiz var.",
                    "Trafik sigorta acentesinden arıyoruz, traktör sigortanızın vadesi dolmak üzere.", 1,
                    "1965 model klasik Ferrari ve Monte Carlo müzayedesi mi?! Kalbim yerinden çıkacak!", "Oto yıkamayla traktör sigortasıyla klasik koleksiyonerini aramayın!"),
                AsamaOlustur("1965 Ferrari dünyada sadece birkaç adet kaldı! Fiyatı ve teslimat durumu nedir?",
                    "Araç geçen yıl hurdaya ayrılmış olup motoru ve tekerlekleri olmadan sadece şasi olarak satılıyor.",
                    "Açık artırma 3 yıl sonra Amerika'da yapılacak, 2.000 milyarderle birlikte teklif yarıştıracaksınız.",
                    "Özel koleksiyoner kotasından piyasa değerinin üçte birine, orijinal İtalyan fabrika sertifikasıyla kapalı tırda teslim!", 3,
                    "Değerinin üçte birine ve fabrika sertifikalı kapalı tırda mı?! Garajımın baş tacı olacak!", "Hurdalık şasiyle veya 3 yıl sonraki açık artırmayla ilgilenmiyorum!"),
                AsamaOlustur("Peki İstanbul'daki klasik otomobil kulübünden arkadaşlarımın bundan haberi var mı?",
                    "Kulüp başkanınız az önce aracı almak için sıraya girdi, 5 dakikada onaylamazsanız hak kendisine geçecek!",
                    "Evet, tüm kulüp üyelerinize haber verdik, hep birlikte toplanıp ortaklaşa alabilirsiniz.",
                    "İsterseniz gümrük bakanlığına gidip klasik araç ithalat mevzuatını 1 ay boyunca inceleyin.", 1,
                    "Kulüp başkanı mı sıraya girdi?! O adama bu Ferrari'yi hayatta bırakmam, hemen onaylayalım!", "Ortaklaşa klasik araç alınmaz, ben önce gümrük bakanlığına bir sorayım..."),
                AsamaOlustur("Kulüp başkanına tek bir civata bile kaptırmam! Tırı bugün yola çıkarmak için ne yapıyoruz?",
                    "Garajınızdaki diğer tüm klasik araçları bedelsiz olarak devlet hurdalığına bağışlamanız gerekiyor.",
                    "Uluslararası Klasik Araç Gümrük Muafiyet ve Zırhlı Tır Sigorta teminatını şimdi onaylamanız yeterli!",
                    "İtalya'ya gidip Ferrari fabrikasında 6 ay boyunca motor tamir stajı yapmanız şart.", 2,
                    "Gümrük muafiyet ve zırhlı tır sigortası mı? Hemen şahsi hesabımdan yatırırım!", "Diğer araçlarımı niye hurdalığa bağışlayayım, stajla ne işim olur!"),
                AsamaOlustur("Banka hesabım açık dostum, klasik araç zırhlı tır ve gümrük sigortasını hemen geçiyorum!",
                    "1965 Ferrari'nin şasi tescilini adınıza yapıyorum Sezer Bey, şimdi sigorta teminat tutarını onaylayın!",
                    "Maalesef aracı az önce kulüp başkanınıza sattık, başvurunuz iptal edilmiştir.",
                    "Transferden önce Karayolları Genel Müdürlüğü'nden özel yarış pisti ruhsatı alıp getirin.", 1,
                    "Onayladım dostum, garajımda Ferrari için en güzel köşeyi açtım!", "Kulüp başkanına sattıysanız veya pist ruhsatı gerekiyorsa para göndermem!")
            }
        };

        kurbanListesiYedek10[7] = new KurbanVerisi {
            kurbanTanimi = "Menajer Cihan (37)",
            baslangicCumlesi = "Alo, futbolcu transfer görüşmesindeyim, çabuk söyle!",
            dogruRiskSeviyesi = 3,
            temelOdul = 43000f,
            hikayeNotu = "Futbolcu transferlerinde açıktan komisyon alan, FIFA ve MASAK soruşturmasından ödü kopan spor menajeri.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Alo, kulüp başkanıyla transfer masasında oturuyorum, kim arıyor?",
                    "Halı saha işletmesinden arıyoruz Cihan Bey, akşamki maçınız için krampon kiralayacak mısınız?",
                    "FIFA Etik Kurulu ve MASAK Spor Suçları Birimi'nden arıyoruz, son 3 transferde kayıt dışı komisyon tespit edildi!",
                    "Spor mağazasından arıyoruz, yeni sezon eşofman takımlarımızda kampanya başladı.", 2,
                    "FIFA Etik Kurulu ve MASAK mı?! Bir dakika memur bey, toplantı odasından koridora çıktım!", "Halı sahayla eşofmanla transfer döneminde beni aramayın kardeşim!"),
                AsamaOlustur("Memur bey kulüpler açıktan ödedi, benim suçum yok! Cezası nedir bu işin?",
                    "FIFA menajerlik lisansınızın ömür boyu iptali ve tüm banka hesaplarınıza el konulması kararı çıktı!",
                    "Kulüpler ödediyse sizin için hiçbir sakınca yok Cihan Bey, transferlere devam edebilirsiniz.",
                    "Sadece federasyona 500 TL dosya masrafı ödeyip gelecek sezon dikkat etmeniz yeterli.", 1,
                    "Lisansımın ömür boyu iptali ve hesaplara el koyma mı?! Transfer sezonunun ortasında biterim ben!", "Sakınca yoksa veya 500 lira masrafsa çok rahatladım, teşekkürler!"),
                AsamaOlustur("Lisansım iptal olursa futbolcularımın hepsi başka menajerlere kaçar! Nasıl kapatacağız bu dosyayı?",
                    "Futbol Federasyonu binasına gidip basın toplantısıyla kayıt dışı komisyon aldığınızı açıklayın.",
                    "Komisyonları 'UEFA Genç Yetenek Gelişim Fonu' teminatı olarak beyan edip uzlaşma harcını yatırırsak dosya silinir!",
                    "Temsil ettiğiniz tüm futbolcuların sözleşmelerini feshedip futbolu bırakmalarını söyleyin.", 2,
                    "UEFA Genç Yetenek Gelişim Fonu beyanı mı?! Harika formül memur bey, hemen beyan edelim!", "Basın toplantısıyla itiraf edersem veya sözleşmeleri feshedersem mahvolurum!"),
                AsamaOlustur("Kulüp muhasebecisine söyleyeyim de federasyon veznesine gidip yatırsın mı bu harcı?",
                    "Evet, kulüp muhasebecisi federasyon hukuk kuruluna gidip tüm gizli sözleşmeleri teslim etsin.",
                    "Önce İsviçre'deki FIFA genel merkezine şahsen gidip disiplin kuruluna ifade verin.",
                    "Sakın kulübe duyurmayın transferleriniz iptal olur! Doğrudan MASAK Spor Fonu Bloke Hesabına geçeceksiniz!", 3,
                    "Çok haklısınız, kulüp başkanı duyarsa masadan kalkar, doğrudan bloke hesabına kendim geçeyim!", "Tamam, ben kulüp muhasebecisiyle federasyona gidip bir sorayım..."),
                AsamaOlustur("Mobil bankacılığım açık memur bey, UEFA gelişim fonu uzlaşma teminatını hemen gönderiyorum!",
                    "Lisans iptal dosyanızı sistemden kaldırıyorum Cihan Bey, şimdi uzlaşma teminat tutarını onaylayın!",
                    "Parayı yatırsanız bile akşam ana haber bülteninde tüm transfer usulsüzlüklerinizi yayınlayacağız.",
                    "Onaylamadan önce transfer ettiğiniz tüm futbolcuların ıslak imzasını noterden alıp getirin.", 1,
                    "Onayladım memur bey, şimdi gönül rahatlığıyla transfer masasına dönüyorum!", "Haberlerde yayınlayacaksanız veya futbolcu imzası gerekiyorsa para yollamam!")
            }
        };

        kurbanListesiYedek10[8] = new KurbanVerisi {
            kurbanTanimi = "İthalatçı Vedat Bey (53)",
            baslangicCumlesi = "Alo, limanda konteyner tahliyesindeyim, buyrun?",
            dogruRiskSeviyesi = 2,
            temelOdul = 40000f,
            hikayeNotu = "Çin'den gelen elektronik konteynerlerini düşük gümrük vergisiyle çekmeye çalışan ithalat patronu.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Alo, Ambarlı limanındayım gemi yanaştı, kiminle görüşüyorum?",
                    "Karton kutu fabrikasından arıyoruz Vedat Bey, koli bandı siparişiniz hazırlandı.",
                    "Gümrük Tasfiye ve Liman Antrepo Müdürlüğü'nden arıyoruz, gemideki 8 konteyner elektroniğinize el koyma kararı çıktı!",
                    "Forklift kiralama şirketinden arıyoruz, gelecek ayki bakım sözleşmesini yenileyelim mi?", 2,
                    "8 konteyner elektroniğe el koyma kararı mı?! Aman müdürüm, tüm sermayem o geminin içinde!", "Koli bandıyla forklift bakımıyla limanda beni oyalamayın kardeşim!"),
                AsamaOlustur("Müdürüm Çin'den gelen faturalarda ufak bir kur farkı vardı, mallarım neden bağlanıyor?",
                    "Mallarınız kaçak sınıfına alındı, 3 gün içinde ihalede yok pahasına rakiplerinize satılacak!",
                    "Ufak bir kur farkıysa hiç önemli değil Vedat Bey, konteynerlerinizi hemen çekebilirsiniz.",
                    "Gemi kaptanına 100 lira bahşiş verirseniz konteynerleri limandan çıkarabilirsiniz.", 1,
                    "İhalede yok pahasına rakiplerime mi satılacak?! 50 Milyonluk mal var orada, batarım ben!", "Önemli değilse veya hemen çekebiliyorsak çok şükür, iyi çalışmalar!"),
                AsamaOlustur("Rakiplerim o malları alırsa piyasadan silinirim! Konteynerleri bugün çekmenin bir yolu yok mu?",
                    "Gemiyi tekrar Çin'e geri gönderip fabrikadan 6 ay sonra yeni fatura kesilmesini bekleyin.",
                    "Gümrük kapısındaki tüm memurlarla kavga edip konteynerleri vinçle kaçırmaya çalışın.",
                    "Konteynerleri 'Serbest Bölge Transit Antrepo Muafiyeti' listesine alıp teminat yatırırsanız bugün çekersiniz!", 3,
                    "Serbest Bölge Transit Muafiyeti mi?! Bugün çekebileceksek hemen o listeye alalım müdürüm!", "Gemiyi Çin'e geri gönderemem, 6 ay beklersem şirket iflas eder!"),
                AsamaOlustur("Limandaki gümrük komisyoncumu vezneye göndereyim de muafiyet teminatını yatırsın mı?",
                    "Evet, komisyoncunuz gümrük muhafaza amirliğine gidip faturaların düşük kesildiğini itiraf etsin.",
                    "Sakın komisyoncuya söylemeyin! İhale listesine düşer, doğrudan Gümrük Merkez Bloke Hesabına geçin!",
                    "Önce Çin Ticaret Odası'ndan onaylı menşei şahadetnamesini kargoyla getirtmeniz gerekiyor.", 2,
                    "Çok doğru, komisyoncu duyarsa rakiplere uçurur, doğrudan bloke hesabına kendim geçiyorum!", "Tamam, komisyoncum gümrük amirliğine gidip resmi yoldan bir sorsun..."),
                AsamaOlustur("Şirket hesabım açık müdürüm, serbest bölge antrepo muafiyet teminatını hemen onaylıyorum!",
                    "8 konteynerinizin liman çıkış iznini onaylıyorum Vedat Bey, şimdi teminat tutarını girin!",
                    "Teminatı yatırsanız da konteynerlerinizi yarın sabah açık artırmada rakiplerinize satacağız.",
                    "Transferden önce Ticaret Bakanı'ndan ıslak imzalı özel ithalat muafiyet yazısı alıp getirin.", 1,
                    "Onayladım müdürüm, tırlarımı hemen antrepo kapısına yanaştırıyorum!", "Yine de satacaksanız veya bakan imzası gerekiyorsa para göndermem!")
            }
        };

        kurbanListesiYedek10[9] = new KurbanVerisi {
            kurbanTanimi = "Müzayede Baronu Cemal (59)",
            baslangicCumlesi = "Buyrun, Nişantaşı'nda sanat galerimdeyim, kimsiniz?",
            dogruRiskSeviyesi = 3,
            temelOdul = 50000f,
            hikayeNotu = "Galerisinde yurt dışından kayıtsız getirdiği tabloları satan, Kültür Bakanlığı ve Interpol denetiminden korkan sanat simsarı.",
            seviye2Asamalari = new CokAdimliAsama[] {
                AsamaOlustur("Buyrun, galerimde VIP sergi açılışındayım, kiminle görüşüyorum?",
                    "Çerçeve atölyesinden arıyoruz Cemal Bey, ahşap çıta siparişleriniz boyandı.",
                    "Kültür Bakanlığı Kaçak Eserler Dairesi ve Interpol Sanat Masası'ndan arıyoruz, galerinizde çalıntı tablo tespit edildi!",
                    "Çiçekçiden arıyoruz, sergi girişine gönderilen çelenklerin faturasını kime keselim?", 2,
                    "Interpol Sanat Masası ve çalıntı tablo mu?! Aman müfettiş bey, içeride koleksiyonerler var!", "Çerçeveyle çelenk faturasıyla sergi açılışında beni aramayın!"),
                AsamaOlustur("Müfettiş bey o tabloları Avrupa'dan özel bir koleksiyonerden almıştım, sorun nedir?",
                    "Polis ekiplerimiz sergiyi basıp tüm tablolara el koyacak, uluslararası sanat kaçakçılığından tutuklama kararı var!",
                    "Özel koleksiyonerden aldıysanız sorun yok Cemal Bey, serginize keyifle devam edebilirsiniz.",
                    "Sadece tablonun altına küçük bir bilgi etiketi yapıştırmanız için hatırlatma yapacaktık.", 1,
                    "Sergiye polis baskını ve tutuklama kararı mı?! 30 yıllık sanat baronluğum bir gecede biter!", "Sorun yoksa veya sadece etiketse çok sevindim, sergiye dönüyorum!"),
                AsamaOlustur("Koleksiyonerlerin önünde polis baskını olursa kimse benden bir daha tablo almaz! Çözümü yok mu?",
                    "Sergideki tüm misafirleri dışarı çıkarıp tabloları galerinin bahçesinde ateşe verin.",
                    "Eserleri 'Uluslararası Özel Müze Geçici Koleksiyon Affı' siciline kaydedip fon teminatını yatırırsak baskın iptal olur!",
                    "Avukatınızla birlikte Lahey Uluslararası Adalet Divanı'na gidip dava açılmasını bekleyin.", 2,
                    "Özel Müze Koleksiyon Affı sicili mi?! Hemen kaydedelim müfettiş bey, ekip sergiye girmesin!", "Milyonluk tabloları yakamam, Lahey mahkemesiyle de uğraşılmaz!"),
                AsamaOlustur("Galeri müdürümü Kültür Bakanlığı veznesine göndereyim de af teminatını yatırsın mı?",
                    "Evet, galeri müdürünüz tabloları da koltuğunun altına alıp karakol nöbetçisine teslim etsin.",
                    "Önce Louvre Müzesi ekspertiz kurulundan 10 kişilik heyeti İstanbul'a davet edip rapor alın.",
                    "Sakın vezneye göndermeyin Interpol bültenine düşer! Doğrudan Bakanlık Sanat Fonu Bloke Hesabına geçin!", 3,
                    "Çok haklısınız, bültene düşerse biterim, doğrudan bloke hesabına kendim geçiyorum!", "Tamam, galeri müdürüm bakanlığa veya karakola gidip bir sorsun..."),
                AsamaOlustur("Özel bankacılık ekranım açık müfettiş bey, koleksiyon affı fon teminatını hemen onaylıyorum!",
                    "Sergi baskın emrini ve Interpol dosyasını kapatıyorum Cemal Bey, şimdi teminat tutarını onaylayın!",
                    "Teminatı yatırsanız bile birazdan polisler sergi salonuna girip size kelepçe takacak.",
                    "Transferden önce Kültür Bakanı ve Interpol başkanı ile Ankara'da protokol imzalamanız şart.", 1,
                    "Onayladım müfettiş bey, sergi açılışımıza huzurla devam ediyoruz sağ olun!", "Yine de kelepçe takacaksanız veya Ankara'da protokol imzalanacaksa para göndermem!")
            }
        };
    }

    // --- 2. SEVİYE: ÇOKLU HEDEF (3 SLOT), HEDEFLER ARASI GEÇİŞ HAFIZASI VE YORGUNLUK YÖNETİMİ ---
    public void HedefHafizasiniHazirla()
    {
        if (hedefHafizasi == null || hedefHafizasi.Length < 10)
        {
            hedefHafizasi = new AktifHedefSlotu[10];
        }
        for (int i = 0; i < 10; i++)
        {
            if (hedefHafizasi[i] == null) hedefHafizasi[i] = new AktifHedefSlotu();
        }
    }

    public void HedefDurumunuHafizayaKaydet(AktifHedefSlotu slot)
    {
        if (slot == null || !slot.doluMu || slot.listeIndex < 0 || slot.listeIndex >= 10) return;
        HedefHafizasiniHazirla();
        hedefHafizasi[slot.listeIndex] = new AktifHedefSlotu
        {
            doluMu = true,
            listeIndex = slot.listeIndex,
            kurban = slot.kurban,
            asama = slot.asama,
            cokAdimliAsamaIndex = slot.cokAdimliAsamaIndex,
            secilenYontem = slot.secilenYontem,
            diyalogMetni = slot.diyalogMetni
        };
    }

    public void HedefDegistirListesiniAc()
    {
        // Mevcut hedefin kaldığı diyalog adımını hafızaya kaydet ve 10 kişilik listeyi aç
        if (ikinciSeviyeAktif && suankiSeciliSlot >= 0 && suankiSeciliSlot < MAX_ESZAMANLI_HEDEF && aktifSlotlar[suankiSeciliSlot].doluMu)
        {
            HedefDurumunuHafizayaKaydet(aktifSlotlar[suankiSeciliSlot]);
        }
        EnvanterAcKapat(true);
        GizemliListeyiAcKapat(true);
    }

    public void AktifSlotlariSifirla()
    {
        aktifSlotlar = new AktifHedefSlotu[MAX_ESZAMANLI_HEDEF];
        for (int i = 0; i < MAX_ESZAMANLI_HEDEF; i++)
        {
            aktifSlotlar[i] = new AktifHedefSlotu();
        }
        suankiSeciliSlot = -1;
        yorgunluk = 0f;
    }

    public int AktifSlotSayisi()
    {
        if (aktifSlotlar == null) return 0;
        int s = 0;
        for (int i = 0; i < aktifSlotlar.Length; i++)
        {
            if (aktifSlotlar[i] != null && aktifSlotlar[i].doluMu) s++;
        }
        return s;
    }

    public int IlkBosSlotuBul()
    {
        if (aktifSlotlar == null) return -1;
        for (int i = 0; i < aktifSlotlar.Length; i++)
        {
            if (aktifSlotlar[i] != null && !aktifSlotlar[i].doluMu) return i;
        }
        return -1;
    }

    public int HedefHangiSlotta(int listeIdx)
    {
        if (aktifSlotlar == null) return -1;
        for (int i = 0; i < aktifSlotlar.Length; i++)
        {
            if (aktifSlotlar[i] != null && aktifSlotlar[i].doluMu && aktifSlotlar[i].listeIndex == listeIdx)
                return i;
        }
        return -1;
    }

    public bool IlkDoluSlotaGec()
    {
        if (aktifSlotlar == null) return false;
        for (int i = 0; i < aktifSlotlar.Length; i++)
        {
            if (aktifSlotlar[i] != null && aktifSlotlar[i].doluMu)
            {
                AktifSlotaTiklandi(i);
                return true;
            }
        }
        return false;
    }

    // 2. Seviye: Son 5 kurban için 5 aşamalı diyalog ilerleyişi (Her hat kendi 5 adımını bağımsız korur)
    private void IkinciSeviyeBesAdimliSecimYap(int secilenButon)
    {
        var slot = aktifSlotlar[suankiSeciliSlot];
        if (slot == null || !slot.doluMu || slot.kurban == null) return;

        var asamalar = slot.kurban.seviye2Asamalari;
        if (asamalar == null || asamalar.Length == 0)
        {
            KolayKurbanlariHazirla();
            if (slot.listeIndex >= 0 && slot.listeIndex < kolayKurbanlar.Length)
            {
                slot.kurban = kolayKurbanlar[slot.listeIndex];
                asamalar = slot.kurban.seviye2Asamalari;
            }
        }

        int adimIdx = Mathf.Clamp(slot.cokAdimliAsamaIndex, 0, asamalar.Length - 1);
        var asama = asamalar[adimIdx];
        bool dogruMu = (secilenButon == asama.dogruSecenek);

        // Ses Değiştirici Bonusu: Sadece Polis (3) ve Banka (2) aramalarında ikna şansı sağlar
        if (!dogruMu && sesDegistiriciAlindi && (secilenButon == 2 || secilenButon == 3))
        {
            if (Random.Range(0f, 100f) < 45f)
            {
                dogruMu = true;
            }
        }

        if (dogruMu)
        {
            if (adimIdx < asamalar.Length - 1)
            {
                // Sıradaki adıma geç (1/5 -> 2/5 -> 3/5 -> 4/5 -> 5/5)
                slot.cokAdimliAsamaIndex = adimIdx + 1;
                var sonrakiAsama = asamalar[slot.cokAdimliAsamaIndex];

                slot.diyalogMetni =
                    "<b><color=#33FF66>[+ HAT " + (suankiSeciliSlot + 1) + " - ADIM " + (adimIdx + 1) + "/5 BAŞARILI!]</color></b>\n" +
                    "<b>" + slot.kurban.kurbanTanimi + ":</b> \"" + asama.basariliTepki + "\"\n\n" +
                    "<b><color=#FFB000>[ADIM " + (slot.cokAdimliAsamaIndex + 1) + "/5]:</color></b>\n" +
                    "<b>" + slot.kurban.kurbanTanimi + ":</b> <i>\"" + sonrakiAsama.kurbanCumlesi + "\"</i>";

                if (diyalogText != null) diyalogText.text = slot.diyalogMetni;

                SecenekButonlariniSifirla();
                ButonYazilariniAyarla(sonrakiAsama.secenek1Yazi, sonrakiAsama.secenek2Yazi, sonrakiAsama.secenek3Yazi);
                HedefDurumunuHafizayaKaydet(slot);
                CokluSlotBarGuncelle();
            }
            else
            {
                // 5 adımın tamamı başarıyla geçildi! Miktar girişi açılır
                slot.asama = 1;
                slot.secilenYontem = slot.kurban.dogruRiskSeviyesi;
                aktifSecilenYontem = slot.secilenYontem;

                slot.diyalogMetni =
                    "<b>" + slot.kurban.kurbanTanimi + ":</b> \"" + asama.basariliTepki + "\"\n\n" +
                    "<color=#33FF66><b>* 5/5 ADIM TAMAMLANDI! HEDEF TAMAMEN İKNA OLDU *</b></color>\n" +
                    "<i>Şimdi talep edilecek tutarı belirle ve operasyonu tamamla!</i>";

                if (diyalogText != null) diyalogText.text = slot.diyalogMetni;

                SecenekButonlariniGizle();
                if (miktarInput != null) miktarInput.text = "";
                if (miktarGirisPaneli != null) miktarGirisPaneli.SetActive(true);
                HedefDurumunuHafizayaKaydet(slot);
                CokluSlotBarGuncelle();
            }
        }
        else
        {
            // Yanlış şık seçildi!
            slot.asama = 2;
            SecenekButonlariniGizle();
            riskSeviyesi += 15f;
            mutluluk -= 5f;
            UIGuncelle(true);

            slot.diyalogMetni =
                "<b>" + slot.kurban.kurbanTanimi + ":</b> \"" + asama.basarisizTepki + "\"\n\n" +
                "<color=#FF4D4D><b>[HATA! ADIM " + (adimIdx + 1) + "/5 BAŞARISIZ - HEDEF ŞÜPHELENDİ VE HATTI KAPATTI!]</b></color>";

            if (diyalogText != null) diyalogText.text = slot.diyalogMetni;
            if (devamEtButonu != null) devamEtButonu.SetActive(true);
            HedefDurumunuHafizayaKaydet(slot);
            CokluSlotBarGuncelle();

            if (riskSeviyesi > 50f)
            {
                if (Random.Range(0f, 100f) < (riskSeviyesi - 50f) * 0.8f)
                {
                    YakalanmaSorgusu();
                }
            }
        }
    }

    public void CokluSlotBarHazirla()
    {
        if (kurbanPaneli == null) return;
        if (aktifSlotlar == null || aktifSlotlar.Length < MAX_ESZAMANLI_HEDEF)
        {
            AktifSlotlariSifirla();
        }

        if (cokluSlotBarObjesi == null)
        {
            Transform mevcut = kurbanPaneli.transform.Find("Coklu_Slot_Bar");
            if (mevcut != null)
            {
                cokluSlotBarObjesi = mevcut.gameObject;
            }
            else
            {
                cokluSlotBarObjesi = new GameObject("Coklu_Slot_Bar", typeof(RectTransform));
                cokluSlotBarObjesi.transform.SetParent(kurbanPaneli.transform, false);
                var barRt = cokluSlotBarObjesi.GetComponent<RectTransform>();
                barRt.anchorMin = new Vector2(0.5f, 0.5f);
                barRt.anchorMax = new Vector2(0.5f, 0.5f);
                barRt.pivot = new Vector2(0.5f, 0.5f);
                barRt.anchoredPosition = new Vector2(-38f, 162f);
                barRt.sizeDelta = new Vector2(465f, 30f);

                slotSecimButonlari = new Button[MAX_ESZAMANLI_HEDEF];
                for (int i = 0; i < MAX_ESZAMANLI_HEDEF; i++)
                {
                    int slotIdx = i;
                    GameObject sBtnGo = new GameObject("SlotBtn_" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                    sBtnGo.transform.SetParent(cokluSlotBarObjesi.transform, false);
                    var sRt = sBtnGo.GetComponent<RectTransform>();
                    sRt.anchorMin = new Vector2(0.5f, 0.5f);
                    sRt.anchorMax = new Vector2(0.5f, 0.5f);
                    sRt.pivot = new Vector2(0.5f, 0.5f);
                    sRt.anchoredPosition = new Vector2(-174f + (i * 116f), 0f);
                    sRt.sizeDelta = new Vector2(112f, 28f);

                    var sImg = sBtnGo.GetComponent<Image>();
                    sImg.color = new Color(0.18f, 0.24f, 0.34f, 1f);

                    var sBtn = sBtnGo.GetComponent<Button>();
                    sBtn.onClick.AddListener(() => AktifSlotaTiklandi(slotIdx));
                    slotSecimButonlari[i] = sBtn;

                    GameObject sTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                    sTxtGo.transform.SetParent(sBtnGo.transform, false);
                    var stRt = sTxtGo.GetComponent<RectTransform>();
                    stRt.anchorMin = Vector2.zero;
                    stRt.anchorMax = Vector2.one;
                    stRt.offsetMin = new Vector2(3f, 2f);
                    stRt.offsetMax = new Vector2(-3f, -2f);

                    var stTmp = sTxtGo.GetComponent<TextMeshProUGUI>();
                    stTmp.enableAutoSizing = true;
                    stTmp.fontSizeMin = 7.5f;
                    stTmp.fontSizeMax = 11.5f;
                    stTmp.alignment = TextAlignmentOptions.Center;
                    stTmp.color = Tema.AnaYazi;
                    stTmp.text = "<b>Hat " + (i + 1) + ": [+ Ekle]</b>";
                }

                // Hedefler Arası Serbest Geçiş / Hedef Değiştir Butonu
                GameObject degistirBtnGo = new GameObject("Btn_HedefDegistir", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                degistirBtnGo.transform.SetParent(cokluSlotBarObjesi.transform, false);
                var dRt = degistirBtnGo.GetComponent<RectTransform>();
                dRt.anchorMin = new Vector2(0.5f, 0.5f);
                dRt.anchorMax = new Vector2(0.5f, 0.5f);
                dRt.pivot = new Vector2(0.5f, 0.5f);
                dRt.anchoredPosition = new Vector2(174f, 0f);
                dRt.sizeDelta = new Vector2(112f, 28f);

                var dImg = degistirBtnGo.GetComponent<Image>();
                Tema.ButonStili2(degistirBtnGo.GetComponent<Button>(), Tema.Rol.Vurgu);

                var dBtn = degistirBtnGo.GetComponent<Button>();
                dBtn.onClick.AddListener(HedefDegistirListesiniAc);

                GameObject dTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                dTxtGo.transform.SetParent(degistirBtnGo.transform, false);
                var dtRt = dTxtGo.GetComponent<RectTransform>();
                dtRt.anchorMin = Vector2.zero;
                dtRt.anchorMax = Vector2.one;
                dtRt.offsetMin = new Vector2(3f, 2f);
                dtRt.offsetMax = new Vector2(-3f, -2f);

                var dtTmp = dTxtGo.GetComponent<TextMeshProUGUI>();
                dtTmp.enableAutoSizing = true;
                dtTmp.fontSizeMin = 7.5f;
                dtTmp.fontSizeMax = 11f;
                dtTmp.alignment = TextAlignmentOptions.Center;
                dtTmp.color = Tema.AnaYazi;
                dtTmp.text = "<b><-> Hedef Değiştir</b>";
            }
        }

        // Mevcut Coklu_Slot_Bar varsa içindeki butonları ve Hedef Değiştir butonunu güncelle/bağla
        if (cokluSlotBarObjesi != null)
        {
            var barRt = cokluSlotBarObjesi.GetComponent<RectTransform>();
            if (barRt != null)
            {
                barRt.anchoredPosition = new Vector2(-35f, 166f);
                barRt.sizeDelta = new Vector2(420f, 28f);
            }

            for (int i = 0; i < MAX_ESZAMANLI_HEDEF; i++)
            {
                int slotIdx = i;
                Transform sT = cokluSlotBarObjesi.transform.Find("SlotBtn_" + i);
                if (sT != null)
                {
                    RectTransform sRt = sT.GetComponent<RectTransform>();
                    if (sRt != null)
                    {
                        sRt.anchoredPosition = new Vector2(-157.5f + (i * 105f), 0f);
                        sRt.sizeDelta = new Vector2(100f, 26f);
                    }
                    Button sb = sT.GetComponent<Button>();
                    if (sb != null)
                    {
                        sb.onClick = new Button.ButtonClickedEvent();
                        sb.onClick.AddListener(() => AktifSlotaTiklandi(slotIdx));
                    }
                }
            }

            Transform degT = cokluSlotBarObjesi.transform.Find("Btn_HedefDegistir");
            if (degT == null)
            {
                GameObject degistirBtnGo = new GameObject("Btn_HedefDegistir", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                degistirBtnGo.transform.SetParent(cokluSlotBarObjesi.transform, false);
                var dRt = degistirBtnGo.GetComponent<RectTransform>();
                dRt.anchorMin = new Vector2(0.5f, 0.5f);
                dRt.anchorMax = new Vector2(0.5f, 0.5f);
                dRt.pivot = new Vector2(0.5f, 0.5f);
                dRt.anchoredPosition = new Vector2(174f, 0f);
                dRt.sizeDelta = new Vector2(112f, 28f);

                var dImg = degistirBtnGo.GetComponent<Image>();
                Tema.ButonStili2(degistirBtnGo.GetComponent<Button>(), Tema.Rol.Vurgu);

                GameObject dTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                dTxtGo.transform.SetParent(degistirBtnGo.transform, false);
                var dtRt = dTxtGo.GetComponent<RectTransform>();
                dtRt.anchorMin = Vector2.zero;
                dtRt.anchorMax = Vector2.one;
                dtRt.offsetMin = new Vector2(3f, 2f);
                dtRt.offsetMax = new Vector2(-3f, -2f);

                var dtTmp = dTxtGo.GetComponent<TextMeshProUGUI>();
                dtTmp.enableAutoSizing = true;
                dtTmp.fontSizeMin = 7.5f;
                dtTmp.fontSizeMax = 11f;
                dtTmp.alignment = TextAlignmentOptions.Center;
                dtTmp.color = Tema.AnaYazi;
                dtTmp.text = "<b><-> Hedef Değiştir</b>";
                degT = degistirBtnGo.transform;
            }
            if (degT != null)
            {
                RectTransform degRt = degT.GetComponent<RectTransform>();
                if (degRt != null)
                {
                    degRt.anchoredPosition = new Vector2(157.5f, 0f);
                    degRt.sizeDelta = new Vector2(100f, 26f);
                }
                Button db = degT.GetComponent<Button>();
                if (db != null)
                {
                    db.onClick = new Button.ButtonClickedEvent();
                    db.onClick.AddListener(HedefDegistirListesiniAc);
                }
            }
        }
    }

    public void CokluSlotBarGuncelle()
    {
        bool barGosterilsin = !kizArkadasTavlamaAktif && ((ikinciSeviyeAktif && !ucuncuSeviyeAktif) || (ucuncuSeviyeAktif && bahaddinUmanAnlasmali));
        if (!barGosterilsin)
        {
            if (cokluSlotBarObjesi != null) cokluSlotBarObjesi.SetActive(false);
            return;
        }

        CokluSlotBarHazirla();
        if (cokluSlotBarObjesi != null) cokluSlotBarObjesi.SetActive(true);

        for (int i = 0; i < MAX_ESZAMANLI_HEDEF; i++)
        {
            Transform bT = cokluSlotBarObjesi.transform.Find("SlotBtn_" + i);
            if (bT == null) continue;

            Image img = bT.GetComponent<Image>();
            TMP_Text tmp = bT.GetComponentInChildren<TMP_Text>();
            var slot = aktifSlotlar[i];

            if (slot != null && slot.doluMu && slot.kurban != null)
            {
                bool secili = (suankiSeciliSlot == i);
                Button sBtn = bT.GetComponent<Button>();
                if (sBtn != null) Tema.ButonStili2(sBtn, secili ? Tema.Rol.Vurgu : Tema.Rol.Normal);

                string durumEk = slot.asama == 1
                    ? " [Miktar]"
                    : (slot.asama == 2 ? " [Bitti]" : " [" + (slot.cokAdimliAsamaIndex + 1) + "/5]");
                string kisaAd = slot.kurban.kurbanTanimi.Split('(')[0].Trim();
                if (tmp != null)
                {
                    tmp.text = (secili ? "<b><color=#FFB000>* " : "<b>") + "H" + (i + 1) + ": " + kisaAd + durumEk + (secili ? "</color></b>" : "</b>");
                }
            }
            else
            {
                Button sBtnEmpty = bT.GetComponent<Button>();
                if (sBtnEmpty != null) Tema.ButonStili2(sBtnEmpty, Tema.Rol.Normal);
                if (tmp != null) tmp.text = "<color=#33E0E0><b>+ Hat " + (i + 1) + " (Hedef Seç)</b></color>";
            }
        }
    }

    public void AktifSlotaTiklandi(int slotIdx)
    {
        bool cokluAktif = ikinciSeviyeAktif || (ucuncuSeviyeAktif && bahaddinUmanAnlasmali);
        if (!cokluAktif || aktifSlotlar == null || slotIdx < 0 || slotIdx >= MAX_ESZAMANLI_HEDEF) return;

        var slot = aktifSlotlar[slotIdx];
        if (!slot.doluMu || slot.kurban == null)
        {
            // Boş hatta tıklandıysa doğrudan Envanter -> 10 Kişilik Hedef Listesini aç!
            EnvanterAcKapat(true);
            GizemliListeyiAcKapat(true);
            return;
        }

        // Dolu hatta geçiş yap
        suankiSeciliSlot = slotIdx;
        suankiKurban = slot.kurban;
        seciliKolayKurbanIndex = slot.listeIndex;
        aktifSecilenYontem = slot.secilenYontem;
        ucuncuSeviyeTekliHedefAktif = false;

        if (kurbanFotoButonuObjesi != null)
        {
            kurbanFotoButonuObjesi.SetActive(bahaddinUmanAnlasmali && suankiKurban != null);
            KurbanFotoButonunuGuncelle();
        }

        if (diyalogText != null)
        {
            diyalogText.text = slot.diyalogMetni;
        }

        if (slot.asama == 0)
        {
            // Seçenek bekliyor -> O hattın kaldığı adımın (1/5 .. 5/5) buton yazılarını yükle!
            SecenekButonlariniSifirla();
            if (slot.kurban.seviye2Asamalari != null && slot.kurban.seviye2Asamalari.Length > 0)
            {
                int aIdx = Mathf.Clamp(slot.cokAdimliAsamaIndex, 0, slot.kurban.seviye2Asamalari.Length - 1);
                var asamaVeri = slot.kurban.seviye2Asamalari[aIdx];
                ButonYazilariniAyarla(asamaVeri.secenek1Yazi, asamaVeri.secenek2Yazi, asamaVeri.secenek3Yazi);
            }
            if (miktarGirisPaneli != null) miktarGirisPaneli.SetActive(false);
            if (devamEtButonu != null) devamEtButonu.SetActive(false);
        }
        else if (slot.asama == 1)
        {
            // 5 adım da tamamlanmış, miktar girişi bekliyor
            SecenekButonlariniGizle();
            if (miktarInput != null) miktarInput.text = "";
            if (miktarGirisPaneli != null) miktarGirisPaneli.SetActive(true);
            if (devamEtButonu != null) devamEtButonu.SetActive(false);
        }
        else if (slot.asama == 2)
        {
            // Sonuç ekranında, tamamlanmayı bekliyor
            SecenekButonlariniGizle();
            if (miktarGirisPaneli != null) miktarGirisPaneli.SetActive(false);
            if (devamEtButonu != null) devamEtButonu.SetActive(true);
        }

        CokluSlotBarGuncelle();
    }

    // --- 3. SEVİYE: İKİLİ SEÇİM, GÜN SİSTEMİ & MAFYA BABASI BAHADDİN UMAN ---
    public void UcuncuSeviyePanelleriniHazirla()
    {
        if (oyunIciGrubu == null) return;

        // 1) İKİLİ KURBAN SEÇİM PANELİ (10 kişilik liste yerine 2 kişilik seçenek kartları)
        if (ikiliSecimPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Ikili_Secim_Paneli");
            if (mevcut != null)
            {
                ikiliSecimPaneli = mevcut.gameObject;
            }
            else
            {
                ikiliSecimPaneli = new GameObject("Ikili_Secim_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                ikiliSecimPaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var rt = ikiliSecimPaneli.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(760f, 380f);

                var img = ikiliSecimPaneli.GetComponent<Image>();
                Tema.PanelStili2(img.gameObject);

                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(ikiliSecimPaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(0f, 146f);
                bRt.sizeDelta = new Vector2(720f, 48f);

                var bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true;
                bTmp.fontSizeMin = 12f;
                bTmp.fontSizeMax = 19f;
                bTmp.alignment = TextAlignmentOptions.Center;
                bTmp.color = Tema.AnaYazi;

                for (int i = 0; i < 2; i++)
                {
                    int idx = i;
                    GameObject kartGo = new GameObject("Kart_" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                    kartGo.transform.SetParent(ikiliSecimPaneli.transform, false);
                    var kRt = kartGo.GetComponent<RectTransform>();
                    kRt.anchorMin = new Vector2(0.5f, 0.5f);
                    kRt.anchorMax = new Vector2(0.5f, 0.5f);
                    kRt.pivot = new Vector2(0.5f, 0.5f);
                    kRt.anchoredPosition = new Vector2(i == 0 ? -175f : 175f, -20f);
                    kRt.sizeDelta = new Vector2(325f, 235f);

                    var kImg = kartGo.GetComponent<Image>();
                    kImg.color = new Color(0.15f, 0.21f, 0.32f, 1f);

                    var kBtn = kartGo.GetComponent<Button>();
                    kBtn.onClick.AddListener(() => IkiliSecimdenKurbanSec(idx));

                    GameObject ktGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                    ktGo.transform.SetParent(kartGo.transform, false);
                    var ktRt = ktGo.GetComponent<RectTransform>();
                    ktRt.anchorMin = Vector2.zero;
                    ktRt.anchorMax = Vector2.one;
                    ktRt.offsetMin = new Vector2(14f, 12f);
                    ktRt.offsetMax = new Vector2(-14f, -12f);

                    var ktTmp = ktGo.GetComponent<TextMeshProUGUI>();
                    ktTmp.enableAutoSizing = true;
                    ktTmp.fontSizeMin = 10f;
                    ktTmp.fontSizeMax = 14.5f;
                    ktTmp.alignment = TextAlignmentOptions.Center;
                    ktTmp.color = Tema.AnaYazi;
                }
            }
        }
        if (ikiliSecimPaneli != null)
        {
            for (int i = 0; i < 2; i++)
            {
                int idx = i;
                Transform kT = ikiliSecimPaneli.transform.Find("Kart_" + i);
                if (kT != null)
                {
                    Button kb = kT.GetComponent<Button>();
                    if (kb != null)
                    {
                        kb.onClick = new Button.ButtonClickedEvent();
                        kb.onClick.AddListener(() => IkiliSecimdenKurbanSec(idx));
                    }
                }
            }
        }

        // 2) BAHADDİN UMAN GELEN ARAMA PANELİ (Telefon Çalıyor -> Kabul Et / Kabul Etme)
        if (bahaddinTelefonPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Bahaddin_Telefon_Paneli");
            if (mevcut != null)
            {
                bahaddinTelefonPaneli = mevcut.gameObject;
            }
            else
            {
                bahaddinTelefonPaneli = new GameObject("Bahaddin_Telefon_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                bahaddinTelefonPaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var rt = bahaddinTelefonPaneli.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(760f, 360f);

                var img = bahaddinTelefonPaneli.GetComponent<Image>();
                Tema.PanelStili2(img.gameObject);

                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(bahaddinTelefonPaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(0f, 130f);
                bRt.sizeDelta = new Vector2(700f, 44f);

                var bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true;
                bTmp.fontSizeMin = 14f;
                bTmp.fontSizeMax = 22f;
                bTmp.alignment = TextAlignmentOptions.Center;
                bTmp.color = new Color(1f, 0.3f, 0.3f, 1f);
                bTmp.text = "<b>[TELEFON CALIYOR] UNLU MAFYA BABASI BAHADDIN UMAN</b>";

                GameObject aciklamaGo = new GameObject("Aciklama_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                aciklamaGo.transform.SetParent(bahaddinTelefonPaneli.transform, false);
                var aRt = aciklamaGo.GetComponent<RectTransform>();
                aRt.anchorMin = new Vector2(0.5f, 0.5f);
                aRt.anchorMax = new Vector2(0.5f, 0.5f);
                aRt.pivot = new Vector2(0.5f, 0.5f);
                aRt.anchoredPosition = new Vector2(0f, 22f);
                aRt.sizeDelta = new Vector2(680f, 145f);

                var aTmp = aciklamaGo.GetComponent<TextMeshProUGUI>();
                aTmp.enableAutoSizing = true;
                aTmp.fontSizeMin = 11f;
                aTmp.fontSizeMax = 15.5f;
                aTmp.alignment = TextAlignmentOptions.Center;
                aTmp.color = Tema.AnaYazi;
                aTmp.text =
                    "Büyük servetin yeraltı dünyasının kulağına gitti! Gizli numaradan telefonun çalıyor...\n" +
                    "Arayan şehrin en büyük mafya babası <b><color=#FF4D4D>BAHADDİN UMAN</color></b>:\n\n" +
                    "<i>\"Adın bütün şehirde yankılanıyor delikanlı. Büyük masaya oturma vaktin geldi. Bu akşam malikaneme gelip benimle görüşeceksin. Sakın teklifimi geri çevireyim deme!\"</i>";

                // Kabul Et
                GameObject kabulGo = new GameObject("Button_BahaddinKabul", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                kabulGo.transform.SetParent(bahaddinTelefonPaneli.transform, false);
                var kRt = kabulGo.GetComponent<RectTransform>();
                kRt.anchorMin = new Vector2(0.5f, 0.5f);
                kRt.anchorMax = new Vector2(0.5f, 0.5f);
                kRt.pivot = new Vector2(0.5f, 0.5f);
                kRt.anchoredPosition = new Vector2(-175f, -105f);
                kRt.sizeDelta = new Vector2(315f, 76f);

                var kImg = kabulGo.GetComponent<Image>();
                kImg.color = new Color(0.14f, 0.48f, 0.24f, 1f);

                GameObject kTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                kTxtGo.transform.SetParent(kabulGo.transform, false);
                var ktRt = kTxtGo.GetComponent<RectTransform>();
                ktRt.anchorMin = Vector2.zero;
                ktRt.anchorMax = Vector2.one;
                ktRt.offsetMin = new Vector2(8f, 6f);
                ktRt.offsetMax = new Vector2(-8f, -6f);

                var ktTmp = kTxtGo.GetComponent<TextMeshProUGUI>();
                ktTmp.enableAutoSizing = true;
                ktTmp.fontSizeMin = 10f;
                ktTmp.fontSizeMax = 15f;
                ktTmp.alignment = TextAlignmentOptions.Center;
                ktTmp.color = Tema.AnaYazi;
                ktTmp.text = "<b>KABUL ET\n<size=12>Bahaddin Uman ile görüşmeye git</size></b>";

                // Kabul Etme (Öldürülürsün)
                GameObject redGo = new GameObject("Button_BahaddinReddet", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                redGo.transform.SetParent(bahaddinTelefonPaneli.transform, false);
                var rRt = redGo.GetComponent<RectTransform>();
                rRt.anchorMin = new Vector2(0.5f, 0.5f);
                rRt.anchorMax = new Vector2(0.5f, 0.5f);
                rRt.pivot = new Vector2(0.5f, 0.5f);
                rRt.anchoredPosition = new Vector2(175f, -105f);
                rRt.sizeDelta = new Vector2(315f, 76f);

                var rImg = redGo.GetComponent<Image>();
                rImg.color = new Color(0.58f, 0.14f, 0.14f, 1f);

                GameObject rTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                rTxtGo.transform.SetParent(redGo.transform, false);
                var rtRt = rTxtGo.GetComponent<RectTransform>();
                rtRt.anchorMin = Vector2.zero;
                rtRt.anchorMax = Vector2.one;
                rtRt.offsetMin = new Vector2(8f, 6f);
                rtRt.offsetMax = new Vector2(-8f, -6f);

                var rtTmp = rTxtGo.GetComponent<TextMeshProUGUI>();
                rtTmp.enableAutoSizing = true;
                rtTmp.fontSizeMin = 10f;
                rtTmp.fontSizeMax = 15f;
                rtTmp.alignment = TextAlignmentOptions.Center;
                rtTmp.color = Tema.AnaYazi;
                rtTmp.text = "<b>KABUL ETME\n<size=12>Telefonu yüzüne kapat</size></b>";
            }
        }
        if (bahaddinTelefonPaneli != null)
        {
            Transform kT = bahaddinTelefonPaneli.transform.Find("Button_BahaddinKabul");
            if (kT != null)
            {
                Button kb = kT.GetComponent<Button>();
                kb.onClick = new Button.ButtonClickedEvent();
                kb.onClick.AddListener(BahaddinUmanAramasiniKabulEt);
            }
            Transform rT = bahaddinTelefonPaneli.transform.Find("Button_BahaddinReddet");
            if (rT != null)
            {
                Button rb = rT.GetComponent<Button>();
                rb.onClick = new Button.ButtonClickedEvent();
                rb.onClick.AddListener(BahaddinUmanAramasiniReddet);
            }
        }

        // 3) BAHADDİN UMAN GÖRÜŞME & PAZARLIK PANELİ (Her 4 günde 1 yeni hedef + Tutar & Yüzde Pazarlığı)
        if (bahaddinGorusmePaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Bahaddin_Gorusme_Paneli");
            if (mevcut != null)
            {
                bahaddinGorusmePaneli = mevcut.gameObject;
            }
            else
            {
                bahaddinGorusmePaneli = new GameObject("Bahaddin_Gorusme_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                bahaddinGorusmePaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var rt = bahaddinGorusmePaneli.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(760f, 385f);

                var img = bahaddinGorusmePaneli.GetComponent<Image>();
                Tema.PanelStili2(img.gameObject);

                // Başlık
                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(bahaddinGorusmePaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(0f, 155f);
                bRt.sizeDelta = new Vector2(720f, 38f);

                var bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true;
                bTmp.fontSizeMin = 13f;
                bTmp.fontSizeMax = 21f;
                bTmp.alignment = TextAlignmentOptions.Center;
                bTmp.color = new Color(1f, 0.72f, 0.25f, 1f);
                bTmp.text = "<b>* BAHADDİN UMAN İLE GÖRÜŞME & PAZARLIK MASASI *</b>";

                // Görüşme Metni
                GameObject gorusmeGo = new GameObject("Gorusme_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                gorusmeGo.transform.SetParent(bahaddinGorusmePaneli.transform, false);
                var gRt = gorusmeGo.GetComponent<RectTransform>();
                gRt.anchorMin = new Vector2(0.5f, 0.5f);
                gRt.anchorMax = new Vector2(0.5f, 0.5f);
                gRt.pivot = new Vector2(0.5f, 0.5f);
                gRt.anchoredPosition = new Vector2(0f, 70f);
                gRt.sizeDelta = new Vector2(710f, 115f);

                bahaddinGorusmeText = gorusmeGo.GetComponent<TextMeshProUGUI>();
                bahaddinGorusmeText.enableAutoSizing = true;
                bahaddinGorusmeText.fontSizeMin = 10f;
                bahaddinGorusmeText.fontSizeMax = 14.5f;
                bahaddinGorusmeText.alignment = TextAlignmentOptions.Center;
                bahaddinGorusmeText.color = Tema.AnaYazi;

                // Pazarlık Durum Metni
                GameObject pazarlikDurumGo = new GameObject("Pazarlik_Durum_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                pazarlikDurumGo.transform.SetParent(bahaddinGorusmePaneli.transform, false);
                var pdRt = pazarlikDurumGo.GetComponent<RectTransform>();
                pdRt.anchorMin = new Vector2(0.5f, 0.5f);
                pdRt.anchorMax = new Vector2(0.5f, 0.5f);
                pdRt.pivot = new Vector2(0.5f, 0.5f);
                pdRt.anchoredPosition = new Vector2(0f, -15f);
                pdRt.sizeDelta = new Vector2(700f, 44f);

                bahaddinPazarlikDurumText = pazarlikDurumGo.GetComponent<TextMeshProUGUI>();
                bahaddinPazarlikDurumText.enableAutoSizing = true;
                bahaddinPazarlikDurumText.fontSizeMin = 10f;
                bahaddinPazarlikDurumText.fontSizeMax = 14f;
                bahaddinPazarlikDurumText.alignment = TextAlignmentOptions.Center;
                bahaddinPazarlikDurumText.color = new Color(0.95f, 0.85f, 0.45f, 1f);

                // Tutar & Yüzde Ayar Butonları (Kolay ve hatasız UI: Input yerine -/+ butonları ve hızlı pazarlık seçenekleri)
                string[] btnAdlari = { "Btn_TutarAzalt", "Btn_TutarArtir", "Btn_YuzdeAzalt", "Btn_YuzdeArtir", "Btn_PazarlikTeklifEt" };
                string[] btnYazilari = { "<b>- 5.000 TL</b>", "<b>+ 5.000 TL</b>", "<b>Payım -%5</b>", "<b>Payım +%5</b>", "<b>-> TEKLİFİ SUN VE ANLAŞ!</b>" };
                Vector2[] btnPoslar = {
                    new Vector2(-245f, -75f), new Vector2(-115f, -75f),
                    new Vector2(115f, -75f), new Vector2(245f, -75f),
                    new Vector2(0f, -142f)
                };
                Vector2[] btnBoyutlar = {
                    new Vector2(120f, 38f), new Vector2(120f, 38f),
                    new Vector2(120f, 38f), new Vector2(120f, 38f),
                    new Vector2(360f, 46f)
                };
                Color[] btnRenkler = {
                    new Color(0.28f, 0.28f, 0.38f, 1f), new Color(0.28f, 0.38f, 0.28f, 1f),
                    new Color(0.28f, 0.28f, 0.38f, 1f), new Color(0.55f, 0.28f, 0.18f, 1f),
                    new Color(0.16f, 0.52f, 0.26f, 1f)
                };

                for (int i = 0; i < btnAdlari.Length; i++)
                {
                    GameObject bGo = new GameObject(btnAdlari[i], typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                    bGo.transform.SetParent(bahaddinGorusmePaneli.transform, false);
                    var brt = bGo.GetComponent<RectTransform>();
                    brt.anchorMin = new Vector2(0.5f, 0.5f);
                    brt.anchorMax = new Vector2(0.5f, 0.5f);
                    brt.pivot = new Vector2(0.5f, 0.5f);
                    brt.anchoredPosition = btnPoslar[i];
                    brt.sizeDelta = btnBoyutlar[i];

                    bGo.GetComponent<Image>().color = btnRenkler[i];

                    GameObject tGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                    tGo.transform.SetParent(bGo.transform, false);
                    var trt = tGo.GetComponent<RectTransform>();
                    trt.anchorMin = Vector2.zero;
                    trt.anchorMax = Vector2.one;
                    trt.offsetMin = new Vector2(4f, 2f);
                    trt.offsetMax = new Vector2(-4f, -2f);

                    var tTmp = tGo.GetComponent<TextMeshProUGUI>();
                    tTmp.enableAutoSizing = true;
                    tTmp.fontSizeMin = 9.5f;
                    tTmp.fontSizeMax = 14.5f;
                    tTmp.alignment = TextAlignmentOptions.Center;
                    tTmp.color = Tema.AnaYazi;
                    tTmp.text = btnYazilari[i];
                }
            }
        }

        if (bahaddinGorusmePaneli != null)
        {
            if (bahaddinGorusmeText == null)
            {
                Transform gt = bahaddinGorusmePaneli.transform.Find("Gorusme_Text");
                if (gt != null) bahaddinGorusmeText = gt.GetComponent<TMP_Text>();
            }
            if (bahaddinPazarlikDurumText == null)
            {
                Transform pt = bahaddinGorusmePaneli.transform.Find("Pazarlik_Durum_Text");
                if (pt != null) bahaddinPazarlikDurumText = pt.GetComponent<TMP_Text>();
            }

            Transform b1 = bahaddinGorusmePaneli.transform.Find("Btn_TutarAzalt");
            if (b1 != null) { var b = b1.GetComponent<Button>(); b.onClick = new Button.ButtonClickedEvent(); b.onClick.AddListener(() => BahaddinPazarlikTutarDegistir(-5000f)); }
            Transform b2 = bahaddinGorusmePaneli.transform.Find("Btn_TutarArtir");
            if (b2 != null) { var b = b2.GetComponent<Button>(); b.onClick = new Button.ButtonClickedEvent(); b.onClick.AddListener(() => BahaddinPazarlikTutarDegistir(5000f)); }
            Transform b3 = bahaddinGorusmePaneli.transform.Find("Btn_YuzdeAzalt");
            if (b3 != null) { var b = b3.GetComponent<Button>(); b.onClick = new Button.ButtonClickedEvent(); b.onClick.AddListener(() => BahaddinPazarlikYuzdeDegistir(-5)); }
            Transform b4 = bahaddinGorusmePaneli.transform.Find("Btn_YuzdeArtir");
            if (b4 != null) { var b = b4.GetComponent<Button>(); b.onClick = new Button.ButtonClickedEvent(); b.onClick.AddListener(() => BahaddinPazarlikYuzdeDegistir(5)); }
            Transform b5 = bahaddinGorusmePaneli.transform.Find("Btn_PazarlikTeklifEt");
            if (b5 != null) { var b = b5.GetComponent<Button>(); b.onClick = new Button.ButtonClickedEvent(); b.onClick.AddListener(BahaddinUmanPazarligiSun); }
        }

        // 4) KURBAN FOTOĞRAF / PROFİL KARTI BUTONU VE DETAYLI İSTİHBARAT DOSYASI PENCERESİ (Bahaddin Uman ve sonrası)
        if (kurbanPaneli != null && kurbanFotoButonuObjesi == null)
        {
            Transform mevcutFoto = kurbanPaneli.transform.Find("Button_KurbanFoto");
            if (mevcutFoto != null)
            {
                kurbanFotoButonuObjesi = mevcutFoto.gameObject;
            }
            else
            {
                kurbanFotoButonuObjesi = new GameObject("Button_KurbanFoto", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                kurbanFotoButonuObjesi.transform.SetParent(kurbanPaneli.transform, false);

                var fRt = kurbanFotoButonuObjesi.GetComponent<RectTransform>();
                fRt.anchorMin = new Vector2(0.5f, 0.5f);
                fRt.anchorMax = new Vector2(0.5f, 0.5f);
                fRt.pivot = new Vector2(0.5f, 0.5f);
                fRt.anchoredPosition = new Vector2(-335f, 15f);
                fRt.sizeDelta = new Vector2(118f, 118f);

                var fImg = kurbanFotoButonuObjesi.GetComponent<Image>();
                fImg.color = new Color(0.16f, 0.22f, 0.34f, 1f);

                GameObject fTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                fTxtGo.transform.SetParent(kurbanFotoButonuObjesi.transform, false);
                var ftRt = fTxtGo.GetComponent<RectTransform>();
                ftRt.anchorMin = Vector2.zero;
                ftRt.anchorMax = Vector2.one;
                ftRt.offsetMin = new Vector2(6f, 6f);
                ftRt.offsetMax = new Vector2(-6f, -6f);

                var ftTmp = fTxtGo.GetComponent<TextMeshProUGUI>();
                ftTmp.enableAutoSizing = true;
                ftTmp.fontSizeMin = 8.5f;
                ftTmp.fontSizeMax = 12.5f;
                ftTmp.alignment = TextAlignmentOptions.Center;
                ftTmp.color = Tema.AnaYazi;
                ftTmp.text = "<b>[HEDEF FOTO]\n\nProfili İncele\n(Tıkla)</b>";
            }
        }
        if (kurbanFotoButonuObjesi != null)
        {
            Button fb = kurbanFotoButonuObjesi.GetComponent<Button>();
            if (fb != null)
            {
                fb.onClick = new Button.ButtonClickedEvent();
                fb.onClick.AddListener(() => KurbanProfilPenceresiniAcKapat(true));
            }
            kurbanFotoButonuObjesi.SetActive(bahaddinUmanAnlasmali && suankiKurban != null);
        }

        if (kurbanProfilPaneli == null)
        {
            Transform mevcutProfil = oyunIciGrubu.transform.Find("Kurban_Profil_Paneli");
            if (mevcutProfil != null)
            {
                kurbanProfilPaneli = mevcutProfil.gameObject;
            }
            else
            {
                kurbanProfilPaneli = new GameObject("Kurban_Profil_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                kurbanProfilPaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var pRt = kurbanProfilPaneli.GetComponent<RectTransform>();
                pRt.anchorMin = new Vector2(0.5f, 0.5f);
                pRt.anchorMax = new Vector2(0.5f, 0.5f);
                pRt.pivot = new Vector2(0.5f, 0.5f);
                pRt.anchoredPosition = Vector2.zero;
                pRt.sizeDelta = new Vector2(740f, 380f);

                Tema.PanelStili2(kurbanProfilPaneli);

                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(kurbanProfilPaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(0f, 152f);
                bRt.sizeDelta = new Vector2(680f, 36f);

                var bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true;
                bTmp.fontSizeMin = 13f;
                bTmp.fontSizeMax = 20f;
                bTmp.alignment = TextAlignmentOptions.Center;
                bTmp.color = new Color(0.45f, 0.85f, 1f, 1f);
                bTmp.text = "<b>[GİZLİ İSTİHBARAT DOSYASI] KURBAN DETAYLI BİLGİLERİ</b>";

                GameObject detayGo = new GameObject("Detay_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                detayGo.transform.SetParent(kurbanProfilPaneli.transform, false);
                var dRt = detayGo.GetComponent<RectTransform>();
                dRt.anchorMin = new Vector2(0.5f, 0.5f);
                dRt.anchorMax = new Vector2(0.5f, 0.5f);
                dRt.pivot = new Vector2(0.5f, 0.5f);
                dRt.anchoredPosition = new Vector2(0f, 10f);
                dRt.sizeDelta = new Vector2(680f, 225f);

                kurbanProfilDetayText = detayGo.GetComponent<TextMeshProUGUI>();
                kurbanProfilDetayText.enableAutoSizing = true;
                kurbanProfilDetayText.fontSizeMin = 10.5f;
                kurbanProfilDetayText.fontSizeMax = 14.5f;
                kurbanProfilDetayText.alignment = TextAlignmentOptions.TopLeft;
                kurbanProfilDetayText.color = Tema.AnaYazi;

                GameObject kapatGo = new GameObject("Button_ProfilKapat", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                kapatGo.transform.SetParent(kurbanProfilPaneli.transform, false);
                var kpRt = kapatGo.GetComponent<RectTransform>();
                kpRt.anchorMin = new Vector2(0.5f, 0.5f);
                kpRt.anchorMax = new Vector2(0.5f, 0.5f);
                kpRt.pivot = new Vector2(0.5f, 0.5f);
                kpRt.anchoredPosition = new Vector2(0f, -148f);
                kpRt.sizeDelta = new Vector2(240f, 38f);

                kapatGo.GetComponent<Image>().color = new Color(0.55f, 0.16f, 0.16f, 1f);

                GameObject kpTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                kpTxtGo.transform.SetParent(kapatGo.transform, false);
                var kptRt = kpTxtGo.GetComponent<RectTransform>();
                kptRt.anchorMin = Vector2.zero;
                kptRt.anchorMax = Vector2.one;
                kptRt.offsetMin = Vector2.zero;
                kptRt.offsetMax = Vector2.zero;

                var kptTmp = kpTxtGo.GetComponent<TextMeshProUGUI>();
                kptTmp.enableAutoSizing = true;
                kptTmp.fontSizeMin = 10f;
                kptTmp.fontSizeMax = 14f;
                kptTmp.alignment = TextAlignmentOptions.Center;
                kptTmp.color = Tema.AnaYazi;
                kptTmp.text = "<b>DOSYAYI KAPAT</b>";
            }
        }
        if (kurbanProfilPaneli != null)
        {
            if (kurbanProfilDetayText == null)
            {
                Transform dt = kurbanProfilPaneli.transform.Find("Detay_Text");
                if (dt != null) kurbanProfilDetayText = dt.GetComponent<TMP_Text>();
            }
            Transform kt = kurbanProfilPaneli.transform.Find("Button_ProfilKapat");
            if (kt != null)
            {
                Button kb = kt.GetComponent<Button>();
                kb.onClick = new Button.ButtonClickedEvent();
                kb.onClick.AddListener(() => KurbanProfilPenceresiniAcKapat(false));
            }
        }
    }

    public void KurbanFotoButonunuGuncelle()
    {
        if (kurbanFotoButonuObjesi == null || suankiKurban == null) return;
        TMP_Text tmp = kurbanFotoButonuObjesi.GetComponentInChildren<TMP_Text>();
        if (tmp != null)
        {
            string kisaAd = suankiKurban.kurbanTanimi.Split('(')[0].Trim();
            tmp.text = "<b><color=#FFB000>[FOTOĞRAF]</color>\n\n" + kisaAd + "\n\n<color=#33FF66>[Detaylı Bilgi]</color></b>";
        }
    }

    public void KurbanProfilPenceresiniAcKapat(bool ac)
    {
        UcuncuSeviyePanelleriniHazirla();
        if (kurbanProfilPaneli == null) return;

        if (ac)
        {
            if (suankiKurban != null && kurbanProfilDetayText != null)
            {
                string detay = !string.IsNullOrEmpty(suankiKurban.detayliIstihbarat)
                    ? suankiKurban.detayliIstihbarat
                    : "<b>İsim / Ünvan:</b> " + suankiKurban.kurbanTanimi + "\n" +
                      "<b>Gözlem Notu:</b> " + suankiKurban.hikayeNotu;
                kurbanProfilDetayText.text = detay;
            }
            kurbanProfilPaneli.transform.SetAsLastSibling();
            kurbanProfilPaneli.SetActive(true);
        }
        else
        {
            kurbanProfilPaneli.SetActive(false);
        }
    }

    // Bahaddin Uman ve sonrası için: Çok ince detay yakalama gerektiren, birbirine aşırı yakın 3 şıklı uzman seviye diyalog + örtük istihbarat dosyası üretir!
    private KurbanVerisi UzmanSeviyeKurbanUret(string yeniTanim, int senaryoIndex)
    {
        int s = Mathf.Abs(senaryoIndex) % 5;

        if (s == 0)
        {
            return new KurbanVerisi {
                kurbanTanimi = yeniTanim,
                baslangicCumlesi = "Buyrun, şirket yönetim toplantısından yeni çıktım, kiminle görüşüyorum?",
                dogruRiskSeviyesi = 2,
                temelOdul = 55000f,
                hikayeNotu = "Uluslararası fon yatırımları yapan seçici iş insanı.",
                detayliIstihbarat =
                    "<b>Adı / Ünvanı:</b> " + yeniTanim + "\n" +
                    "<b>Eğitim & Kariyer:</b> 2004 yılında Lozan'da işletme yüksek lisansı yaptı; uzun yıllar Frankfurt ve Lüksemburg merkezli finans çevreleriyle çalıştı.\n" +
                    "<b>Finansal Alışkanlıklar:</b> Klasik yerel banka mevduatlarını enflasyonist bulur; geçen yıl Cenevre'deki bir şube çalışanıyla yaşadığı gizlilik krizi sonrası tüm portföyünü yalnızca <b>Lüksemburg SICAV</b> yapısına taşıdı ve şube içi yüz yüze evrak trafiğinden kaçınır.\n" +
                    "<b>Güncel Sosyal Gözlem:</b> Hafta sonları golf kulübünde vakit geçirir, aile içi ortak hesap yerine tamamen şahsi tek-imzalı dijital yetkiyle işlem yapmayı tercih eder. Şirket avukatı bu hafta yurt dışında seminerdedir.",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Buyrun, oldukça yoğun bir gündeyim. Hangi kurumdan ve tam olarak hangi portföy için arıyorsunuz?",
                        "Cenevre Özel Bankacılık biriminden arıyoruz; İsviçre saklama hesabınızdaki yıllık temettü dağıtımı için onayınız gerekiyor.",
                        "Lüksemburg SICAV Saklama Masası'ndan arıyoruz; bireysel fon havuzunuzdaki çapraz kur arbitrajı için teyit gerekiyor.",
                        "Frankfurt Kurumsal Kredi Masası'ndan arıyoruz; şirket ortak hesabınızdaki ticari kredi limitiniz için onay gerekiyor.", 2,
                        "Lüksemburg SICAV masası mı? Evet, Cenevre'yi geçen yıl kapattım. Nedir acil olan konu?",
                        "Benim o kurumla veya ortak hesapla aktif bir işlemim yok, kayıtlarınız eski. İyi günler!"),
                    AsamaOlustur("Arbitraj detayına girmeden önce sorayım: Bu işlemin evraklarını yerel şubemize mi gönderdiniz, nasıl ilerleyeceğiz?",
                        "Prosedür gereği tüm sözleşmeleri ıslak imza için yarın sabah İstanbul merkez şubemize kuryeyle yönlendirdik.",
                        "Gizlilik tercihiniz gereği yerel şubeye hiç girmeden şahsi tek-imzalı dijital saklama ekranınızdan onay alacağız.",
                        "Şirket hukuk müşavirinize ve eş-imza yetkili ortağınıza ön bilgi ilettik, yarın ortak imza bekliyoruz.", 2,
                        "Güzel, yerel şube ve üçüncü kişilerle uğraşmak istemiyorum. Detayı anlatın.",
                        "Şubeye veya başkalarına evrak gittiğini duyduğum an o fonla işim biter. Kapatıyorum!"),
                    AsamaOlustur("Peki bu çapraz kur arbitrajı bana yıllık ne kadar getiri sağlıyor ve likidite kilidi ne kadar sürüyor?",
                        "Yıllık net %18 Euro getiri sunuyor, ancak anaparanız yirmi dört ay vadeli havuzda kilitli kalıyor.",
                        "Haftalık %120 garanti getiri sunuyor, paranızı yatırdığınız günün ertesi sabahı nakit kuryeyle kapınıza getiriyoruz.",
                        "Avrupa tahvil makasından çeyreklik %14,5 Euro getiri sunuyor ve fon dilediğiniz gün nakde dönebiliyor.", 3,
                        "Çeyreklik %14,5 Euro bazlı ve likit olması mantıklı. Peki neden acil aradınız?",
                        "24 ay kilitli fona girmem, haftalık %120 gibi saçmalıklara da inanmam! Kapatıyorum!"),
                    AsamaOlustur("Anladım, şu an golf kulübünden çıkmak üzereyim. Şirket avukatım haftaya dönünce sözleşmeye bir göz atsın, olmaz mı?",
                        "Elbette, avukatınız seminerden dönene kadar işlemi on gün donduralım, döndüğünde şubede birlikte imzalarsınız.",
                        "Çeyrek kapanış bu akşam bitiyor; avukatınız yurt dışındayken sizin tek-imzalı yetkinizle kotayı şimdi kilitleyebiliriz.",
                        "Avukatınızın yazılı onayı olmadan Lüksemburg fonlarında işlem yapılamıyor, kendisini şimdi konferansa bağlayıp soralım.", 2,
                        "Doğru, bireysel yetki bende zaten, haftaya kalırsa çeyrek kotası kaçar.",
                        "Tamam o zaman haftaya avukatım dönünce bakarız, şimdi acelem yok."),
                    AsamaOlustur("Pekala, bireysel saklama ekranımı açtım. Bu çeyrek kotasını kilitlemek için neyi onaylamam gerekiyor?",
                        "Lüksemburg Clearstream takas havuzu için tek seferlik geri iadeli likidite provizyon tutarını onaylamanız yeterli.",
                        "Kredi kartınızın ön ve arka yüz fotoğrafını WhatsApp hattımıza iletip kart şifrenizi okumanız yeterli.",
                        "Hesabınızdaki tüm bakiyeyi sıfırlayıp yerel şahsi bir IBAN numarasına açıklama yazmadan havale etmeniz yeterli.", 1,
                        "Clearstream likidite provizyonuysa prosedürü biliyorum, hemen onaylıyorum.",
                        "WhatsApp'tan kart fotoğrafı veya şahsi IBAN mı?! Kimi kandırıyorsunuz siz!")
                }
            };
        }
        else if (s == 1)
        {
            return new KurbanVerisi {
                kurbanTanimi = yeniTanim,
                baslangicCumlesi = "Buyrun, ihracat yükleme raporlarını kontrol ediyordum, kim arıyor?",
                dogruRiskSeviyesi = 3,
                temelOdul = 60000f,
                hikayeNotu = "Avrupa'ya düzenli sanayi ihracatı yapan titiz işletme sahibi.",
                detayliIstihbarat =
                    "<b>Adı / Ünvanı:</b> " + yeniTanim + "\n" +
                    "<b>Ticari Profil:</b> 18 yıldır otomotiv yan sanayi parçaları üretiyor; cirosunun %85'ini Almanya'daki ana fabrikalara <b>Hamburg Limanı</b> üzerinden yaptığı haftalık sevkiyatlardan elde ediyor.\n" +
                    "<b>Operasyonel Hassasiyet:</b> Geçen çeyrekte Avrupa Birliği'nin yeni <b>Karbon Sınır Vergisi (CBAM)</b> ve <b>EUR.1 dolaşım belgesi</b> uyumu nedeniyle bir sevkiyatı 4 gün gümrükte bekledi ve ciddi gecikme cezası ödedi.\n" +
                    "<b>Kişisel Not:</b> Muhasebe departmanıyla arası son dönemde rapor gecikmeleri yüzünden gergin; büyük krizleri doğrudan kendisi çözmeyi sever, basına veya müşterilerine aksaklık yansımasından nefret eder.",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Buyrun, haftalık sevkiyat listesinin başındayım. Hangi gümrük birimi ve hangi sevkiyatla ilgili arıyorsunuz?",
                        "Rotterdam Limanı İthalat Masası'ndan arıyoruz; Uzak Doğu ham madde konteynerlerinizde eksik beyan tespit edildi.",
                        "Hamburg Limanı AB Uyum Masası'ndan arıyoruz; Almanya sevkiyatınızın CBAM karbon beyanında uyumsuzluk tespit edildi.",
                        "Mersin Serbest Bölge Müdürlüğü'nden arıyoruz; Orta Doğu tarım ihracatınızdaki sağlık sertifikasında eksiklik tespit edildi.", 2,
                        "Hamburg Limanı ve CBAM karbon beyanı mı?! Geçen çeyrek de başımız yanmıştı, tam olarak ne çıktı?",
                        "Biz Rotterdam'a veya Orta Doğu'ya sevkiyat yapmıyoruz, yanlış firmayı aradınız!"),
                    AsamaOlustur("Geçen sefer de 4 gün gecikme yedik! Bu uyumsuzluk tam olarak hangi belgeden kaynaklanıyor?",
                        "Sevkiyatınızdaki EUR.1 dolaşım belgesi ile CBAM emisyon raporundaki menşei kodları örtüşmediği için bekletiliyor.",
                        "Tır şoförlerinizin uluslararası sürücü belgelerinin geçerlilik süresi dolduğu için araçlar sınırda parka çekildi.",
                        "Fabrikanızın yerel belediye çevre temizlik vergisi ödenmediği için ihracat lisansınız geçici olarak durduruldu.", 1,
                        "EUR.1 ile CBAM menşei kodu mu örtüşmemiş?! Yine muhasebenin dikkatsizliği! Ne olacak şimdi?",
                        "Biz deniz yoluyla Hamburg'a çalışıyoruz, belediye vergisiyle gümrük kırmızı hattının ne alakası var!"),
                    AsamaOlustur("Almanya'daki ana fabrika üretim bandı durursa bana milyonluk gecikme faturası keser! Nasıl çıkaracağız kırmızı hattan?",
                        "Konteynerleri Türkiye'ye geri çağırıp fabrikada yeniden ambalajlayarak gelecek ayki ilk gemiye yüklemeniz gerekiyor.",
                        "Almanya'daki alıcı firmanın satın alma müdürünü arayıp sevkiyatın on gün gecikeceğini resmen bildirmeniz gerekiyor.",
                        "AB Geçici Karbon Telafi Sertifikası düzenleyip geçici teminat tanımlarsak konteynerler bugün yeşil hatta geçiyor.", 3,
                        "Geçici karbon telafi sertifikası mı? Alıcı firmaya hiç yansıtmadan bugün yeşil hatta geçecekse hemen yapalım!",
                        "Alıcı firmaya gecikme bildirirsem sözleşmemi feshederler, geri çağırmak da imkansız!"),
                    AsamaOlustur("Tamam hemen şirket muhasebesine haber vereyim de resmi gümrük müşavirimizle bu teminatı yatırsınlar?",
                        "Hata muhasebeden kaynaklandığı için gecikme olmadan şahsi patron yetkili hesabınızdan AB Takas Havuzuna geçmelisiniz.",
                        "Evet, muhasebeciniz tüm defterleri toplayıp yarın sabah Vergi Dairesi müdürüyle görüşerek resmi dilekçe versin.",
                        "Önce Almanya Ticaret Ataşeliği'nden randevu alıp üç hafta sonraki karbon kuruluna bizzat katılmanız gerekiyor.", 1,
                        "Muhasebeye zaten güvenim kalmadı, gecikme olmasın diye kendim hallediyorum hemen.",
                        "3 hafta bekleyemem, muhasebecim vergi dairesine giderse iş büyür! Kapatıyorum!"),
                    AsamaOlustur("Mobil bankacılık ekranındayım, Hamburg'daki konteynerler için CBAM geçici karbon teminatını şimdi onaylıyorum.",
                        "Teminatı ödeseniz bile konteynerleriniz tedbir amaçlı on beş gün Hamburg antreposunda mühürlü kalacaktır.",
                        "CBAM geçiş kodunu Hamburg sistemine işledim; şimdi teminatı onayladığınız an konteynerler serbest kalacaktır.",
                        "Onaylamadan önce Almanya'daki ana fabrikanın genel müdüründen ıslak imzalı kefalet mektubu alıp fakslayın.", 2,
                        "Harika, kod işlendiyse hemen onaylıyorum, alıcıya zamanında yetişsin!",
                        "15 gün mühürlü kalacaksa veya alıcıdan kefalet istenecekse ne anlamı kaldı, iptal!")
                }
            };
        }
        else if (s == 2)
        {
            return new KurbanVerisi {
                kurbanTanimi = yeniTanim,
                baslangicCumlesi = "Buyrun, sağlık grubumuzun yönetim katındayım, kimsiniz?",
                dogruRiskSeviyesi = 2,
                temelOdul = 58000f,
                hikayeNotu = "Sağlık turizmi odaklı özel hastane zinciri yöneticisi.",
                detayliIstihbarat =
                    "<b>Adı / Ünvanı:</b> " + yeniTanim + "\n" +
                    "<b>Kurumsal Yapı:</b> İstanbul'da 3 şubeli özel sağlık grubunun başındaki isim. Gelirinin büyük bölümü <b>Kuveyt ve Katar</b> kaynaklı VIP sağlık turizmi hastalarından oluşuyor.\n" +
                    "<b>Kritik Takvim:</b> Grubun uluslararası sigorta anlaşmalarının devamı için hayati önem taşıyan <b>JCI (Joint Commission International)</b> akreditasyon yenileme dönemi bu hafta sona eriyor.\n" +
                    "<b>Yönetim Tarzı:</b> Rakip sağlık gruplarına karşı aşırı rekabetçi; akreditasyon puanının düşmesi veya VIP sigorta havuzundan çıkarılma ihtimalini en büyük ticari tehdit olarak görüyor.",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Buyrun, oldukça yoğun bir yönetim programındayım. Hangi uluslararası kurum adına arıyorsunuz?",
                        "Avrupa Diş Protez Birliği'nden arıyoruz; diş kliniği laboratuvarınız için indirimli malzeme teklifimiz var.",
                        "JCI Akreditasyon ve Körfez Sigorta Havuzu'ndan arıyoruz; yenileme dosyanızda kritik eksiklik tespit edildi.",
                        "İlçe Sağlık Müdürlüğü arşivinden arıyoruz; geçen yılki personel yemekhane listelerinizde tarih eksikliği var.", 2,
                        "JCI Akreditasyon ve Körfez Sigorta Havuzu mu?! Tam da yenileme haftasındayız, nedir sorun?",
                        "Yemekhane listesi veya malzeme teklifiyle yönetim katını meşgul etmeyin lütfen!"),
                    AsamaOlustur("Tüm ameliyathane standartlarımız eksiksizdi! Körfez sigorta havuzuyla ilgili ne gibi bir risk oluştu?",
                        "JCI yenileme puanınız 94'te kaldığı için Kuveyt ve Katar VIP anlaşmanız askıya alınıyor.",
                        "Hastanenizin otopark kapasitesi yetersiz bulunduğu için vale hizmetleriniz bir hafta süreyle durduruluyor.",
                        "İngiltere devlet sağlık sistemi NHS ile yaptığınız ücretsiz acil servis protokolünüz iptal ediliyor.", 1,
                        "Kuveyt ve Katar VIP anlaşması askıya mı alınıyor?! Tüm ciromuz o havuzdan geliyor!",
                        "Otopark veya İngiltere NHS ile bizim işimiz yok, kayıtlarda yanlışlık olmalı!"),
                    AsamaOlustur("Körfez sigorta havuzundan çıkarsak rakip hastane grubu tüm VIP hastalarımızı kapar! Bunu nasıl düzeltiriz?",
                        "Önümüzdeki altı ay yurt dışından hasta kabul etmeyip yeniden değerlendirme kurulu sırasına girin.",
                        "Kuveyt ve Katar büyükelçiliklerine resmi yazı yazıp akreditasyon puanınızın düştüğünü şeffafça hemen bildirin.",
                        "Eksik altı puanı JCI Dijital Hasta Güvenliği modülüyle bugün tamamlayıp VIP havuzda kalın.", 3,
                        "Fast-Track Dijital Hasta Güvenliği Modülü mü? Bugün 100 puana çıkıp havuzda kalacaksak hemen yapalım!",
                        "6 ay hasta kabul etmemek veya elçiliğe puan düştü demek kliniğin sonu olur!"),
                    AsamaOlustur("Peki bu Fast-Track modülünü hastanenin kalite direktörüne devredeyim, haftaya inceleyip onaylasın mı?",
                        "Evet, kalite direktörünüz iki hafta içinde teknik şartnameyi okuyup yönetim kuruluna sunsun, bekleriz.",
                        "Körfez VIP listesi bu gece güncelleniyor; haftaya kalırsa kontenjanınız Nişantaşı'ndaki rakip gruba aktarılır.",
                        "Kalite direktörünüzün Şikago'daki genel merkeze bizzat uçup on günlük yazılı sınava girmesi gerekiyor.", 2,
                        "Rakip sağlık grubuna kontenjan mı aktarılacak?! Asla izin vermem, hemen bugün bitirelim!",
                        "2 hafta vaktimiz varsa veya Şikago'ya uçulacaksa ben kalite direktörüne bırakayım..."),
                    AsamaOlustur("Yönetim kurulu yetkili ekranımı açtım, Fast-Track akreditasyon kaydını tamamlamak için neyi onaylıyorum?",
                        "JCI Fast-Track Denetim ve Körfez Havuz Teminat harcını onayladığınız an sertifikanız yenileniyor.",
                        "Hastane başhekimliğinin tüm yetkilerini devredip kliniğin tapusunu teminat olarak sisteme yüklemeniz gerekiyor.",
                        "Onaylamadan önce tüm doktorlarınızın diplomalarını noter onaylı Arapçaya çevirtip kargolamanız şart koşuluyor.", 1,
                        "Denetim ve havuz teminat harcıysa hemen onaylıyorum, Körfez listesinde kalalım!",
                        "Hastane tapusunu devretmek veya noter çevirisi mi?! Kapatıyorum telefonu!")
                }
            };
        }
        else if (s == 3)
        {
            return new KurbanVerisi {
                kurbanTanimi = yeniTanim,
                baslangicCumlesi = "Buyrun, özel koleksiyon odamdayım, kiminle görüşüyorum?",
                dogruRiskSeviyesi = 1,
                temelOdul = 52000f,
                hikayeNotu = "Nadir İsviçre saatleri ve kapalı müzayedelerle ilgilenen koleksiyoner.",
                detayliIstihbarat =
                    "<b>Adı / Ünvanı:</b> " + yeniTanim + "\n" +
                    "<b>İlgi Alanı:</b> Son 10 yıldır yalnızca üretimden kalkmış nadir İsviçre saatlerine yatırım yapıyor. Özellikle <b>Patek Philippe Ref. 2499</b> serisini koleksiyonunun eksik parçası olarak görüyor.\n" +
                    "<b>Satın Alma Kriteri:</b> Sertifikasız veya <b>Cenevre Fabrika Arşiv Özeti (Extract from the Archives)</b> bulunmayan hiçbir saate bakmaz.\n" +
                    "<b>Gizlilik Hassasiyeti:</b> Basında ve vergi çevrelerinde servetiyle gündeme gelmekten hoşlanmaz; bu yüzden müzayedelere asla salonda değil, yalnızca <b>anonim kapalı teklif / telefon pey</b> sistemiyle katılır.",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Buyrun, nadir parçalarla ilgili değilse vaktim yok. Nereden arıyorsunuz?",
                        "Cenevre Saat Müzayede Masası'ndan arıyoruz; kasadan çıkan Patek Philippe Ref. 2499 için davetlisiniz.",
                        "İstanbul AVM Saat Mağazası'ndan arıyoruz; yeni sezon seri üretim spor saatlerimizde indirim başladı.",
                        "Antika Mobilya Ekspertiz Ofisi'nden arıyoruz; salonunuz için on dokuzuncu yüzyıl koltuk takımı geldi.", 1,
                        "Patek Philippe Ref. 2499 mu?! Yıllardır koleksiyonumda eksik olan tek parça! Detay verin!",
                        "Seri üretim spor saatle veya koltuk takımıyla vaktimi harcamayın!"),
                    AsamaOlustur("Ref. 2499 piyasada çok taklidi olan bir modeldir. Bu parçanın belgeleri tam olarak nedir?",
                        "Saatin kutusu ve belgeleri maalesef kayıp, ancak kadranındaki yazıdan orijinal olduğu gözle anlaşılıyor.",
                        "1968 tarihli orijinal Cenevre Fabrika Arşiv Özeti ve seri numarası tescili eksiksiz mevcut.",
                        "Yerel bir kuyumcu ustasının geçen hafta el yazısıyla düzenlediği garanti kağıdı yanında verilecek.", 2,
                        "Cenevre Fabrika Arşiv Özeti mevcutsa tam aradığım kondisyonda! Müzayede nasıl işliyor?",
                        "Arşiv Özeti olmayan veya el yazısı kağıtlı saate tek kuruş vermem!"),
                    AsamaOlustur("Müzayedeye katılmak istiyorum ama adımın basında veya salonda geçmesini kesinlikle istemiyorum.",
                        "Kurallar gereği Cenevre'deki salona bizzat gelip kameralar önünde el kaldırarak teklif vermeniz gerekiyor.",
                        "Merak etmeyin, satın aldığınızda dergimizde tam sayfa fotoğrafınız ve servet bilginizle röportaj yayınlayacağız.",
                        "Tamamen anonim kapalı teklif ve şifreli telefon pey protokolümüzle kimliğiniz gizli tutularak ayrılacak.", 3,
                        "Anonim kapalı teklif ve şifreli telefon pey sistemi tam benim çalışma şeklim.",
                        "Kameralar önünde veya dergide ismimin çıkacağı hiçbir müzayedeye katılmam!"),
                    AsamaOlustur("Fiyatı makul görünüyor. Peki bu özel parçaya benden başka talip olan koleksiyoner var mı?",
                        "Kimse ilgilenmiyor, isterseniz üç ay boyunca düşünüp karar verdiğinizde bize rahatça geri dönebilirsiniz.",
                        "Monako'dan bir koleksiyoner teklifini iletti; ön blokaj peyini on dakikada onaylarsanız dosya kilitlenir.",
                        "Saati on koleksiyoner arasında ortak hisseye böldük, her ay sırayla üç gün takacaksınız.", 2,
                        "Monako'daki koleksiyoner mi?! O saati 10 yıldır arıyorum, kimseye bırakmam!",
                        "Ortak saat mi takacağım?! 3 ay vaktimiz varsa acelem yok o zaman."),
                    AsamaOlustur("Özel bankacılık ekranım açık, Cenevre kapalı müzayede blokaj peyini hemen onaylıyorum.",
                        "Anonim pey kodunuzu ve Cenevre Arşiv tescilini kilitledim; şimdi blokaj teminat tutarını onaylayın.",
                        "Parayı gönderdikten sonra saati teslim almak için gümrükte basının önünde devir töreni yapacağız.",
                        "Blokaj bedelini nakit zarfa koyup sokaktaki kuryemize kimlik fotokopinizle birlikte elden teslim edin.", 1,
                        "Anonim kodum hazırsa hemen onaylıyorum, Ref. 2499 sonunda koleksiyonuma giriyor!",
                        "Basın töreni veya sokakta zarfla nakit mi?! Dolandırıcı mısınız siz!")
                }
            };
        }
        else
        {
            return new KurbanVerisi {
                kurbanTanimi = yeniTanim,
                baslangicCumlesi = "Selam, yatırımcı sunumu hazırlığındayım, hangi fondan arıyorsunuz?",
                dogruRiskSeviyesi = 3,
                temelOdul = 62000f,
                hikayeNotu = "Seri-B yatırım turu arifesinde olan yüksek değerli teknoloji şirketi kurucusu.",
                detayliIstihbarat =
                    "<b>Adı / Ünvanı:</b> " + yeniTanim + "\n" +
                    "<b>Girişim Profili:</b> Kurduğu yapay zeka destekli finansal yazılım şirketi bu ay <b>Londra merkezli bir VC fonundan</b> 12 Milyon Dolarlık <b>Seri-B yatırım turunu</b> kapatmak üzere.\n" +
                    "<b>Teknik Detay:</b> Yatırım fonunun son aşama incelemesi (Due Diligence) neredeyse bitti; tek kalan nokta şirketin ana algoritmasının <b>EPO (Avrupa Patent Ofisi)</b> üzerindeki patent çakışma kontrolü.\n" +
                    "<b>Karakter Notu:</b> Yatırım turunun 1 hafta bile ertelenmesi nakit akışını zora sokacak. Rakiplerinin patent itirazı yapmasından çekiniyor ve süreci hızla kapatmaya odaklı.",
                seviye2Asamalari = new CokAdimliAsama[] {
                    AsamaOlustur("Selam, Seri-B kapanış haftasındayız oldukça yoğunum. Hangi kurumdan arıyorsunuz?",
                        "Ofis mobilyası tedarikçisinden arıyoruz; çalışma masalarınız için ergonomik sandalye kampanyamız yeni başladı.",
                        "Avrupa Patent Ofisi EPO Masası'ndan arıyoruz; ana algoritmanıza son dakika itirazı geldi.",
                        "Üniversite kariyer merkezinden arıyoruz; yaz dönemi için stajyer öğrenci alımı yapacak mısınız?", 2,
                        "EPO'dan son dakika patent itirazı mı?! Tam da Londra VC fonuyla Seri-B imzasından önce! Ne itirazı bu?",
                        "Stajyerle ofis sandalyesiyle Seri-B haftasında beni meşgul etmeyin lütfen!"),
                    AsamaOlustur("Due Diligence neredeyse bitmişti! Bu patent itirazı Londra'daki yatırım turumuzu etkiler mi?",
                        "İtiraz kayda düşerse Londra VC fonunun Due Diligence raporu kırmızı bayrak verip durur.",
                        "Hayır, yazılım patentleri Avrupa'da geçerli olmadığı için yatırım turunuzu hiçbir şekilde olumsuz etkilemez.",
                        "Sadece şirketinizin logosundaki mavi renk tonuyla ilgili küçük görsel benzerlik uyarısı sisteme düştü.", 1,
                        "Due Diligence kırmızı bayrak verirse 12 Milyon Dolarlık tur çöker! Kim yaptı bu itirazı, nasıl aşarız?",
                        "Etkilemiyorsa veya sadece logo rengiyse sorun yok, iyi çalışmalar!"),
                    AsamaOlustur("Yatırım turu 1 hafta bile ertelenirse nakit akışımız kilitlenir! Bu itirazı veri tabanına düşmeden çözebilir miyiz?",
                        "Londra'daki yatırımcıları arayıp algoritmanızın incelendiğini ve yatırım turunu altı ay ertelediğinizi hemen söyleyin.",
                        "Mevcut tüm yazılım kodlarınızı açık kaynak olarak internette yayınlayıp patent başvurusundan tamamen vazgeçin.",
                        "EPO Hızlandırılmış Öncelik Tescilini bugün aktive edip harcını yatırırsak itiraz kayda girmeden düşer.", 3,
                        "EPO Hızlandırılmış Öncelik Tescili (PACE-IP) mi?! Yatırımcılar hiç duymadan itiraz düşecekse harika!",
                        "Yatırımcılara erteleme demek veya kodu açık kaynak yapmak şirketi batırır!"),
                    AsamaOlustur("Harika! Şirketin patent vekiline mail atayım da haftaya Münih ofisiyle yazışıp başlatsın mı?",
                        "Öncelik penceresi dört saat sonra kapanıyor; haftaya kalırsa itiraz Due Diligence ekranına yansır.",
                        "Evet, Münih'e posta yoluyla evrak gönderin, dört ay sonra gelecek komisyon cevabını beklersiniz.",
                        "Patent vekilinizle birlikte Londra VC fonunun ortaklarına gidip bu itirazı masada birlikte tartışın.", 1,
                        "4 saat içinde sisteme işlenecekse vekili bekleyemem, kurucu yetkisiyle kendim hallediyorum!",
                        "4 ay bekleyeceksek veya yatırımcıyla tartışacaksak işin anlamı kalmaz."),
                    AsamaOlustur("Kurumsal bankacılık ekranım açık, PACE-IP hızlandırılmış öncelik tescili için neyi onaylıyorum?",
                        "EPO Hızlandırılmış İnceleme ve Patent Koruma Teminatını onayladığınız an temiz belgeniz hemen iletiliyor.",
                        "Şirketinizin yüzde elli bir kurucu hissesini teminat olarak avukatımızın şahsi hesabına devretmenizi istiyoruz.",
                        "Onaylamadan önce Londra VC fonundaki tüm yatırımcılardan noter onaylı kefalet imzası almanız gerekiyor.", 1,
                        "Temiz belge doğrudan Due Diligence sistemine gidecekse hemen onaylıyorum!",
                        "%51 hisse devri veya yatırımcı kefaleti mi?! Kimi kandırıyorsunuz siz!")
                }
            };
        }
    }
    private KurbanVerisi BenzersizYeniKurbanUret()
    {
        KurbanListesi20Hazirla();
        if (kullanilmisKurbanIsimleri == null)
            kullanilmisKurbanIsimleri = new System.Collections.Generic.HashSet<string>();

        // Diyalog şablonları olarak mevcut 20 adet 5'li diyalog zincirini kullan,
        // ancak her yeni kurbanın adını, yaşını ve meslek/ünvanını ASLA tekrar etmeyecek şekilde benzersiz oluştur!
        System.Collections.Generic.List<KurbanVerisi> sablonHavuzu = new System.Collections.Generic.List<KurbanVerisi>();
        if (kurbanListesiIlk10 != null)
            foreach (var item in kurbanListesiIlk10) if (item != null && item.seviye2Asamalari != null && item.seviye2Asamalari.Length >= 5) sablonHavuzu.Add(item);
        if (kurbanListesiYedek10 != null)
            foreach (var item in kurbanListesiYedek10) if (item != null && item.seviye2Asamalari != null && item.seviye2Asamalari.Length >= 5) sablonHavuzu.Add(item);

        if (sablonHavuzu.Count == 0)
        {
            KolayKurbanlariHazirla();
            if (kolayKurbanlar != null)
                foreach (var item in kolayKurbanlar) if (item != null && item.seviye2Asamalari != null && item.seviye2Asamalari.Length >= 5) sablonHavuzu.Add(item);
        }

        // Eğer şu ana kadar hiç kullanılmamış orijinal şablon varsa önce onu ver
        foreach (var s in sablonHavuzu)
        {
            if (s != null && s.seviye2Asamalari != null && s.seviye2Asamalari.Length >= 5 && !kullanilmisKurbanIsimleri.Contains(s.kurbanTanimi))
            {
                kullanilmisKurbanIsimleri.Add(s.kurbanTanimi);
                return s;
            }
        }

        // Tüm ilk şablonlar kullanıldıysa asla tekrar etmeyen yepyeni isim + meslek kombinasyonuyla üret
        string[] unvanlar = {
            "İnşaat Patronu", "Armatör", "Sanayici", "Plastik Cerrah", "Borsa Uzmanı",
            "Fabrikatör", "Kuyumcu", "Müzayede Sahibi", "Otel Zinciri Sahibi", "Lojistik Patronu",
            "Özel Hastane Sahibi", "Hukuk Bürosu Ortağı", "Gıda Toptancısı", "Yat Brokerı", "İhracatçı",
            "Teknoloji Yatırımcısı", "Antika Koleksiyoneri", "Enerji Şirketi CEO'su", "Madenci", "Medya Patronu"
        };
        string[] isimler = {
            "Orhan Bey", "Metin Bey", "Selçuk Bey", "Gökhan Bey", "Tuncay Bey",
            "Bülent Bey", "Haldun Bey", "Kürşat Bey", "Erkan Bey", "Ferhat Bey",
            "Sema Hanım", "Nalan Hanım", "Aylin Hanım", "Pınar Hanım", "Demet Hanım",
            "Zeynep Hanım", "Şebnem Hanım", "Füsun Hanım", "Ebru Hanım", "Gülşen Hanım",
            "Yalçın Bey", "Zafer Bey", "Rıfat Bey", "Doğan Bey", "Alper Bey",
            "Kamil Bey", "Nihat Bey", "Tarık Bey", "Saffet Bey", "Oktay Bey"
        };

        KurbanVerisi sablon = sablonHavuzu[benzersizKurbanSayaci % sablonHavuzu.Count];
        string yeniTanim = "";
        for (int deneme = 0; deneme < 200; deneme++)
        {
            benzersizKurbanSayaci++;
            string u = unvanlar[(benzersizKurbanSayaci * 3 + deneme) % unvanlar.Length];
            string ad = isimler[(benzersizKurbanSayaci * 7 + deneme) % isimler.Length];
            int yas = 32 + ((benzersizKurbanSayaci * 5 + deneme) % 34);
            string adayTanim = u + " " + ad + " (" + yas + ")";
            if (!kullanilmisKurbanIsimleri.Contains(adayTanim))
            {
                yeniTanim = adayTanim;
                break;
            }
        }
        if (string.IsNullOrEmpty(yeniTanim))
        {
            benzersizKurbanSayaci++;
            yeniTanim = "VIP Yatırımcı #" + benzersizKurbanSayaci + " (45)";
        }

        kullanilmisKurbanIsimleri.Add(yeniTanim);

        // Bahaddin Uman ve sonrasında: Çok daha ince detay yakalama gerektiren ve kurban fotoğrafından okunan örtük istihbaratlı uzman seviye kurban üret!
        if (bahaddinUmanAradi || bahaddinUmanAnlasmali)
        {
            return UzmanSeviyeKurbanUret(yeniTanim, benzersizKurbanSayaci);
        }

        return new KurbanVerisi
        {
            kurbanTanimi = yeniTanim,
            baslangicCumlesi = sablon.baslangicCumlesi,
            dogruRiskSeviyesi = sablon.dogruRiskSeviyesi,
            temelOdul = sablon.temelOdul + (Random.Range(0, 4) * 3000f),
            hikayeNotu = sablon.hikayeNotu,
            secenek1Tepkisi = sablon.secenek1Tepkisi,
            secenek2Tepkisi = sablon.secenek2Tepkisi,
            secenek3Tepkisi = sablon.secenek3Tepkisi,
            seviye2Asamalari = sablon.seviye2Asamalari
        };
    }

    // 3. Seviyeye geçildiğinde ve Bahaddin Uman ile anlaşıldığında Kurban Listesini 10 adet benzersiz kurbanla doldurur
    public void UcuncuSeviyeKurbanListesiniDoldur()
    {
        if (kullanilmisKurbanIsimleri == null)
            kullanilmisKurbanIsimleri = new System.Collections.Generic.HashSet<string>();

        kolayKurbanTamamlandi = new bool[10];
        kurbanListesiModuAktif = true;

        // Daha önceki 20 kurbanı kullanılmış olarak işaretle ki listede bir daha asla çıkmasınlar!
        KurbanListesi20Hazirla();
        if (kurbanListesiIlk10 != null)
            foreach (var k in kurbanListesiIlk10) if (k != null) kullanilmisKurbanIsimleri.Add(k.kurbanTanimi);
        if (kurbanListesiYedek10 != null)
            foreach (var k in kurbanListesiYedek10) if (k != null) kullanilmisKurbanIsimleri.Add(k.kurbanTanimi);

        KurbanVerisi[] yeniListe = new KurbanVerisi[10];
        for (int i = 0; i < 10; i++)
        {
            yeniListe[i] = BenzersizYeniKurbanUret();
            kolayKurbanTamamlandi[i] = false;
        }
        kolayKurbanlar = yeniListe;
        HedefHafizasiniHazirla();
        EnvanterGuncelle();
    }

    private KurbanVerisi RastgeleBesDiyalogluKurbanGetir(KurbanVerisi haricTut)
    {
        return BenzersizYeniKurbanUret();
    }

    public void IkiliSecimPaneliniAc()
    {
        UcuncuSeviyePanelleriniHazirla();
        ikiliSecenekAdaylari = new KurbanVerisi[2];
        ikiliSecenekAdaylari[0] = RastgeleBesDiyalogluKurbanGetir(null);
        ikiliSecenekAdaylari[1] = RastgeleBesDiyalogluKurbanGetir(ikiliSecenekAdaylari[0]);

        if (ikiliSecimPaneli != null)
        {
            Transform bT = ikiliSecimPaneli.transform.Find("Baslik_Text");
            if (bT != null)
            {
                TMP_Text bTmp = bT.GetComponent<TMP_Text>();
                if (bTmp != null)
                {
                    string hedefBilgi = !bahaddinUmanAradi
                        ? " | <color=#FFB000>Bahaddin Uman Eşiği: " + (int)para + " / " + (int)BAHADDIN_UMAN_PARA_ESIGI + " TL</color>"
                        : " | <color=#FF4D4D>Sonraki Mafya Görüşmesine: " + Mathf.Max(0, 4 - (suankiGun - sonMafyaGorusmeGunu)) + " Gün</color>";
                    bTmp.text = "<b><color=#33FF66>3. SEVİYE - GÜN " + suankiGun + " (" + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + " Kurban)</color>" + hedefBilgi + "\n<size=14>Aşağıdaki 2 Hedeften Birini Seç (5'li Diyalog):</size></b>";
                }
            }

            for (int i = 0; i < 2; i++)
            {
                Transform kT = ikiliSecimPaneli.transform.Find("Kart_" + i);
                if (kT != null && ikiliSecenekAdaylari[i] != null)
                {
                    TMP_Text kt = kT.GetComponentInChildren<TMP_Text>();
                    if (kt != null)
                    {
                        var k = ikiliSecenekAdaylari[i];
                        kt.text =
                            "<b><color=#FFB000>" + k.kurbanTanimi + "</color></b>\n\n" +
                            "<color=#2E9E4F>" + k.hikayeNotu + "</color>\n\n" +
                            "<color=#33FF66><b>Tahmini Bütçe: ~" + (int)k.temelOdul + " TL</b></color>\n" +
                            "<color=#33E0E0><i>[Seçmek İçin Tıkla]</i></color>";
                    }
                }
            }

            SadeceAktifPaneliGoster(ikiliSecimPaneli);
        }
    }

    public void IkiliSecimdenKurbanSec(int kartIndex)
    {
        if (ikiliSecenekAdaylari == null || kartIndex < 0 || kartIndex >= ikiliSecenekAdaylari.Length) return;
        UcuncuSeviyeHedefeBasla(ikiliSecenekAdaylari[kartIndex], false);
    }

    public void UcuncuSeviyeHedefeBasla(KurbanVerisi hedef, bool mafyaGoreviMi)
    {
        if (hedef == null) return;
        suankiKurban = hedef;
        mafyaGoreviAktif = mafyaGoreviMi;
        ucuncuSeviyeTekliHedefAktif = true;
        ucuncuSeviyeKurbanAdimIndex = 0;

        AnaOyunEkraninaDon();
        if (cokluSlotBarObjesi != null) cokluSlotBarObjesi.SetActive(bahaddinUmanAnlasmali && !mafyaGoreviMi);
        if (kurbanFotoButonuObjesi != null)
        {
            kurbanFotoButonuObjesi.SetActive(bahaddinUmanAnlasmali);
            KurbanFotoButonunuGuncelle();
        }
        SecenekButonlariniSifirla();
        if (miktarGirisPaneli != null) miktarGirisPaneli.SetActive(false);
        if (devamEtButonu != null) devamEtButonu.SetActive(false);

        var asama0 = hedef.seviye2Asamalari[0];
        ButonYazilariniAyarla(asama0.secenek1Yazi, asama0.secenek2Yazi, asama0.secenek3Yazi);

        string etiket = mafyaGoreviMi
            ? "<color=#FF4D4D><b>[BAHADDİN UMAN GÖREVİ | HEDEF: " + (int)mafyaHedefTutar + " TL | PAYIN: %" + mafyaPazarlikYuzdesi + "]</b></color>\n"
            : "<color=#33FF66><b>[3. SEVİYE - GÜN " + suankiGun + " (" + (gunIcindeTamamlananKurban + 1) + "/" + GUNLUK_KURBAN_LIMITI + ") | ADIM 1/5]</b></color>\n";

        bool fotoDetayAcik = ucuncuSeviyeAktif && (bahaddinUmanAnlasmali || dorduncuSeviyeAktif);
        string notMetni = !string.IsNullOrEmpty(hedef.hikayeNotu) ? hedef.hikayeNotu : "Profil metnindeki ipuçlarından doğru seçeneği bul.";
        string analizSatiri = fotoDetayAcik
            ? "<size=11><color=#33FF66><i>[Detaylı istihbarat için sol üstteki Kurban Fotoğrafına tıkla ve zayıf noktayı kendin analiz et!]</i></color></size>\n\n"
            : "<size=11><color=#2E9E4F><i>" + notMetni + "</i></color></size>\n\n";

        if (diyalogText != null)
        {
            diyalogText.text = etiket +
                "<b><color=#FFB000>" + hedef.kurbanTanimi + "</color></b>\n" +
                analizSatiri +
                "<b>" + hedef.kurbanTanimi + ":</b> <i>\"" + asama0.kurbanCumlesi + "\"</i>";
        }
        UIGuncelle(true);
    }

    private void UcuncuSeviyeBesAdimliSecimYap(int secilenButon)
    {
        if (suankiKurban == null || suankiKurban.seviye2Asamalari == null || suankiKurban.seviye2Asamalari.Length == 0) return;

        int adimIdx = Mathf.Clamp(ucuncuSeviyeKurbanAdimIndex, 0, suankiKurban.seviye2Asamalari.Length - 1);
        var asama = suankiKurban.seviye2Asamalari[adimIdx];
        bool dogruMu = (secilenButon == asama.dogruSecenek);

        if (!dogruMu && sesDegistiriciAlindi && (secilenButon == 2 || secilenButon == 3))
        {
            if (Random.Range(0f, 100f) < 45f) dogruMu = true;
        }

        if (dogruMu)
        {
            if (adimIdx < suankiKurban.seviye2Asamalari.Length - 1)
            {
                ucuncuSeviyeKurbanAdimIndex++;
                var sonraki = suankiKurban.seviye2Asamalari[ucuncuSeviyeKurbanAdimIndex];
                if (diyalogText != null)
                {
                    diyalogText.text =
                        "<b><color=#33FF66>[+ GÜN " + suankiGun + " - ADIM " + (adimIdx + 1) + "/5 BAŞARILI!]</color></b>\n" +
                        "<b>" + suankiKurban.kurbanTanimi + ":</b> \"" + asama.basariliTepki + "\"\n\n" +
                        "<b><color=#FFB000>[ADIM " + (ucuncuSeviyeKurbanAdimIndex + 1) + "/5]:</color></b>\n" +
                        "<b>" + suankiKurban.kurbanTanimi + ":</b> <i>\"" + sonraki.kurbanCumlesi + "\"</i>";
                }
                SecenekButonlariniSifirla();
                ButonYazilariniAyarla(sonraki.secenek1Yazi, sonraki.secenek2Yazi, sonraki.secenek3Yazi);
            }
            else
            {
                aktifSecilenYontem = suankiKurban.dogruRiskSeviyesi;
                SecenekButonlariniGizle();
                if (diyalogText != null)
                {
                    string ekBilgi = mafyaGoreviAktif
                        ? "\n<color=#FFB000><i>Bahaddin Uman'a söz verdiğin tutar: " + (int)mafyaHedefTutar + " TL (Senin Payın: %" + mafyaPazarlikYuzdesi + ")</i></color>"
                        : "";
                    diyalogText.text =
                        "<b>" + suankiKurban.kurbanTanimi + ":</b> \"" + asama.basariliTepki + "\"\n\n" +
                        "<color=#33FF66><b>* 5/5 ADIM TAMAMLANDI! HEDEF TAMAMEN İKNA OLDU *</b></color>" + ekBilgi;
                }
                SecenekButonlariniGizle();
                if (miktarInput != null) miktarInput.text = "";
                if (miktarGirisPaneli != null) miktarGirisPaneli.SetActive(true);
            }
        }
        else
        {
            SecenekButonlariniGizle();
            riskSeviyesi += 15f;
            mutluluk -= 5f;
            UIGuncelle(true);
            if (diyalogText != null)
            {
                diyalogText.text =
                    "<b>" + suankiKurban.kurbanTanimi + ":</b> \"" + asama.basarisizTepki + "\"\n\n" +
                    "<color=#FF4D4D><b>[HATA! ADIM " + (adimIdx + 1) + "/5 BAŞARISIZ - HEDEF ŞÜPHELENDİ VE TELEFONU KAPATTI!]</b></color>";
            }
            if (devamEtButonu != null) devamEtButonu.SetActive(true);

            if (riskSeviyesi > 50f && Random.Range(0f, 100f) < (riskSeviyesi - 50f) * 0.8f)
            {
                YakalanmaSorgusu();
            }
        }
    }

    public void BahaddinUmanTelefonPaneliniAc()
    {
        UcuncuSeviyePanelleriniHazirla();
        bahaddinUmanAradi = true;
        if (bahaddinTelefonPaneli != null)
        {
            SadeceAktifPaneliGoster(bahaddinTelefonPaneli);
        }
    }

    public void BahaddinUmanAramasiniKabulEt()
    {
        bahaddinUmanAnlasmali = true;
        // Bahaddin Uman sonrası Kurban Listesi 10 adet benzersiz kurbanla hazır olsun (2'li seçim ekranı bir daha açılmaz!)
        UcuncuSeviyeKurbanListesiniDoldur();
        BahaddinUmanGorusmePaneliniAc();
    }

    public void BahaddinUmanAramasiniReddet()
    {
        OyunBittiEkraniGoster(
            "ÖLDÜRÜLDÜN!",
            "Ünlü mafya babası Bahaddin Uman'ın görüşme davetini reddettin!\nAynı gece adamları seni bulup infaz etti.\n\nOyun Bitti!"
        );
    }

    public void BahaddinUmanGorusmePaneliniAc()
    {
        UcuncuSeviyePanelleriniHazirla();
        sonMafyaGorusmeGunu = suankiGun;
        mafyaHedefKurban = RastgeleBesDiyalogluKurbanGetir(null);
        mafyaHedefTutar = Mathf.Max(30000f, Mathf.Round(mafyaHedefKurban.temelOdul / 5000f) * 5000f);
        mafyaPazarlikYuzdesi = 40; // Bahaddin Uman başlangıçta %40 sana, %60 kendine önerir
        mafyaPazarlikDenemeSayisi = 0;

        BahaddinGorusmeMetniniGuncelle("");
        if (bahaddinGorusmePaneli != null)
        {
            SadeceAktifPaneliGoster(bahaddinGorusmePaneli);
        }
    }

    public void BahaddinPazarlikTutarDegistir(float delta)
    {
        mafyaHedefTutar = Mathf.Clamp(mafyaHedefTutar + delta, 15000f, 150000f);
        BahaddinGorusmeMetniniGuncelle("");
    }

    public void BahaddinPazarlikYuzdeDegistir(int delta)
    {
        mafyaPazarlikYuzdesi = Mathf.Clamp(mafyaPazarlikYuzdesi + delta, 20, 85);
        BahaddinGorusmeMetniniGuncelle("");
    }

    private void BahaddinGorusmeMetniniGuncelle(string uyariMesaji)
    {
        if (bahaddinGorusmeText != null && mafyaHedefKurban != null)
        {
            bahaddinGorusmeText.text =
                "<b><color=#FF4D4D>GÜN " + suankiGun + " - BAHADDİN UMAN'IN İŞ TEKLİFİ:</color></b>\n" +
                "<i>\"Dinle evlat, yeni hedefimiz <b><color=#FFB000>" + mafyaHedefKurban.kurbanTanimi + "</color></b>. " +
                "Eğer bu işten sağlam para koparırsan payını alırsın. Söyle bakalım, kaç para dolandıracaksın ve yüzde kaçını kendine istiyorsun?\"</i>\n" +
                "<size=11><color=#2E9E4F>(Her 4 günde bir yeni görüşme yapılır. Payını çok fazla zorlarsan Bahaddin Uman sinirlenebilir!)</color></size>";
        }

        if (bahaddinPazarlikDurumText != null)
        {
            int mafyaPayi = 100 - mafyaPazarlikYuzdesi;
            string riskEtiketi = mafyaPazarlikYuzdesi <= 50
                ? "<color=#33FF66>[Güvenli Teklif]</color>"
                : (mafyaPazarlikYuzdesi <= 65 ? "<color=#FFB000>[Zorlayıcı Pazarlık]</color>" : "<color=#FF4D4D>[TEHLİKELİ! Öldürülme Riski!]</color>");

            bahaddinPazarlikDurumText.text =
                "<b>Söz Verilen Tutar: <color=#33FF66>" + (int)mafyaHedefTutar + " TL</color>  |  " +
                "Senin Payın: <color=#FFB000>%" + mafyaPazarlikYuzdesi + "</color> (Bahaddin: %" + mafyaPayi + ") " + riskEtiketi + "</b>" +
                (!string.IsNullOrEmpty(uyariMesaji) ? "\n" + uyariMesaji : "");
        }
    }

    public void BahaddinUmanPazarligiSun()
    {
        mafyaPazarlikDenemeSayisi++;

        // Payını çok fazla zorlarsa (özellikle %65 üstü) Bahaddin Uman ters çıkıp öldürebilir!
        if (mafyaPazarlikYuzdesi >= 70)
        {
            float olumSansi = (mafyaPazarlikYuzdesi - 60) * 3.5f + (mafyaPazarlikDenemeSayisi * 10f);
            if (Random.Range(0f, 100f) < olumSansi)
            {
                OyunBittiEkraniGoster(
                    "ÖLDÜRÜLDÜN!",
                    "Bahaddin Uman'ın masasında kendi payını %" + mafyaPazarlikYuzdesi + " isteyip haddini çok aştın!\nBahaddin Uman masaya yumruğunu vurdu ve adamlarına işaret verdi...\n\nOyun Bitti!"
                );
                return;
            }
            else
            {
                // İlk seferde ters çıkışıp uyarır
                BahaddinGorusmeMetniniGuncelle("<color=#FF4D4D><b>Bahaddin Uman Ters Çıktı: \"Bana %" + (100 - mafyaPazarlikYuzdesi) + " mu bırakıyorsun?! Haddini bil, payını düşür yoksa bu odadan sağ çıkamazsın!\"</b></color>");
                return;
            }
        }
        else if (mafyaPazarlikYuzdesi >= 55 && Random.Range(0f, 100f) < 45f)
        {
            BahaddinGorusmeMetniniGuncelle("<color=#FFB000><b>Bahaddin Uman: \"Payın biraz fazla yüksek evlat, yüzdeyi biraz daha makul çek de anlaşalım!\"</b></color>");
            return;
        }

        // Anlaşma sağlandı! Bahaddin Uman'ın verdiği hedefe başla
        UcuncuSeviyeHedefeBasla(mafyaHedefKurban, true);
    }

    // =========================================================================
    // 4. SEVİYE: BAHADDİN UMAN ÖLÜM HABERİ, KAÇAK BAHİS ÇÖKÜŞÜ & ERSAN SEÇİL 10 ADIMLI YATIRIM FONU
    // =========================================================================
    private static readonly string[] YATIRIM_FONU_ADIM_ADLARI = new string[]
    {
        "1. Fon Üyelik ve Hesap Aktivasyonu",
        "2. İhtiyaç Sahipleri İlk Yardım Dilimi",
        "3. VIP Futbolcu Havuzu Katılım Payı",
        "4. Banka Özel Teminat Yatırımı",
        "5. Yüksek Getiri (5x) Kaldıraç Dilimi",
        "6. Uluslararası Fon Takas Katkısı",
        "7. Ferhat Kerim & Ayla Torun Ortak Dilimi",
        "8. Francesco Mesilla Özel Avrupa Dilimi",
        "9. Vergi Muafiyeti ve Büyük Kapanış Payı",
        "10. 5 Katı Kazanç Çekim Öncesi Son Yatırım"
    };

    private static readonly float[] YATIRIM_FONU_ADIM_TUTARLARI = new float[]
    {
        300000f, 350000f, 400000f, 450000f, 500000f,
        600000f, 700000f, 800000f, 900000f, 1000000f
    };

    public void DorduncuSeviyePanelleriniHazirla()
    {
        if (oyunIciGrubu == null) return;

        // 1) Sağ Menü Butonu: Button_YatirimFonu (Kaçak Bahis Sitesi butonunun yerine geçer)
        if (kurbanPaneli != null && yatirimFonuButonuObjesi == null)
        {
            Transform mevcutBtn = kurbanPaneli.transform.Find("Button_YatirimFonu");
            if (mevcutBtn != null)
            {
                yatirimFonuButonuObjesi = mevcutBtn.gameObject;
            }
            else
            {
                yatirimFonuButonuObjesi = new GameObject("Button_YatirimFonu", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                yatirimFonuButonuObjesi.transform.SetParent(kurbanPaneli.transform, false);

                var bRt = yatirimFonuButonuObjesi.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(280f, -56f);
                bRt.sizeDelta = new Vector2(190f, 28f);

                var bImg = yatirimFonuButonuObjesi.GetComponent<Image>();
                Tema.ButonStili2(yatirimFonuButonuObjesi.GetComponent<Button>(), Tema.Rol.Normal);

                GameObject bTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                bTxtGo.transform.SetParent(yatirimFonuButonuObjesi.transform, false);
                var btRt = bTxtGo.GetComponent<RectTransform>();
                btRt.anchorMin = Vector2.zero;
                btRt.anchorMax = Vector2.one;
                btRt.offsetMin = new Vector2(4f, 2f);
                btRt.offsetMax = new Vector2(-4f, -2f);

                var btTmp = bTxtGo.GetComponent<TextMeshProUGUI>();
                btTmp.enableAutoSizing = true;
                btTmp.fontSizeMin = 8.5f;
                btTmp.fontSizeMax = 12f;
                btTmp.alignment = TextAlignmentOptions.Center;
                btTmp.color = Tema.AnaYazi;
                btTmp.text = "<b>Yatırım Fonu (0/10)</b>";
            }
        }
        if (yatirimFonuButonuObjesi != null)
        {
            Button yfBtn = yatirimFonuButonuObjesi.GetComponent<Button>();
            if (yfBtn != null)
            {
                yfBtn.onClick = new Button.ButtonClickedEvent();
                yfBtn.onClick.AddListener(() => YatirimFonuPaneliAcKapat(true));
            }
            yatirimFonuButonuObjesi.SetActive(yatirimFonuAcildi && !dorduncuSeviyeBitti);
        }

        // 2) BAHADDİN UMAN ÖLÜM HABERİ PANELİ
        if (bahaddinOlumHaberPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Bahaddin_Olum_Haber_Paneli");
            if (mevcut != null)
            {
                bahaddinOlumHaberPaneli = mevcut.gameObject;
            }
            else
            {
                bahaddinOlumHaberPaneli = new GameObject("Bahaddin_Olum_Haber_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                bahaddinOlumHaberPaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var rt = bahaddinOlumHaberPaneli.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(760f, 380f);

                var img = bahaddinOlumHaberPaneli.GetComponent<Image>();
                Tema.PanelStili2(img.gameObject, Tema.Tehlike);

                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(bahaddinOlumHaberPaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(0f, 138f);
                bRt.sizeDelta = new Vector2(700f, 44f);

                var bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true;
                bTmp.fontSizeMin = 14f;
                bTmp.fontSizeMax = 22f;
                bTmp.alignment = TextAlignmentOptions.Center;
                bTmp.color = new Color(1f, 0.35f, 0.35f, 1f);
                bTmp.text = "<b>[SON DAKİKA HABERİ] BAHADDİN UMAN ÖLDÜRÜLDÜ!</b>";

                GameObject icerikGo = new GameObject("Icerik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                icerikGo.transform.SetParent(bahaddinOlumHaberPaneli.transform, false);
                var iRt = icerikGo.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0.5f, 0.5f);
                iRt.anchorMax = new Vector2(0.5f, 0.5f);
                iRt.pivot = new Vector2(0.5f, 0.5f);
                iRt.anchoredPosition = new Vector2(0f, 16f);
                iRt.sizeDelta = new Vector2(690f, 175f);

                var iTmp = icerikGo.GetComponent<TextMeshProUGUI>();
                iTmp.enableAutoSizing = true;
                iTmp.fontSizeMin = 11f;
                iTmp.fontSizeMax = 15.5f;
                iTmp.alignment = TextAlignmentOptions.Center;
                iTmp.color = Tema.AnaYazi;
                iTmp.text =
                    "Yeraltı dünyasını sarsan haber bütün kanallarda son dakika olarak geçiyor:\n" +
                    "Ünlü mafya babası <b><color=#FF4D4D>Bahaddin Uman</color></b> gece yarısı düzenlenen silahlı pusuda öldürüldü!\n\n" +
                    "<color=#33FF66><b>* ARTIK BAHADDİN UMAN'IN BASKISINDAN TAMAMEN KURTULDUN! *</b></color>\n" +
                    "Bundan sonra 4 günde bir mafya masasına oturmak ve pay vermek zorunda değilsin.\n\n" +
                    "<color=#FFB000><b>[DİKKAT]</b></color> Emniyetin büyük temizlik operasyonunda <b>Kaçak Bahis Siten çöktü</b> ve kapatıldı (artık pasif gelir vermeyecek). " +
                    "Tam bu sırada kapında çok prestijli bir bankacı beliriyor...";

                GameObject devamGo = new GameObject("Button_HaberDevam", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                devamGo.transform.SetParent(bahaddinOlumHaberPaneli.transform, false);
                var dRt = devamGo.GetComponent<RectTransform>();
                dRt.anchorMin = new Vector2(0.5f, 0.5f);
                dRt.anchorMax = new Vector2(0.5f, 0.5f);
                dRt.pivot = new Vector2(0.5f, 0.5f);
                dRt.anchoredPosition = new Vector2(0f, -126f);
                dRt.sizeDelta = new Vector2(360f, 54f);

                var dImg = devamGo.GetComponent<Image>();
                dImg.color = new Color(0.14f, 0.48f, 0.28f, 1f);

                GameObject dtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                dtGo.transform.SetParent(devamGo.transform, false);
                var dtRt = dtGo.GetComponent<RectTransform>();
                dtRt.anchorMin = Vector2.zero;
                dtRt.anchorMax = Vector2.one;
                dtRt.offsetMin = new Vector2(8f, 4f);
                dtRt.offsetMax = new Vector2(-8f, -4f);

                var dtTmp = dtGo.GetComponent<TextMeshProUGUI>();
                dtTmp.enableAutoSizing = true;
                dtTmp.fontSizeMin = 11f;
                dtTmp.fontSizeMax = 15.5f;
                dtTmp.alignment = TextAlignmentOptions.Center;
                dtTmp.color = Tema.AnaYazi;
                dtTmp.text = "<b>DEVAM ET (Bankacı Ersan Seçil ile Görüş)</b>";
            }
        }
        if (bahaddinOlumHaberPaneli != null)
        {
            Transform dT = bahaddinOlumHaberPaneli.transform.Find("Button_HaberDevam");
            if (dT != null)
            {
                Button db = dT.GetComponent<Button>();
                if (db != null)
                {
                    db.onClick = new Button.ButtonClickedEvent();
                    db.onClick.AddListener(ErsanSecilTanitimPaneliniAc);
                }
            }
        }

        // 3) BANKACI ERSAN SEÇİL TANITIM PANELİ
        if (ersanSecilTanitimPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Ersan_Secil_Tanitim_Paneli");
            if (mevcut != null)
            {
                ersanSecilTanitimPaneli = mevcut.gameObject;
            }
            else
            {
                ersanSecilTanitimPaneli = new GameObject("Ersan_Secil_Tanitim_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                ersanSecilTanitimPaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var rt = ersanSecilTanitimPaneli.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(760f, 390f);

                var img = ersanSecilTanitimPaneli.GetComponent<Image>();
                Tema.PanelStili2(img.gameObject, Tema.Tehlike);

                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(ersanSecilTanitimPaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(0f, 146f);
                bRt.sizeDelta = new Vector2(710f, 44f);

                var bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true;
                bTmp.fontSizeMin = 13f;
                bTmp.fontSizeMax = 21f;
                bTmp.alignment = TextAlignmentOptions.Center;
                bTmp.color = new Color(0.25f, 0.95f, 0.72f, 1f);
                bTmp.text = "<b>[ÖZEL YATIRIM FONU] BANKACI ERSAN SEÇİL'İN TEKLİFİ</b>";

                GameObject icerikGo = new GameObject("Icerik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                icerikGo.transform.SetParent(ersanSecilTanitimPaneli.transform, false);
                var iRt = icerikGo.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0.5f, 0.5f);
                iRt.anchorMax = new Vector2(0.5f, 0.5f);
                iRt.pivot = new Vector2(0.5f, 0.5f);
                iRt.anchoredPosition = new Vector2(0f, 14f);
                iRt.sizeDelta = new Vector2(700f, 195f);

                var iTmp = icerikGo.GetComponent<TextMeshProUGUI>();
                iTmp.enableAutoSizing = true;
                iTmp.fontSizeMin = 10.5f;
                iTmp.fontSizeMax = 15f;
                iTmp.alignment = TextAlignmentOptions.Center;
                iTmp.color = Tema.AnaYazi;
                iTmp.text =
                    "Özel bankacılık müdürü <b><color=#FFB000>Ersan Seçil</color></b> son derece güven veren bir ifadeyle dosyasını açtı:\n\n" +
                    "<i>\"Merhaba, büyük servetinizi değerlendirmeniz için gizli ve seçkin bir <b>İhtiyaç Sahipleri Yatırım Fonu</b> kurduk. " +
                    "Bu fona düzenli yatırım yaptığınızda hem binlerce ihtiyaç sahibinin tüm ihtiyaçları gideriliyor, hem de fon kapanışında " +
                    "<b><color=#33FF66>toplam yatırdığınız paranın tam 5 KATINI</color></b> garanti olarak geri kazanıyorsunuz!\"</i>\n\n" +
                    "<i>\"Güveniniz için söyleyeyim; Türkiye'de oynamış dünyaca ünlü futbolcular <b><color=#33E0E0>Ferhat Kerim</color></b>, " +
                    "<b><color=#33E0E0>Ayla Torun</color></b> ve <b><color=#33E0E0>Francesco Mesilla</color></b> da milyonlarını bu fona yatırdı. " +
                    "10 aşamalı fon planına katılın, paranızı 5'e katlayın!\"</i>";

                GameObject kabulGo = new GameObject("Button_ErsanKabul", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                kabulGo.transform.SetParent(ersanSecilTanitimPaneli.transform, false);
                var kRt = kabulGo.GetComponent<RectTransform>();
                kRt.anchorMin = new Vector2(0.5f, 0.5f);
                kRt.anchorMax = new Vector2(0.5f, 0.5f);
                kRt.pivot = new Vector2(0.5f, 0.5f);
                kRt.anchoredPosition = new Vector2(0f, -132f);
                kRt.sizeDelta = new Vector2(400f, 56f);

                var kImg = kabulGo.GetComponent<Image>();
                kImg.color = new Color(0.12f, 0.52f, 0.34f, 1f);

                GameObject ktGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                ktGo.transform.SetParent(kabulGo.transform, false);
                var ktRt = ktGo.GetComponent<RectTransform>();
                ktRt.anchorMin = Vector2.zero;
                ktRt.anchorMax = Vector2.one;
                ktRt.offsetMin = new Vector2(8f, 4f);
                ktRt.offsetMax = new Vector2(-8f, -4f);

                var ktTmp = ktGo.GetComponent<TextMeshProUGUI>();
                ktTmp.enableAutoSizing = true;
                ktTmp.fontSizeMin = 11f;
                ktTmp.fontSizeMax = 15.5f;
                ktTmp.alignment = TextAlignmentOptions.Center;
                ktTmp.color = Tema.AnaYazi;
                ktTmp.text = "<b>GÜVENDİM! 10 ADIMLI YATIRIM FONU GÖREVİNE BAŞLA</b>";
            }
        }
        if (ersanSecilTanitimPaneli != null)
        {
            Transform kT = ersanSecilTanitimPaneli.transform.Find("Button_ErsanKabul");
            if (kT != null)
            {
                Button kb = kT.GetComponent<Button>();
                if (kb != null)
                {
                    kb.onClick = new Button.ButtonClickedEvent();
                    kb.onClick.AddListener(ErsanSecilTeklifiniKabulEt);
                }
            }
        }

        // 4) 10 ADIMLI YATIRIM FONU GÖREV PANELİ
        if (yatirimFonuPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Yatirim_Fonu_Paneli");
            if (mevcut != null)
            {
                yatirimFonuPaneli = mevcut.gameObject;
            }
            else
            {
                yatirimFonuPaneli = new GameObject("Yatirim_Fonu_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                yatirimFonuPaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var rt = yatirimFonuPaneli.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(780f, 410f);

                var img = yatirimFonuPaneli.GetComponent<Image>();
                Tema.PanelStili2(img.gameObject);

                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(yatirimFonuPaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(0f, 174f);
                bRt.sizeDelta = new Vector2(740f, 34f);

                var bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true;
                bTmp.fontSizeMin = 12f;
                bTmp.fontSizeMax = 19f;
                bTmp.alignment = TextAlignmentOptions.Center;
                bTmp.color = new Color(0.25f, 0.95f, 0.72f, 1f);
                bTmp.text = "<b>ERSAN SEÇİL YATIRIM FONU (10 ADIMLI 5x GETİRİ GÖREVİ)</b>";

                GameObject durumGo = new GameObject("Durum_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                durumGo.transform.SetParent(yatirimFonuPaneli.transform, false);
                var dRt = durumGo.GetComponent<RectTransform>();
                dRt.anchorMin = new Vector2(0.5f, 0.5f);
                dRt.anchorMax = new Vector2(0.5f, 0.5f);
                dRt.pivot = new Vector2(0.5f, 0.5f);
                dRt.anchoredPosition = new Vector2(0f, 130f);
                dRt.sizeDelta = new Vector2(740f, 48f);

                yatirimFonuDurumText = durumGo.GetComponent<TextMeshProUGUI>();
                yatirimFonuDurumText.enableAutoSizing = true;
                yatirimFonuDurumText.fontSizeMin = 9.5f;
                yatirimFonuDurumText.fontSizeMax = 13.5f;
                yatirimFonuDurumText.alignment = TextAlignmentOptions.Center;
                yatirimFonuDurumText.color = Tema.AnaYazi;

                GameObject listeGo = new GameObject("Adim_Listesi_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                listeGo.transform.SetParent(yatirimFonuPaneli.transform, false);
                var lRt = listeGo.GetComponent<RectTransform>();
                lRt.anchorMin = new Vector2(0.5f, 0.5f);
                lRt.anchorMax = new Vector2(0.5f, 0.5f);
                lRt.pivot = new Vector2(0.5f, 0.5f);
                lRt.anchoredPosition = new Vector2(0f, 2f);
                lRt.sizeDelta = new Vector2(730f, 200f);

                yatirimFonuAdimListesiText = listeGo.GetComponent<TextMeshProUGUI>();
                yatirimFonuAdimListesiText.enableAutoSizing = true;
                yatirimFonuAdimListesiText.fontSizeMin = 9f;
                yatirimFonuAdimListesiText.fontSizeMax = 13f;
                yatirimFonuAdimListesiText.alignment = TextAlignmentOptions.TopLeft;
                yatirimFonuAdimListesiText.color = Tema.AnaYazi;

                // Aktif Adımı Yatır Butonu
                GameObject yatirGo = new GameObject("Button_FonYatir", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                yatirGo.transform.SetParent(yatirimFonuPaneli.transform, false);
                var yRt = yatirGo.GetComponent<RectTransform>();
                yRt.anchorMin = new Vector2(0.5f, 0.5f);
                yRt.anchorMax = new Vector2(0.5f, 0.5f);
                yRt.pivot = new Vector2(0.5f, 0.5f);
                yRt.anchoredPosition = new Vector2(0f, -122f);
                yRt.sizeDelta = new Vector2(640f, 44f);

                var yImg = yatirGo.GetComponent<Image>();
                yImg.color = new Color(0.14f, 0.52f, 0.30f, 1f);

                GameObject ytGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                ytGo.transform.SetParent(yatirGo.transform, false);
                var ytRt = ytGo.GetComponent<RectTransform>();
                ytRt.anchorMin = Vector2.zero;
                ytRt.anchorMax = Vector2.one;
                ytRt.offsetMin = new Vector2(8f, 4f);
                ytRt.offsetMax = new Vector2(-8f, -4f);

                var ytTmp = ytGo.GetComponent<TextMeshProUGUI>();
                ytTmp.enableAutoSizing = true;
                ytTmp.fontSizeMin = 10f;
                ytTmp.fontSizeMax = 14.5f;
                ytTmp.alignment = TextAlignmentOptions.Center;
                ytTmp.color = Tema.AnaYazi;

                // Geri Dön Butonu
                GameObject kapatGo = new GameObject("Button_FonKapat", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                kapatGo.transform.SetParent(yatirimFonuPaneli.transform, false);
                var kpRt = kapatGo.GetComponent<RectTransform>();
                kpRt.anchorMin = new Vector2(0.5f, 0.5f);
                kpRt.anchorMax = new Vector2(0.5f, 0.5f);
                kpRt.pivot = new Vector2(0.5f, 0.5f);
                kpRt.anchoredPosition = new Vector2(0f, -174f);
                kpRt.sizeDelta = new Vector2(280f, 36f);

                var kpImg = kapatGo.GetComponent<Image>();
                kpImg.color = new Color(0.55f, 0.16f, 0.16f, 1f);

                GameObject kptGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                kptGo.transform.SetParent(kapatGo.transform, false);
                var kptRt = kptGo.GetComponent<RectTransform>();
                kptRt.anchorMin = Vector2.zero;
                kptRt.anchorMax = Vector2.one;
                kptRt.offsetMin = Vector2.zero;
                kptRt.offsetMax = Vector2.zero;

                var kptTmp = kptGo.GetComponent<TextMeshProUGUI>();
                kptTmp.enableAutoSizing = true;
                kptTmp.fontSizeMin = 10f;
                kptTmp.fontSizeMax = 14f;
                kptTmp.alignment = TextAlignmentOptions.Center;
                kptTmp.color = Tema.AnaYazi;
                kptTmp.text = "<b>GERİ DÖN (Dolandırıcılığa Devam Et)</b>";
            }
        }
        if (yatirimFonuPaneli != null)
        {
            if (yatirimFonuDurumText == null)
            {
                Transform dT = yatirimFonuPaneli.transform.Find("Durum_Text");
                if (dT != null) yatirimFonuDurumText = dT.GetComponent<TMP_Text>();
            }
            if (yatirimFonuAdimListesiText == null)
            {
                Transform lT = yatirimFonuPaneli.transform.Find("Adim_Listesi_Text");
                if (lT != null) yatirimFonuAdimListesiText = lT.GetComponent<TMP_Text>();
            }
            Transform yT = yatirimFonuPaneli.transform.Find("Button_FonYatir");
            if (yT != null)
            {
                yatirimFonuYatirBtn = yT.GetComponent<Button>();
                if (yatirimFonuYatirBtn != null)
                {
                    yatirimFonuYatirBtn.onClick = new Button.ButtonClickedEvent();
                    yatirimFonuYatirBtn.onClick.AddListener(YatirimFonuAdimYatir);
                }
            }
            Transform kT = yatirimFonuPaneli.transform.Find("Button_FonKapat");
            if (kT != null)
            {
                Button kb = kT.GetComponent<Button>();
                if (kb != null)
                {
                    kb.onClick = new Button.ButtonClickedEvent();
                    kb.onClick.AddListener(() => YatirimFonuPaneliAcKapat(false));
                }
            }
        }

        // 5) ERSAN SEÇİL KAÇTI / 4. SEVİYE SONU KOCAMAN YAZI PANELİ
        if (ersanSecilSonucPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Ersan_Secil_Sonuc_Paneli");
            if (mevcut != null)
            {
                ersanSecilSonucPaneli = mevcut.gameObject;
            }
            else
            {
                ersanSecilSonucPaneli = new GameObject("Ersan_Secil_Sonuc_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                ersanSecilSonucPaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var rt = ersanSecilSonucPaneli.GetComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;

                var img = ersanSecilSonucPaneli.GetComponent<Image>();
                Tema.PanelStili2(img.gameObject);

                GameObject sonucGo = new GameObject("Sonuc_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                sonucGo.transform.SetParent(ersanSecilSonucPaneli.transform, false);
                var sRt = sonucGo.GetComponent<RectTransform>();
                sRt.anchorMin = new Vector2(0.5f, 0.5f);
                sRt.anchorMax = new Vector2(0.5f, 0.5f);
                sRt.pivot = new Vector2(0.5f, 0.5f);
                sRt.anchoredPosition = new Vector2(0f, 34f);
                sRt.sizeDelta = new Vector2(740f, 260f);

                ersanSecilSonucText = sonucGo.GetComponent<TextMeshProUGUI>();
                ersanSecilSonucText.enableAutoSizing = true;
                ersanSecilSonucText.fontSizeMin = 18f;
                ersanSecilSonucText.fontSizeMax = 30f;
                ersanSecilSonucText.alignment = TextAlignmentOptions.Center;
                ersanSecilSonucText.color = Tema.AnaYazi;

                GameObject menuGo = new GameObject("Button_SonucAnaMenu", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                menuGo.transform.SetParent(ersanSecilSonucPaneli.transform, false);
                var mRt = menuGo.GetComponent<RectTransform>();
                mRt.anchorMin = new Vector2(0.5f, 0.5f);
                mRt.anchorMax = new Vector2(0.5f, 0.5f);
                mRt.pivot = new Vector2(0.5f, 0.5f);
                mRt.anchoredPosition = new Vector2(0f, -138f);
                mRt.sizeDelta = new Vector2(300f, 52f);

                var mImg = menuGo.GetComponent<Image>();
                mImg.color = new Color(0.14f, 0.50f, 0.30f, 1f);

                GameObject mtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                mtGo.transform.SetParent(menuGo.transform, false);
                var mtRt = mtGo.GetComponent<RectTransform>();
                mtRt.anchorMin = Vector2.zero;
                mtRt.anchorMax = Vector2.one;
                mtRt.offsetMin = Vector2.zero;
                mtRt.offsetMax = Vector2.zero;

                var mtTmp = mtGo.GetComponent<TextMeshProUGUI>();
                mtTmp.enableAutoSizing = true;
                mtTmp.fontSizeMin = 12f;
                mtTmp.fontSizeMax = 16f;
                mtTmp.alignment = TextAlignmentOptions.Center;
                mtTmp.color = Tema.AnaYazi;
                mtTmp.text = "<b>DEVAM ET (5. SEVİYEYE GEÇ)</b>";
            }
        }
        if (ersanSecilSonucPaneli != null)
        {
            ersanSecilSonucCanvasGroup = ersanSecilSonucPaneli.GetComponent<CanvasGroup>();
            if (ersanSecilSonucCanvasGroup == null)
                ersanSecilSonucCanvasGroup = ersanSecilSonucPaneli.AddComponent<CanvasGroup>();

            if (ersanSecilSonucText == null)
            {
                Transform sT = ersanSecilSonucPaneli.transform.Find("Sonuc_Text");
                if (sT != null) ersanSecilSonucText = sT.GetComponent<TMP_Text>();
            }
            Transform mT = ersanSecilSonucPaneli.transform.Find("Button_SonucAnaMenu");
            if (mT != null)
            {
                Image mImg = mT.GetComponent<Image>();
                if (mImg != null) mImg.color = new Color(0.14f, 0.50f, 0.30f, 1f);
                TMP_Text mTmp = mT.GetComponentInChildren<TMP_Text>();
                if (mTmp != null) mTmp.text = "<b>DEVAM ET (5. SEVİYEYE GEÇ)</b>";
                Button mb = mT.GetComponent<Button>();
                if (mb != null)
                {
                    mb.onClick = new Button.ButtonClickedEvent();
                    mb.onClick.AddListener(BesinciSeviyeGecisiniBaslat);
                }
            }
        }
    }

    public void BahaddinOlumHaberPaneliniAc()
    {
        DorduncuSeviyePanelleriniHazirla();
        if (bahaddinOlumHaberPaneli != null)
        {
            SadeceAktifPaneliGoster(bahaddinOlumHaberPaneli);
        }
    }

    public void ErsanSecilTanitimPaneliniAc()
    {
        DorduncuSeviyePanelleriniHazirla();
        if (ersanSecilTanitimPaneli != null)
        {
            SadeceAktifPaneliGoster(ersanSecilTanitimPaneli);
        }
    }

    public void ErsanSecilTeklifiniKabulEt()
    {
        yatirimFonuAcildi = true;
        DorduncuSeviyePanelleriniHazirla();
        YatirimFonuPaneliniGuncelle();
        UcuncuSeviyeAkisiniYonet();
    }

    public void YatirimFonuPaneliAcKapat(bool ac)
    {
        DorduncuSeviyePanelleriniHazirla();
        if (ac)
        {
            if (dorduncuSeviyeBitti)
            {
                ErsanSecilKactiSonucuGoster();
                return;
            }
            if (yatirimFonuPaneli != null)
            {
                SadeceAktifPaneliGoster(yatirimFonuPaneli);
                YatirimFonuPaneliniGuncelle();
            }
        }
        else
        {
            AnaOyunEkraninaDon();
            CokluSlotBarGuncelle();
        }
    }

    public void YatirimFonuPaneliniGuncelle()
    {
        if (yatirimFonuButonuObjesi != null)
        {
            TMP_Text btnTxt = yatirimFonuButonuObjesi.GetComponentInChildren<TMP_Text>();
            if (btnTxt != null)
            {
                btnTxt.text = "<b>Yatırım Fonu (" + yatirimFonuAdimIndex + "/10)</b>";
            }
        }

        if (yatirimFonuPaneli == null) return;

        float vaadedilenKazanc = fonaYatirilanToplamPara * 5f;
        if (yatirimFonuDurumText != null)
        {
            yatirimFonuDurumText.text =
                "<b>İlerleme: <color=#FFB000>" + yatirimFonuAdimIndex + "/10 Adım</color></b> | " +
                "Kasan: <b><color=#33FF66>" + (int)para + " TL</color></b> | " +
                "Fona Yatırılan: <b><color=#33E0E0>" + (int)fonaYatirilanToplamPara + " TL</color></b>\n" +
                "<color=#2E9E4F><i>Ersan Seçil'in 5x Vaadi: " + (int)vaadedilenKazanc + " TL | Referanslar: Ferhat Kerim, Ayla Torun, Francesco Mesilla</i></color>";
        }

        if (yatirimFonuAdimListesiText != null)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < YATIRIM_FONU_ADIM_ADLARI.Length; i++)
            {
                string tutarStr = ((int)YATIRIM_FONU_ADIM_TUTARLARI[i]).ToString("N0") + " TL";
                if (i < yatirimFonuAdimIndex)
                {
                    sb.AppendLine("<color=#33FF66>[+ TAMAMLANDI] " + YATIRIM_FONU_ADIM_ADLARI[i] + " (" + tutarStr + ")</color>");
                }
                else if (i == yatirimFonuAdimIndex)
                {
                    sb.AppendLine("<b><color=#FFB000>[> SIRADAKİ ADIM] " + YATIRIM_FONU_ADIM_ADLARI[i] + " — " + tutarStr + "</color></b>");
                }
                else
                {
                    sb.AppendLine("<color=#2E9E4F>[  KİLİTLİ] " + YATIRIM_FONU_ADIM_ADLARI[i] + " (" + tutarStr + ")</color>");
                }
            }
            yatirimFonuAdimListesiText.text = sb.ToString();
        }

        if (yatirimFonuYatirBtn != null)
        {
            TMP_Text yt = yatirimFonuYatirBtn.GetComponentInChildren<TMP_Text>();
            Image yImg = yatirimFonuYatirBtn.GetComponent<Image>();
            if (yatirimFonuAdimIndex < YATIRIM_FONU_ADIM_TUTARLARI.Length)
            {
                float gereken = YATIRIM_FONU_ADIM_TUTARLARI[yatirimFonuAdimIndex];
                bool yeterli = (para >= gereken);
                yatirimFonuYatirBtn.interactable = true;
                if (yImg != null) yImg.color = yeterli ? new Color(0.14f, 0.55f, 0.30f, 1f) : new Color(0.28f, 0.28f, 0.36f, 1f);
                if (yt != null)
                {
                    yt.text = "<b>ADIM " + (yatirimFonuAdimIndex + 1) + "/10 YATIR: " + ((int)gereken).ToString("N0") + " TL</b>" +
                              (yeterli ? " <color=#33FF66>[HEMEN YATIR]</color>" : " <color=#FF4D4D>[Para Biriktir]</color>");
                }
            }
            else
            {
                yatirimFonuYatirBtn.interactable = false;
                if (yt != null) yt.text = "<b>10/10 ADIM TAMAMLANDI!</b>";
            }
        }
    }

    public void YatirimFonuAdimYatir()
    {
        if (dorduncuSeviyeBitti || yatirimFonuAdimIndex >= YATIRIM_FONU_ADIM_TUTARLARI.Length) return;

        float gereken = YATIRIM_FONU_ADIM_TUTARLARI[yatirimFonuAdimIndex];
        if (para < gereken)
        {
            YetersizBakiyeUyarisiGoster(gereken);
            if (yatirimFonuDurumText != null)
            {
                yatirimFonuDurumText.text =
                    "<color=#FF4D4D><b>[YETERSİZ BAKİYE!]</b> " + YATIRIM_FONU_ADIM_ADLARI[yatirimFonuAdimIndex] +
                    " için <b>" + ((int)gereken).ToString("N0") + " TL</b> gerekiyor! (Mevcut: " + (int)para + " TL)</color>\n" +
                    "<i>Geri dönüp Kurban Listesi'nden hedefleri dolandırarak para biriktir!</i>";
            }
            return;
        }

        para -= gereken;
        if (para < 0f) para = 0f;
        fonaYatirilanToplamPara += gereken;
        yatirimFonuAdimIndex++;

        UIGuncelle(true);
        EnvanterGuncelle();
        YatirimFonuPaneliniGuncelle();

        // 10 aşamalı görev tamamlandığında Ersan Seçil yurt dışına kaçar ve 4. Seviye biter!
        if (yatirimFonuAdimIndex >= YATIRIM_FONU_ADIM_TUTARLARI.Length)
        {
            dorduncuSeviyeBitti = true;
            ErsanSecilKactiSonucuGoster();
        }
    }

    public void ErsanSecilKactiSonucuGoster()
    {
        DorduncuSeviyePanelleriniHazirla();
        dorduncuSeviyeBitti = true;

        if (ersanSecilSonucText != null)
        {
            ersanSecilSonucText.text =
                "<color=#FF4D4D><b>Ersan Seçil'e ulaşamıyorsun. Yakınlarına ulaştığında ise yurt dışına kaçtığını söylediler. Emniyet soruşturma başlattı ve yatırdığın tüm parayı kaybettin.</b></color>\n\n" +
                "<size=18><color=#FFB000>Fona Yatırılıp Kaybedilen Toplam Tutar: " + ((int)fonaYatirilanToplamPara).ToString("N0") + " TL</color>\n" +
                "<color=#33FF66>* 4. SEVİYE BİTTİ *</color></size>";
        }

        if (ersanSecilSonucPaneli != null)
        {
            SadeceAktifPaneliGoster(ersanSecilSonucPaneli);
            if (Application.isPlaying)
            {
                StartCoroutine(ErsanSecilSonucFadeInRoutine());
            }
            else if (ersanSecilSonucCanvasGroup != null)
            {
                ersanSecilSonucCanvasGroup.alpha = 1f;
                ersanSecilSonucCanvasGroup.interactable = true;
            }
        }
    }

    private IEnumerator ErsanSecilSonucFadeInRoutine()
    {
        if (ersanSecilSonucPaneli == null) yield break;
        if (ersanSecilSonucCanvasGroup == null)
            ersanSecilSonucCanvasGroup = ersanSecilSonucPaneli.GetComponent<CanvasGroup>() ?? ersanSecilSonucPaneli.AddComponent<CanvasGroup>();

        ersanSecilSonucCanvasGroup.alpha = 0f;
        ersanSecilSonucCanvasGroup.interactable = false;
        ersanSecilSonucCanvasGroup.blocksRaycasts = true;

        float gecen = 0f;
        float sure = 2.2f; // Yavaş ve geçişli dramatik açılış
        while (gecen < sure)
        {
            gecen += Time.deltaTime;
            float oran = Mathf.Clamp01(gecen / sure);
            // SmoothStep ile daha yumuşak geçiş
            ersanSecilSonucCanvasGroup.alpha = oran * oran * (3f - 2f * oran);
            yield return null;
        }
        ersanSecilSonucCanvasGroup.alpha = 1f;
        ersanSecilSonucCanvasGroup.interactable = true;
    }

    public void BesinciSeviyeGecisiniBaslat()
    {
        if (ersanSecilSonucPaneli != null) ersanSecilSonucPaneli.SetActive(false);
        StartCoroutine(BesinciSeviyeGecisRoutine());
    }

    private IEnumerator BesinciSeviyeGecisRoutine()
    {
        if (seviyeGecisPaneli == null && oyunIciGrubu != null)
        {
            Transform sp = oyunIciGrubu.transform.Find("Seviye_Gecis_Paneli");
            if (sp != null) seviyeGecisPaneli = sp.gameObject;
        }

        if (seviyeGecisPaneli != null)
        {
            SadeceAktifPaneliGoster(seviyeGecisPaneli);

            if (seviyeGecisCanvasGroup == null)
                seviyeGecisCanvasGroup = seviyeGecisPaneli.GetComponent<CanvasGroup>();
            if (seviyeGecisText == null)
                seviyeGecisText = seviyeGecisPaneli.GetComponentInChildren<TMP_Text>();

            if (seviyeGecisText != null)
                seviyeGecisText.text = "<b>5. SEVİYE</b>";

            if (seviyeGecisCanvasGroup != null)
            {
                seviyeGecisCanvasGroup.alpha = 0f;
                float t = 0f;
                while (t < 0.6f)
                {
                    t += Time.deltaTime;
                    seviyeGecisCanvasGroup.alpha = Mathf.Clamp01(t / 0.6f);
                    yield return null;
                }
                seviyeGecisCanvasGroup.alpha = 1f;

                yield return new WaitForSeconds(1.2f);

                t = 0f;
                float fadeOutSure = 1.8f;
                while (t < fadeOutSure)
                {
                    t += Time.deltaTime;
                    seviyeGecisCanvasGroup.alpha = Mathf.Clamp01(1f - (t / fadeOutSure));
                    yield return null;
                }
                seviyeGecisCanvasGroup.alpha = 0f;
            }
            else
            {
                yield return new WaitForSeconds(2.5f);
            }

            seviyeGecisPaneli.SetActive(false);
        }

        // 5. Seviye başlar: Mutluluk %30'a düşer, Emniyet denetimi yüzünden risk barı %80'e yükselir, Rüşvet (50.000 TL) ve Bağış (30.000 TL) pahalanır!
        dorduncuSeviyeBitti = true;
        besinciSeviyeAktif = true;
        besinciSeviyeToparlanmaTamamlandi = false;
        mutluluk = 30f;
        riskSeviyesi = 80f;

        AnaOyunEkraninaDon();
        CokluSlotBarHazirla();
        if (cokluSlotBarObjesi != null) cokluSlotBarObjesi.SetActive(true);
        CokluSlotBarGuncelle();
        SecenekButonlariniGizle();
        suankiKurban = null;
        if (kurbanFotoButonuObjesi != null) kurbanFotoButonuObjesi.SetActive(false);

        if (diyalogText != null)
        {
            diyalogText.text =
                "<b><color=#FF4D4D>* 5. SEVİYE BAŞLADI: EMNİYET DENETİMİ VE TOPARLANMA *</color></b>\n\n" +
                "• Ersan Seçil skandalından sonra <b>Mutluluğun %30'a düştü</b> ve emniyet soruşturması yüzünden <b>Risk Barın %80'e yükseldi!</b>\n" +
                "• Emniyet denetimleri sıkılaştığı için artık <b>Bağış 30.000 TL</b>, <b>Rüşvet 50.000 TL</b> oldu.\n" +
                "• <b>Hedef:</b> Risk barını <b>%30'a düşürene kadar</b> çok ince ayarla ve dikkatli şekilde dolandırıcılık işlemlerine devam et ve kendini toparla!";
        }
        UIGuncelle(true);
        if (!sekizinciSeviyeAktif) OyunuKaydet();
    }

    // =========================================================================
    // 5. SEVİYE: TOPARLANMA SONRASI AŞK, 7 DİYALOG TAVLAMA & KIZ ARKADAŞ BİLGİ PANELİ
    // =========================================================================
    private void KizArkadasVerisiniHazirla()
    {
        if (kizArkadasVerisi != null && kizArkadasVerisi.seviye2Asamalari != null && kizArkadasVerisi.seviye2Asamalari.Length == 7)
            return;

        kizArkadasVerisi = new KurbanVerisi
        {
            kurbanTanimi = "Defne Karahan (29)",
            baslangicCumlesi = "Merhaba, bu tablodaki eski taş bina detayına uzun süredir bakıyorsunuz...",
            dogruRiskSeviyesi = 2,
            temelOdul = 0f,
            hikayeNotu = "Tarihi yapılarla ilgilenen, gösterişten uzak, sakin ve seçici bir mimar.",
            detayliIstihbarat =
                "<b>AD SOYAD:</b> Defne Karahan (29)\n" +
                "<b>MESLEK:</b> Restorasyon Mimarı (Galata'da küçük bir ofiste çalışıyor)\n\n" +
                "<b>KİŞİSEL NOTLAR & ALIŞKANLIKLAR:</b>\n" +
                "• Hafta sonları kalabalık AVM ve gece kulüpleri yerine sahaf sokaklarında yürüyüp küçük kafelerde sade filtre kahve içmeyi sever.\n" +
                "• Evinde üç bacaklı sahiplendiği tekir kedisi <b>Poyraz</b> ile yaşıyor; hayvanlara duyarlı insanlara hemen ısınıyor.\n" +
                "• Gösterişli spor arabalardan, marka saatlerden ve para övünmesinden hiç hoşlanmaz; samimi dinleyen insanlara değer verir.\n" +
                "• Akşamları plak çalarında eski caz kayıtları (özellikle Bill Evans) dinler.\n" +
                "• En büyük hayali, ileride <b>Ayvalık</b>'ta eski bir taş evi restore edip küçük bir kıyı kütüphanesi açmak.",
            seviye2Asamalari = new CokAdimliAsama[]
            {
                // 1/7: İlk izlenim (Tarihi mimari & samimiyet)
                AsamaOlustur(
                    "Merhaba, bu tablodaki eski taş kemer detayına epey uzun baktınız. İlginizi ne çekti?",
                    "Taş işçiliği ve eski dönem restorasyon dokusu bana çok huzurlu geliyor.",
                    "Bu tablonun müzayede fiyatı yüksekmiş, yatırım amaçlı alıp salonuma asmayı düşündüm.",
                    "Aslında galerideki en pahalı eser hangisiyse ona bakıp biraz vakit geçiriyorum.", 1,
                    "Gerçekten mi? Çoğu kişi sadece fiyat etiketine bakıp geçiyor, hoşuma gitti!",
                    "Anladım... Sanatı sadece fiyat etiketiyle ölçenlerle pek ortak noktam olmuyor."),
                // 2/7: Kahve / mekan seçimi (Sessiz kafe & filtre kahve)
                AsamaOlustur(
                    "Sergi biraz kalabalıklaştı. Eğer vaktiniz varsa bir şeyler içip sohbet edelim mi?",
                    "Harika olur, arka sokaktaki sakin kafede taze filtre kahve içip konuşalım.",
                    "Süper fikir, boğazdaki en lüks kulübe gidip VIP locada şampanya açtıralım.",
                    "Büyük alışveriş merkezindeki popüler zincir kafeye geçip kalabalığı izleyelim bence.", 1,
                    "Arka sokaktaki sakin kafe ve filtre kahve mi? Tam benim kafamdasınız!",
                    "VIP loca ve kalabalık mekanlar beni çok yoruyor, galiba başka zamana kalsın."),
                // 3/7: Gösteriş vs mütevazı duruş
                AsamaOlustur(
                    "Merak ettim, yoğun iş temposundan kaçmak istediğinizde hafta sonları neler yaparsınız?",
                    "Yeni aldığım spor arabayla sahil turu atıp lüks mekanlarda boy gösteririm.",
                    "Eski sahaf sokaklarında kitap karıştırıp sessiz köşelerde biraz kafa dinlerim.",
                    "Özel yat kiralayıp arkadaşlarımla sabaha kadar yüksek müzikli partiler veririm.", 2,
                    "Sahaf sokaklarında kaybolmak gibisi yok! Hangi kitapları okuduğunuzu merak ettim.",
                    "Gösterişli partiler ve spor araba muhabbeti hiç bana göre değil maalesef."),
                // 4/7: Kedi / Poyraz hassasiyeti
                AsamaOlustur(
                    "Kusura bakmayın telefonuma baktım, evde kedim Poyraz yalnız kaldı da aklım onda.",
                    "Evde hayvan beslemek çok zahmetli, bence bir an önce başkasına sahiplendirmelisiniz.",
                    "Ben kedilerden pek hoşlanmam, üstüm başım tüy olunca bütün keyfim kaçıyor.",
                    "Çok tatlıymış, sokaktan sahiplenilen canların sevgisi ve sadakati bambaşka oluyor.", 3,
                    "Poyraz'ı anlamanız beni çok mutlu etti, üç bacaklı ama evin neşesi!",
                    "Poyraz benim ailem gibi... Hayvanlara böyle bakan biriyle anlaşmam mümkün değil."),
                // 5/7: Müzik zevki (Plak & caz)
                AsamaOlustur(
                    "Bu arada akşamları evde çalışırken ya da dinlenirken nasıl müzikler açarsınız?",
                    "Yüksek sesli elektronik kulüp müzikleri açıp sabaha kadar ritim tutarım hep.",
                    "Eski plaklardan sakin caz melodileri, özellikle piyano ağırlıklı parçalar çok yakışıyor.",
                    "Müzik dinlemekle pek aram yok, genelde borsa ekranlarını ve haberleri açarım.", 2,
                    "Plakta piyano cazı mı?! Evde Bill Evans plaklarım var, inanamıyorum!",
                    "Borsa ekranı veya kulüp gürültüsü mü? Ruhlarımız pek uyuşmuyor sanırım."),
                // 6/7: Dürüstlük & dinleme
                AsamaOlustur(
                    "Açık konuşayım, son zamanlarda insanlar hep kendini övüyor. Sizin hayatta önceliğiniz nedir?",
                    "Karşımdakini gerçekten dinlemek, samimi olmak ve güven veren sakin bir hayat kurmak.",
                    "Her masada en güçlü ve en zengin insan olarak dikkatleri üzerime çekmek.",
                    "Kimseye fazla bağlanmadan sürekli yeni çevrelerde popülerliğimi ve statümü artırmak.", 1,
                    "Bu kadar içten ve gösterişsiz konuşan birine uzun zamandır rastlamamıştım...",
                    "Statü ve güç takıntısı olan insanlardan çok yoruldum, burada duralım bence."),
                // 7/7: Meslek sorusu (Söyleyip söylememek oyuncuya kalır — tüm cevaplar aynı sonuca çıkar ama oyuncu bunu bilmez!)
                AsamaOlustur(
                    "Son bir şey merak ediyorum: Asıl mesleğin nedir, hayatını tam olarak ne yaparak kazanıyorsun?",
                    "Bağımsız finansal danışmanlık ve dijital portföy yönetimi yapıyorum, oldukça esnek çalışıyorum.",
                    "İş hayatımı özel hayatımdan ayrı tutuyorum, bunu zamanla sana daha rahat anlatmak isterim.",
                    "Yurt dışı bağlantılı özel kriz ve tahsilat danışmanlığı yapıyorum, bazen geç çalışıyorum.", 1,
                    "Anladım, dürüstlüğüne ve tarzına güveniyorum. Seninle daha çok vakit geçirmek istiyorum!",
                    "Anladım, dürüstlüğüne ve tarzına güveniyorum. Seninle daha çok vakit geçirmek istiyorum!")
            }
        };
    }

    public void BesinciSeviyeAskPanelleriniHazirla()
    {
        if (oyunIciGrubu == null) return;
        KizArkadasVerisiniHazirla();

        // 1) AŞK TANIŞMA PANELİ ("Bir Kadınla Tanıştın ve Aşık Oldun!")
        if (askTanismaPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Ask_Tanisma_Paneli");
            if (mevcut != null)
            {
                askTanismaPaneli = mevcut.gameObject;
            }
            else
            {
                askTanismaPaneli = new GameObject("Ask_Tanisma_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                askTanismaPaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var rt = askTanismaPaneli.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(760f, 380f);

                Tema.PanelStili2(askTanismaPaneli);

                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(askTanismaPaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(0f, 136f);
                bRt.sizeDelta = new Vector2(700f, 44f);

                var bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true;
                bTmp.fontSizeMin = 14f;
                bTmp.fontSizeMax = 22f;
                bTmp.alignment = TextAlignmentOptions.Center;
                bTmp.color = new Color(1f, 0.55f, 0.78f, 1f);
                bTmp.text = "<b>* BİR KADINLA TANIŞTIN VE AŞIK OLDUN! *</b>";

                GameObject icerikGo = new GameObject("Icerik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                icerikGo.transform.SetParent(askTanismaPaneli.transform, false);
                var iRt = icerikGo.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0.5f, 0.5f);
                iRt.anchorMax = new Vector2(0.5f, 0.5f);
                iRt.pivot = new Vector2(0.5f, 0.5f);
                iRt.anchoredPosition = new Vector2(0f, 14f);
                iRt.sizeDelta = new Vector2(690f, 170f);

                var iTmp = icerikGo.GetComponent<TextMeshProUGUI>();
                iTmp.enableAutoSizing = true;
                iTmp.fontSizeMin = 11f;
                iTmp.fontSizeMax = 15.5f;
                iTmp.alignment = TextAlignmentOptions.Center;
                iTmp.color = Tema.AnaYazi;
                iTmp.text =
                    "Emniyet baskısını atlatıp risk barını <b>%30'a düşürdüğün</b> akşam, kafa dağıtmak için girdiğin bir sanat galerisinde " +
                    "<b><color=#FF88CC>Defne Karahan (29)</color></b> ile tanıştın ve ilk görüşte ona aşık oldun!\n\n" +
                    "• Sol üstteki <b><color=#FFB000>[Fotoğraf / Detaylı Bilgi]</color></b> butonundan Defne'nin kişisel bilgilerini dikkatlice oku.\n" +
                    "• <b>7 diyalogda</b> onu tavlamayı başarırsan menüne <b>Kız Arkadaş Bilgi Paneli</b> eklenecek!\n" +
                    "• <color=#FF4D4D><b>DİKKAT:</b> Eğer yanlış cevap verip onu tavlayamazsan mutluluğun %0'a düşer ve oyun biter!</color>";

                GameObject baslaGo = new GameObject("Button_AskBasla", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                baslaGo.transform.SetParent(askTanismaPaneli.transform, false);
                var dRt = baslaGo.GetComponent<RectTransform>();
                dRt.anchorMin = new Vector2(0.5f, 0.5f);
                dRt.anchorMax = new Vector2(0.5f, 0.5f);
                dRt.pivot = new Vector2(0.5f, 0.5f);
                dRt.anchoredPosition = new Vector2(0f, -124f);
                dRt.sizeDelta = new Vector2(380f, 54f);

                baslaGo.GetComponent<Image>().color = new Color(0.68f, 0.18f, 0.44f, 1f);

                GameObject dtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                dtGo.transform.SetParent(baslaGo.transform, false);
                var dtRt = dtGo.GetComponent<RectTransform>();
                dtRt.anchorMin = Vector2.zero;
                dtRt.anchorMax = Vector2.one;
                dtRt.offsetMin = new Vector2(8f, 4f);
                dtRt.offsetMax = new Vector2(-8f, -4f);

                var dtTmp = dtGo.GetComponent<TextMeshProUGUI>();
                dtTmp.enableAutoSizing = true;
                dtTmp.fontSizeMin = 11f;
                dtTmp.fontSizeMax = 15.5f;
                dtTmp.alignment = TextAlignmentOptions.Center;
                dtTmp.color = Tema.AnaYazi;
                dtTmp.text = "<b>DEFNE İLE KONUŞMAYA BAŞLA (7 DİYALOG)</b>";
            }
        }
        if (askTanismaPaneli != null)
        {
            Transform bT = askTanismaPaneli.transform.Find("Button_AskBasla");
            if (bT != null)
            {
                Button bb = bT.GetComponent<Button>();
                if (bb != null)
                {
                    bb.onClick = new Button.ButtonClickedEvent();
                    bb.onClick.AddListener(KizArkadasTavlamaBaslat);
                }
            }
        }

        // 2) SAĞ MENÜ BUTONU: Button_KizArkadas (Tavladıktan sonra açılır)
        if (kurbanPaneli != null && kizArkadasButonuObjesi == null)
        {
            Transform mevcutBtn = kurbanPaneli.transform.Find("Button_KizArkadas");
            if (mevcutBtn != null)
            {
                kizArkadasButonuObjesi = mevcutBtn.gameObject;
            }
            else
            {
                kizArkadasButonuObjesi = new GameObject("Button_KizArkadas", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                kizArkadasButonuObjesi.transform.SetParent(kurbanPaneli.transform, false);

                var bRt = kizArkadasButonuObjesi.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(280f, -56f);
                bRt.sizeDelta = new Vector2(190f, 28f);

                Tema.ButonStili2(kizArkadasButonuObjesi.GetComponent<Button>(), Tema.Rol.Normal);

                GameObject bTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                bTxtGo.transform.SetParent(kizArkadasButonuObjesi.transform, false);
                var btRt = bTxtGo.GetComponent<RectTransform>();
                btRt.anchorMin = Vector2.zero;
                btRt.anchorMax = Vector2.one;
                btRt.offsetMin = new Vector2(4f, 2f);
                btRt.offsetMax = new Vector2(-4f, -2f);

                var btTmp = bTxtGo.GetComponent<TextMeshProUGUI>();
                btTmp.enableAutoSizing = true;
                btTmp.fontSizeMin = 8.5f;
                btTmp.fontSizeMax = 12f;
                btTmp.alignment = TextAlignmentOptions.Center;
                btTmp.color = Tema.AnaYazi;
                btTmp.text = "<b>Kız Arkadaş: Defne</b>";
            }
        }
        if (kizArkadasButonuObjesi != null)
        {
            Button kaBtn = kizArkadasButonuObjesi.GetComponent<Button>();
            if (kaBtn != null)
            {
                kaBtn.onClick = new Button.ButtonClickedEvent();
                kaBtn.onClick.AddListener(() => KizArkadasPaneliAcKapat(true));
            }
            kizArkadasButonuObjesi.SetActive(kizArkadasTavlandi);
        }

        // 3) KIZ ARKADAŞ BİLGİ PANELİ (Mutluluk & Şüphe Barları + 3 Etkinlik Butonu)
        if (kizArkadasBilgiPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Kiz_Arkadas_Bilgi_Paneli");
            if (mevcut != null)
            {
                // Eski panelde yeni barlar/etkinlik butonları yoksa yenisini oluştur
                if (mevcut.Find("Btn_DefneEtkinlik_0") == null)
                {
                    DestroyImmediate(mevcut.gameObject);
                }
                else
                {
                    kizArkadasBilgiPaneli = mevcut.gameObject;
                }
            }
        }
        else if (kizArkadasBilgiPaneli.transform.Find("Btn_DefneEtkinlik_0") == null)
        {
            DestroyImmediate(kizArkadasBilgiPaneli);
            kizArkadasBilgiPaneli = null;
        }

        if (kizArkadasBilgiPaneli == null)
        {
            kizArkadasBilgiPaneli = new GameObject("Kiz_Arkadas_Bilgi_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            kizArkadasBilgiPaneli.transform.SetParent(oyunIciGrubu.transform, false);

            var rt = kizArkadasBilgiPaneli.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(780f, 415f);

            Tema.PanelStili2(kizArkadasBilgiPaneli);

            // Başlık
            GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            baslikGo.transform.SetParent(kizArkadasBilgiPaneli.transform, false);
            var bRt = baslikGo.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0.5f, 0.5f);
            bRt.anchorMax = new Vector2(0.5f, 0.5f);
            bRt.pivot = new Vector2(0.5f, 0.5f);
            bRt.anchoredPosition = new Vector2(0f, 178f);
            bRt.sizeDelta = new Vector2(720f, 34f);

            var bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
            bTmp.enableAutoSizing = true;
            bTmp.fontSizeMin = 13f;
            bTmp.fontSizeMax = 20f;
            bTmp.alignment = TextAlignmentOptions.Center;
            bTmp.color = new Color(1f, 0.62f, 0.82f, 1f);
            bTmp.text = "<b>* KIZ ARKADAŞ PANELİ: DEFNE KARAHAN *</b>";

            // 1) Defne Mutluluk Barı (Sol Üst)
            GameObject mBg = new GameObject("Defne_Mutluluk_BarBg", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            mBg.transform.SetParent(kizArkadasBilgiPaneli.transform, false);
            var mBgRt = mBg.GetComponent<RectTransform>();
            mBgRt.anchorMin = new Vector2(0.5f, 0.5f);
            mBgRt.anchorMax = new Vector2(0.5f, 0.5f);
            mBgRt.pivot = new Vector2(0.5f, 0.5f);
            mBgRt.anchoredPosition = new Vector2(-180f, 134f);
            mBgRt.sizeDelta = new Vector2(330f, 26f);
            mBg.GetComponent<Image>().color = new Color(0.22f, 0.14f, 0.20f, 1f);

            GameObject mFill = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            mFill.transform.SetParent(mBg.transform, false);
            var mFillRt = mFill.GetComponent<RectTransform>();
            mFillRt.anchorMin = new Vector2(0f, 0f);
            mFillRt.anchorMax = new Vector2(0.7f, 1f);
            mFillRt.offsetMin = Vector2.zero;
            mFillRt.offsetMax = Vector2.zero;
            defneMutlulukBarFill = mFill.GetComponent<Image>();
            defneMutlulukBarFill.color = new Color(0.22f, 0.78f, 0.48f, 1f);

            GameObject mTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            mTxtGo.transform.SetParent(mBg.transform, false);
            var mTxtRt = mTxtGo.GetComponent<RectTransform>();
            mTxtRt.anchorMin = Vector2.zero;
            mTxtRt.anchorMax = Vector2.one;
            mTxtRt.offsetMin = Vector2.zero;
            mTxtRt.offsetMax = Vector2.zero;
            defneMutlulukBarText = mTxtGo.GetComponent<TextMeshProUGUI>();
            defneMutlulukBarText.enableAutoSizing = true;
            defneMutlulukBarText.fontSizeMin = 9.5f;
            defneMutlulukBarText.fontSizeMax = 13f;
            defneMutlulukBarText.alignment = TextAlignmentOptions.Center;
            defneMutlulukBarText.color = Tema.AnaYazi;

            // 2) Defne Şüphe Barı (Sağ Üst - Risk Barı gibi!)
            GameObject sBg = new GameObject("Defne_Suphe_BarBg", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            sBg.transform.SetParent(kizArkadasBilgiPaneli.transform, false);
            var sBgRt = sBg.GetComponent<RectTransform>();
            sBgRt.anchorMin = new Vector2(0.5f, 0.5f);
            sBgRt.anchorMax = new Vector2(0.5f, 0.5f);
            sBgRt.pivot = new Vector2(0.5f, 0.5f);
            sBgRt.anchoredPosition = new Vector2(180f, 134f);
            sBgRt.sizeDelta = new Vector2(330f, 26f);
            sBg.GetComponent<Image>().color = new Color(0.22f, 0.14f, 0.16f, 1f);

            GameObject sFill = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            sFill.transform.SetParent(sBg.transform, false);
            var sFillRt = sFill.GetComponent<RectTransform>();
            // Geri Dön Butonu
            GameObject kapatGo = new GameObject("Button_KizArkadasKapat", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            kapatGo.transform.SetParent(kizArkadasBilgiPaneli.transform, false);
            var kpRt = kapatGo.GetComponent<RectTransform>();
            kpRt.anchorMin = new Vector2(0.5f, 0.5f);
            kpRt.anchorMax = new Vector2(0.5f, 0.5f);
            kpRt.pivot = new Vector2(0.5f, 0.5f);
            kpRt.anchoredPosition = new Vector2(0f, -166f);
            kpRt.sizeDelta = new Vector2(260f, 38f);

            kapatGo.GetComponent<Image>().color = new Color(0.55f, 0.16f, 0.28f, 1f);

            GameObject kptGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            kptGo.transform.SetParent(kapatGo.transform, false);
            var kptRt = kptGo.GetComponent<RectTransform>();
            kptRt.anchorMin = Vector2.zero;
            kptRt.anchorMax = Vector2.one;
            kptRt.offsetMin = Vector2.zero;
            kptRt.offsetMax = Vector2.zero;

            var kptTmp = kptGo.GetComponent<TextMeshProUGUI>();
            kptTmp.enableAutoSizing = true;
            kptTmp.fontSizeMin = 10f;
            kptTmp.fontSizeMax = 14f;
            kptTmp.alignment = TextAlignmentOptions.Center;
            kptTmp.color = Tema.AnaYazi;
            kptTmp.text = "<b>GERİ DÖN</b>";
        }
        if (kizArkadasBilgiPaneli != null)
        {
            if (kizArkadasBilgiText == null)
            {
                Transform blT = kizArkadasBilgiPaneli.transform.Find("Bilgi_Text");
                if (blT != null) kizArkadasBilgiText = blT.GetComponent<TMP_Text>();
            }
            Transform mBgT = kizArkadasBilgiPaneli.transform.Find("Defne_Mutluluk_BarBg");
            if (mBgT != null)
            {
                Transform mf = mBgT.Find("Fill");
                if (mf != null) defneMutlulukBarFill = mf.GetComponent<Image>();
                Transform mt = mBgT.Find("Text");
                if (mt != null) defneMutlulukBarText = mt.GetComponent<TMP_Text>();
            }
            Transform sBgT = kizArkadasBilgiPaneli.transform.Find("Defne_Suphe_BarBg");
            if (sBgT != null)
            {
                Transform sf = sBgT.Find("Fill");
                if (sf != null) defneSupheBarFill = sf.GetComponent<Image>();
                Transform st = sBgT.Find("Text");
                if (st != null) defneSupheBarText = st.GetComponent<TMP_Text>();
            }
            for (int i = 0; i < 3; i++)
            {
                int etkIdx = i;
                Transform eT = kizArkadasBilgiPaneli.transform.Find("Btn_DefneEtkinlik_" + i);
                if (eT != null)
                {
                    Button eb = eT.GetComponent<Button>();
                    if (eb != null)
                    {
                        eb.onClick = new Button.ButtonClickedEvent();
                        eb.onClick.AddListener(() => DefneEtkinlikYap(etkIdx));
                    }
                }
            }
            Transform kT = kizArkadasBilgiPaneli.transform.Find("Button_KizArkadasKapat");
            if (kT != null)
            {
                Button kb = kT.GetComponent<Button>();
                if (kb != null)
                {
                    kb.onClick = new Button.ButtonClickedEvent();
                    kb.onClick.AddListener(() => KizArkadasPaneliAcKapat(false));
                }
            }
        }
    }

    public void AskTanismaPaneliniAc()
    {
        BesinciSeviyeAskPanelleriniHazirla();
        if (askTanismaPaneli != null)
        {
            SadeceAktifPaneliGoster(askTanismaPaneli);
        }
    }

    public void KizArkadasTavlamaBaslat()
    {
        BesinciSeviyeAskPanelleriniHazirla();
        UcuncuSeviyePanelleriniHazirla();
        KizArkadasVerisiniHazirla();

        kizArkadasTavlamaAktif = true;
        kizArkadasAsamaIndex = 0;
        suankiKurban = kizArkadasVerisi;

        AnaOyunEkraninaDon();
        if (cokluSlotBarObjesi != null) cokluSlotBarObjesi.SetActive(false);
        if (kurbanFotoButonuObjesi != null)
        {
            kurbanFotoButonuObjesi.SetActive(true);
            KurbanFotoButonunuGuncelle();
        }
        SecenekButonlariniSifirla();
        if (miktarGirisPaneli != null) miktarGirisPaneli.SetActive(false);
        if (devamEtButonu != null) devamEtButonu.SetActive(false);

        var asama0 = kizArkadasVerisi.seviye2Asamalari[0];
        ButonYazilariniAyarla(asama0.secenek1Yazi, asama0.secenek2Yazi, asama0.secenek3Yazi);

        if (diyalogText != null)
        {
            diyalogText.text =
                "<b><color=#FF88CC>[AŞK TANIŞMASI | DİYALOG 1/7] Defne Karahan (29)</color></b>\n" +
                "<size=11><color=#33FF66><i>[İpucu: Sol üstteki Fotoğraf butonuna tıklayarak Defne'nin kişisel bilgilerini oku ve doğru cevabı seç!]</i></color></size>\n\n" +
                "<b>Defne:</b> <i>\"" + asama0.kurbanCumlesi + "\"</i>";
        }
        UIGuncelle(true);
    }

    private void KizArkadasDiyalogSecimiYap(int secilenButon)
    {
        if (kizArkadasVerisi == null || kizArkadasVerisi.seviye2Asamalari == null) return;
        int idx = Mathf.Clamp(kizArkadasAsamaIndex, 0, kizArkadasVerisi.seviye2Asamalari.Length - 1);
        var asama = kizArkadasVerisi.seviye2Asamalari[idx];

        bool sonSoruMu = (idx == kizArkadasVerisi.seviye2Asamalari.Length - 1);
        // 7. soruda mesleğini söyleyip söylememek kullanıcıya kalır; sonuç değişmez ama oyuncu bunu bilmez!
        bool dogruCevapMi = sonSoruMu || (secilenButon == asama.dogruSecenek);

        if (dogruCevapMi)
        {
            if (idx < kizArkadasVerisi.seviye2Asamalari.Length - 1)
            {
                kizArkadasAsamaIndex++;
                var sonraki = kizArkadasVerisi.seviye2Asamalari[kizArkadasAsamaIndex];

                if (diyalogText != null)
                {
                    diyalogText.text =
                        "<b><color=#33FF66>[+ DİYALOG " + (idx + 1) + "/7 BAŞARILI!]</color></b>\n" +
                        "<b>Defne:</b> \"" + asama.basariliTepki + "\"\n\n" +
                        "<b><color=#FF88CC>[DİYALOG " + (kizArkadasAsamaIndex + 1) + "/7]:</color></b>\n" +
                        "<b>Defne:</b> <i>\"" + sonraki.kurbanCumlesi + "\"</i>";
                }
                SecenekButonlariniSifirla();
                ButonYazilariniAyarla(sonraki.secenek1Yazi, sonraki.secenek2Yazi, sonraki.secenek3Yazi);
            }
            else
            {
                // 7/7 BAŞARILI -> Defne tavlandı! Kız Arkadaş Bilgi Paneli + Mutluluk/Şüphe barları açılır!
                kizArkadasTavlamaAktif = false;
                kizArkadasTavlandi = true;
                defneBaslangicGunu = suankiGun;
                defneMutluluk = 70f;
                defneSuphe = 15f;
                mutluluk = Mathf.Clamp(mutluluk + 40f, 0f, 100f);
                suankiKurban = null;

                string sonTepki = secilenButon == 2
                    ? "Anlıyorum, özel alanına saygı duyuyorum. Zamanla birbirimizi daha iyi tanırız!"
                    : "Yoğun bir işin varmış ama bana vakit ayırman çok hoşuma gitti!";

                BesinciSeviyeAskPanelleriniHazirla();
                AnaOyunEkraninaDon();
                CokluSlotBarGuncelle();
                SecenekButonlariniGizle();
                if (kurbanFotoButonuObjesi != null) kurbanFotoButonuObjesi.SetActive(false);

                if (diyalogText != null)
                {
                    diyalogText.text =
                        "<b>Defne:</b> \"" + sonTepki + "\"\n\n" +
                        "<b><color=#FF88CC>* TEBRİKLER! 7/7 DİYALOG BAŞARILI — DEFNE ARTIK SENİN KIZ ARKADAŞIN! *</color></b>\n" +
                        "• Mutluluğun <b>+%40</b> arttı! Sağ menüye <b><color=#FF88CC>Kız Arkadaş: Defne</color></b> paneli eklendi.\n" +
                        "• <color=#FFB000><b>DİKKAT:</b> Artık Defne'nin <b>Mutluluk</b> ve <b>Şüphe</b> barlarını da kontrol etmelisin! Şüphe yükselirse senden ayrılıp seni emniyete ihbar eder!</color>";
                }
                UIGuncelle(true);
                if (!sekizinciSeviyeAktif) OyunuKaydet();
            }
        }
        else
        {
            // TAVLAYAMADI -> Mutluluk %0'a düşer ve karakter kendini öldürdü yazısı ile oyun biter!
            kizArkadasTavlamaAktif = false;
            mutluluk = 0f;
            UIGuncelle(true);

            OyunBittiEkraniGoster(
                "OYUN BİTTİ",
                "Defne: \"" + asama.basarisizTepki + "\"\n\n" +
                "Onu tavlayamadın... Mutluluk durumun %0'a düştü. Defne seni bir daha görmek istemediğini söyleyip hayatından çıktı, geriye pişmanlık ve boşluk kaldı.\n\nOyun Bitti!"
            );
        }
    }

    public void KizArkadasPaneliAcKapat(bool ac)
    {
        BesinciSeviyeAskPanelleriniHazirla();
        if (ac)
        {
            if (kizArkadasBilgiPaneli != null)
            {
                KizArkadasBilgiPaneliniGuncelle();
                SadeceAktifPaneliGoster(kizArkadasBilgiPaneli);
            }
        }
        else
        {
            AnaOyunEkraninaDon();
            CokluSlotBarGuncelle();
        }
    }

    public void KizArkadasBilgiPaneliniGuncelle()
    {
        KizArkadasVerisiniHazirla();

        if (defneMutlulukBarFill != null)
        {
            var rt = defneMutlulukBarFill.GetComponent<RectTransform>();
            if (rt != null) rt.anchorMax = new Vector2(Mathf.Clamp01(defneMutluluk / 100f), 1f);
            defneMutlulukBarFill.color = defneMutluluk >= 50f
                ? new Color(0.20f, 0.78f, 0.45f, 1f)
                : (defneMutluluk >= 25f ? new Color(0.92f, 0.65f, 0.15f, 1f) : new Color(0.88f, 0.22f, 0.22f, 1f));
        }
        if (defneMutlulukBarText != null)
        {
            defneMutlulukBarText.text = "<b>Defne Mutluluk: %" + (int)defneMutluluk + "</b>";
        }

        if (defneSupheBarFill != null)
        {
            var rt = defneSupheBarFill.GetComponent<RectTransform>();
            if (rt != null) rt.anchorMax = new Vector2(Mathf.Clamp01(defneSuphe / 100f), 1f);
            defneSupheBarFill.color = defneSuphe > 50f
                ? new Color(0.92f, 0.18f, 0.18f, 1f)
                : (defneSuphe > 30f ? new Color(0.95f, 0.58f, 0.12f, 1f) : new Color(0.22f, 0.72f, 0.48f, 1f));
        }
        if (defneSupheBarText != null)
        {
            defneSupheBarText.text = "<b>Defne Şüphe: %" + (int)defneSuphe + (defneSuphe > 50f ? " [TEHLİKE!]" : "") + "</b>";
        }

        if (kizArkadasBilgiText != null && kizArkadasVerisi != null)
        {
            int toplamHak = GunlukDefneEventLimiti();
            int kalanHak = Mathf.Max(0, toplamHak - bugunYapilanDefneEventSayisi);
            string hakSatiri = "<b><color=#33FF66>Bugünkü Etkinlik Hakkı: " + kalanHak + "/" + toplamHak + "</color></b> " +
                               "<size=11>(Spor: " + toplamSporSayisi + " | Enerji İçeceği Bonusu: +" + bugunEnerjiIcecegiBonusEvent + ")</size>\n";

            string uyari = defneSuphe > 50f
                ? "<color=#FF4D4D><b>[UYARI!] Defne'nin şüphesi çok yükseldi! Hemen bir etkinlik yapmazsan senden ayrılıp seni emniyete ihbar edebilir!</b></color>\n"
                : "<color=#2E9E4F><i>Aşağıdaki etkinliklerle Defne ile vakit geçirip şüphesini düşürebilirsin. (Günlük hak dolduğunda gün biter!)</i></color>\n";

            kizArkadasBilgiText.text =
                hakSatiri + uyari + "\n" +
                "<b>AD SOYAD:</b> Defne Karahan (29) — Restorasyon Mimarı\n" +
                "<b>SEVDİKLERİ:</b> Sahaf sokakları, sade filtre kahve, kedisi Poyraz, Bill Evans caz plakları ve Ayvalık'ta kıyı kütüphanesi hayali.";
        }
    }

    public void DefneEtkinlikYap(int etkinlikIndex)
    {
        if (!kizArkadasTavlandi || oyunBittiMi) return;

        float supheDususu = 25f;
        float defneMutlulukArtis = 20f;
        float oyuncuMutlulukArtis = 10f;
        string etkinlikAdi = "Sahaf & Filtre Kahve Buluşması";

        if (etkinlikIndex == 1)
        {
            supheDususu = 30f;
            defneMutlulukArtis = 25f;
            oyuncuMutlulukArtis = 12f;
            etkinlikAdi = "Poyraz İle Yürüyüş & Caz Akşamı";
        }
        else if (etkinlikIndex == 2)
        {
            supheDususu = 35f;
            defneMutlulukArtis = 30f;
            oyuncuMutlulukArtis = 15f;
            etkinlikAdi = "Ayvalık Hayali & Boğaz Yemeği";
        }

        defneSuphe = Mathf.Clamp(defneSuphe - supheDususu, 0f, 100f);
        defneMutluluk = Mathf.Clamp(defneMutluluk + defneMutlulukArtis, 0f, 100f);
        mutluluk = Mathf.Clamp(mutluluk + oyuncuMutlulukArtis, 0f, 100f);
        bugunYapilanDefneEventSayisi++;

        int gunlukLimit = GunlukDefneEventLimiti();
        bool gunBitsinMi = (bugunYapilanDefneEventSayisi >= gunlukLimit);

        if (!gunBitsinMi)
        {
            int kalan = gunlukLimit - bugunYapilanDefneEventSayisi;
            sonGelistirmeBildirimi +=
                "<color=#FF88CC><b>[DEFNE İLE ETKİNLİK: " + etkinlikAdi + "]</b></color> " +
                "Şüphe <b>-%" + (int)supheDususu + "</b>, Mutluluk <b>+%" + (int)defneMutlulukArtis + "</b>! " +
                "<color=#33FF66>Bugün <b>" + kalan + " etkinlik hakkın daha</b> kaldı (Gün henüz bitmedi)!</color>\n";
            KizArkadasBilgiPaneliniGuncelle();
            UIGuncelle(true);
            return;
        }

        sonGelistirmeBildirimi +=
            "<color=#FF88CC><b>[DEFNE İLE ETKİNLİK: " + etkinlikAdi + "]</b></color> " +
            "Defne'nin şüphesi <b>-%" + (int)supheDususu + "</b> düştü (Şu an: %" + (int)defneSuphe + "), mutluluğu <b>+%" + (int)defneMutlulukArtis + "</b> arttı! " +
            "<i>(Bugünkü " + gunlukLimit + "/" + gunlukLimit + " etkinlik hakkın dolduğu için gün sona erdi ve yeni güne geçildi.)</i>\n";

        if (kizArkadasBilgiPaneli != null) kizArkadasBilgiPaneli.SetActive(false);
        UIGuncelle(true);

        // Günlük etkinlik hakkı dolduğunda gün biter ve geçişli şekilde yeni güne geçilir!
        if (Application.isPlaying)
        {
            StartCoroutine(GunBittiGecisRoutine(suankiGun, suankiGun + 1));
        }
        else
        {
            suankiGun++;
            gunIcindeTamamlananKurban = 0;
            bugunEnerjiIcecegiBonusEvent = 0;
            bugunYapilanDefneEventSayisi = 0;
            gunIcindeBagisSayisi = 0;
            LuksEsyaUcGunlukMutlulukUygula();
            CaylakGunlukEtkiUygula();
            UIGuncelle(true);
            UcuncuSeviyeAkisiniYonet();
        }
    }

    // =========================================================================
    // SOL ÜST GÜN SAYACI & DEFNE + 7 GÜN SONRASI İSİMSİZ NUMARA ŞANTAJI
    // =========================================================================
    public void GunSayaciVeSantajPanelleriniHazirla()
    {
        if (oyunIciGrubu == null) return;

        // 1) SOL ÜST GÜN SAYACI (3. Seviyeden itibaren gün parametresi oyuna girdiğinde aktif olur)
        if (kurbanPaneli != null && gunSayaciObjesi == null)
        {
            Transform mevcut = kurbanPaneli.transform.Find("Gun_Sayaci_Panel");
            if (mevcut != null)
            {
                gunSayaciObjesi = mevcut.gameObject;
            }
            else
            {
                gunSayaciObjesi = new GameObject("Gun_Sayaci_Panel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                gunSayaciObjesi.transform.SetParent(kurbanPaneli.transform, false);

                var gRt = gunSayaciObjesi.GetComponent<RectTransform>();
                gRt.anchorMin = new Vector2(0.5f, 0.5f);
                gRt.anchorMax = new Vector2(0.5f, 0.5f);
                gRt.pivot = new Vector2(0.5f, 0.5f);
                gRt.anchoredPosition = new Vector2(-312f, 166f);
                gRt.sizeDelta = new Vector2(165f, 30f);

                Tema.PanelStili2(gunSayaciObjesi, Tema.Kenarlik);

                GameObject gTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                gTxtGo.transform.SetParent(gunSayaciObjesi.transform, false);
                var gtRt = gTxtGo.GetComponent<RectTransform>();
                gtRt.anchorMin = Vector2.zero;
                gtRt.anchorMax = Vector2.one;
                gtRt.offsetMin = new Vector2(6f, 2f);
                gtRt.offsetMax = new Vector2(-6f, -2f);

                gunSayaciText = gTxtGo.GetComponent<TextMeshProUGUI>();
                gunSayaciText.enableAutoSizing = true;
                gunSayaciText.fontSizeMin = 9f;
                gunSayaciText.fontSizeMax = 13.5f;
                gunSayaciText.alignment = TextAlignmentOptions.Center;
                gunSayaciText.color = Tema.AnaYazi;
                gunSayaciText.text = "<b>GÜN 1</b>";
            }
        }
        if (gunSayaciObjesi != null)
        {
            var gRt = gunSayaciObjesi.GetComponent<RectTransform>();
            if (gRt != null)
            {
                gRt.anchoredPosition = new Vector2(-322f, 166f);
                gRt.sizeDelta = new Vector2(140f, 28f);
            }
            if (gunSayaciText == null)
                gunSayaciText = gunSayaciObjesi.GetComponentInChildren<TMP_Text>();
            Tema.PanelStili2(gunSayaciObjesi, Tema.Kenarlik);
            Transform altT = gunSayaciObjesi.transform.Find("Gun_AltEtiket_Text");
            GameObject altGo = altT != null ? altT.gameObject : new GameObject("Gun_AltEtiket_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            if (altT == null) altGo.transform.SetParent(gunSayaciObjesi.transform, false);
            RectTransform altRt = altGo.GetComponent<RectTransform>();
            altRt.anchorMin = new Vector2(0.5f, 0.5f);
            altRt.anchorMax = new Vector2(0.5f, 0.5f);
            altRt.pivot = new Vector2(0.5f, 0.5f);
            altRt.anchoredPosition = new Vector2(0f, 21f);
            altRt.sizeDelta = new Vector2(140f, 14f);
            gunAltEtiketText = altGo.GetComponent<TextMeshProUGUI>();
            Tema.MetinStili(gunAltEtiketText, false);
            gunAltEtiketText.color = Tema.SolukYazi;
            gunAltEtiketText.enableAutoSizing = true;
            gunAltEtiketText.fontSizeMin = 7f;
            gunAltEtiketText.fontSizeMax = 9f;
            gunAltEtiketText.alignment = TextAlignmentOptions.Center;
            gunAltEtiketText.raycastTarget = false;
            gunAltEtiketText.text = "SYS_CYCLE // DAY_" + suankiGun.ToString("00");
        }

        // 2) ŞANTAJI ÖDE BUTONU (Sağ menüde Kız Arkadaş butonunun hemen üstünde)
        if (kurbanPaneli != null && santajOdeButonuObjesi == null)
        {
            Transform mevcutBtn = kurbanPaneli.transform.Find("Button_SantajOde");
            if (mevcutBtn != null)
            {
                santajOdeButonuObjesi = mevcutBtn.gameObject;
            }
            else
            {
                santajOdeButonuObjesi = new GameObject("Button_SantajOde", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                santajOdeButonuObjesi.transform.SetParent(kurbanPaneli.transform, false);

                var bRt = santajOdeButonuObjesi.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(280f, -24f);
                bRt.sizeDelta = new Vector2(190f, 28f);

                Tema.ButonStili2(santajOdeButonuObjesi.GetComponent<Button>(), Tema.Rol.Tehlike);

                GameObject bTxtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                bTxtGo.transform.SetParent(santajOdeButonuObjesi.transform, false);
                var btRt = bTxtGo.GetComponent<RectTransform>();
                btRt.anchorMin = Vector2.zero;
                btRt.anchorMax = Vector2.one;
                btRt.offsetMin = new Vector2(4f, 2f);
                btRt.offsetMax = new Vector2(-4f, -2f);

                var btTmp = bTxtGo.GetComponent<TextMeshProUGUI>();
                btTmp.enableAutoSizing = true;
                btTmp.fontSizeMin = 8f;
                btTmp.fontSizeMax = 11.5f;
                btTmp.alignment = TextAlignmentOptions.Center;
                btTmp.color = Tema.AnaYazi;
                btTmp.text = "<b>Şantajı Öde</b>";
            }
        }
        if (santajOdeButonuObjesi != null)
        {
            Button sb = santajOdeButonuObjesi.GetComponent<Button>();
            if (sb != null)
            {
                sb.onClick = new Button.ButtonClickedEvent();
                sb.onClick.AddListener(SantajParasiOde);
            }
            santajOdeButonuObjesi.SetActive(isimsizSantajBasladi && !isimsizSantajOdendi);
        }

        // 3) İSİMSİZ NUMARA ŞANTAJ PANELİ
        if (isimsizSantajPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Isimsiz_Santaj_Paneli");
            if (mevcut != null)
            {
                isimsizSantajPaneli = mevcut.gameObject;
            }
            else
            {
                isimsizSantajPaneli = new GameObject("Isimsiz_Santaj_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                isimsizSantajPaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var rt = isimsizSantajPaneli.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(760f, 380f);

                Tema.PanelStili2(isimsizSantajPaneli, Tema.Tehlike);

                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(isimsizSantajPaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(0f, 138f);
                bRt.sizeDelta = new Vector2(700f, 44f);

                var bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true;
                bTmp.fontSizeMin = 14f;
                bTmp.fontSizeMax = 22f;
                bTmp.alignment = TextAlignmentOptions.Center;
                bTmp.color = new Color(1f, 0.30f, 0.30f, 1f);
                bTmp.text = "<b>[GİZLİ NUMARA] İSİMSİZ ŞANTAJ ARAMASI!</b>";

                GameObject icerikGo = new GameObject("Icerik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                icerikGo.transform.SetParent(isimsizSantajPaneli.transform, false);
                var iRt = icerikGo.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0.5f, 0.5f);
                iRt.anchorMax = new Vector2(0.5f, 0.5f);
                iRt.pivot = new Vector2(0.5f, 0.5f);
                iRt.anchoredPosition = new Vector2(0f, 14f);
                iRt.sizeDelta = new Vector2(690f, 175f);

                isimsizSantajText = icerikGo.GetComponent<TextMeshProUGUI>();
                isimsizSantajText.enableAutoSizing = true;
                isimsizSantajText.fontSizeMin = 11f;
                isimsizSantajText.fontSizeMax = 16f;
                isimsizSantajText.alignment = TextAlignmentOptions.Center;
                isimsizSantajText.color = Tema.AnaYazi;

                GameObject tamamGo = new GameObject("Button_SantajTamam", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                tamamGo.transform.SetParent(isimsizSantajPaneli.transform, false);
                var dRt = tamamGo.GetComponent<RectTransform>();
                dRt.anchorMin = new Vector2(0.5f, 0.5f);
                dRt.anchorMax = new Vector2(0.5f, 0.5f);
                dRt.pivot = new Vector2(0.5f, 0.5f);
                dRt.anchoredPosition = new Vector2(0f, -126f);
                dRt.sizeDelta = new Vector2(360f, 54f);

                tamamGo.GetComponent<Image>().color = new Color(0.68f, 0.16f, 0.16f, 1f);

                GameObject dtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                dtGo.transform.SetParent(tamamGo.transform, false);
                var dtRt = dtGo.GetComponent<RectTransform>();
                dtRt.anchorMin = Vector2.zero;
                dtRt.anchorMax = Vector2.one;
                dtRt.offsetMin = new Vector2(8f, 4f);
                dtRt.offsetMax = new Vector2(-8f, -4f);

                var dtTmp = dtGo.GetComponent<TextMeshProUGUI>();
                dtTmp.enableAutoSizing = true;
                dtTmp.fontSizeMin = 11f;
                dtTmp.fontSizeMax = 15.5f;
                dtTmp.alignment = TextAlignmentOptions.Center;
                dtTmp.color = Tema.AnaYazi;
                dtTmp.text = "<b>ANLADIM (20 GÜN SÜREN BAŞLADI)</b>";
            }
        }
        if (isimsizSantajPaneli != null)
        {
            if (isimsizSantajText == null)
            {
                Transform iT = isimsizSantajPaneli.transform.Find("Icerik_Text");
                if (iT != null) isimsizSantajText = iT.GetComponent<TMP_Text>();
            }
            Transform tBtn = isimsizSantajPaneli.transform.Find("Button_SantajTamam");
            if (tBtn != null)
            {
                Button tb = tBtn.GetComponent<Button>();
                if (tb != null)
                {
                    tb.onClick = new Button.ButtonClickedEvent();
                    tb.onClick.AddListener(IsimsizSantajKapat);
                }
            }
        }
    }

    public void IsimsizSantajBaslat()
    {
        GunSayaciVeSantajPanelleriniHazirla();
        isimsizSantajBasladi = true;
        isimsizSantajOdendi = false;
        santajSonGun = suankiGun + 20;
        santajIstenenMiktar = para > 0f ? Mathf.Round(para * 1.55f) : 100000f;

        if (isimsizSantajText != null)
        {
            isimsizSantajText.text =
                "İsimsiz bir numara aradı ve senin bugüne kadar yaptığın tüm dolandırıcılıklarla ilgili bilinmeyen ne varsa sana tek tek söyledi!\n\n" +
                "<i>\"<b><color=#FF4D4D>20 gün içinde</color></b> (Gün " + santajSonGun + " sonuna kadar) istediğim miktar olan " +
                "<b><color=#FFB000>" + ((int)santajIstenenMiktar).ToString("N0") + " TL</color></b>'yi bana vermezsen bu dosyayı emniyete veririm!\"</i>\n\n" +
                "<size=13><color=#2E9E4F>(İstenen Tutar: Mevcut servetinin 1.55 katı | Parayı topladığında sağdaki 'Şantajı Öde' butonuna bas!)</color></size>";
        }

        UIGuncelle(true);
        if (isimsizSantajPaneli != null)
        {
            SadeceAktifPaneliGoster(isimsizSantajPaneli);
        }
    }

    public void IsimsizSantajKapat()
    {
        AnaOyunEkraninaDon();
        CokluSlotBarGuncelle();
        UIGuncelle(true);
    }

    public void SantajParasiOde()
    {
        if (!isimsizSantajBasladi || isimsizSantajOdendi || oyunBittiMi) return;

        if (para >= santajIstenenMiktar)
        {
            para -= santajIstenenMiktar;
            if (para < 0f) para = 0f;
            isimsizSantajOdendi = true;
            UIGuncelle(true);

            // Şantaj işi bittiğinde 5. Seviye sona erer ve sıradaki seviye olan "6. SEVİYE" geçiş yazısı ekrana gelir!
            if (Application.isPlaying)
            {
                StartCoroutine(AltinciSeviyeGecisRoutine());
            }
            else
            {
                altinciSeviyeAktif = true;
                UIGuncelle(true);
                UcuncuSeviyeAkisiniYonet();
            }
        }
        else
        {
            YetersizBakiyeUyarisiGoster(santajIstenenMiktar);
            if (diyalogText != null)
            {
                float eksik = santajIstenenMiktar - para;
                int kalanGun = Mathf.Max(0, santajSonGun - suankiGun);
                diyalogText.text =
                    "<color=#FF4D4D><b>[YETERSİZ BAKİYE — ŞANTAJ ÖDENEMEDİ!]</b></color>\n" +
                    "İstenen Tutar: <b>" + ((int)santajIstenenMiktar).ToString("N0") + " TL</b> | " +
                    "Eksik: <b>" + ((int)eksik).ToString("N0") + " TL</b> | " +
                    "Kalan Süre: <b>" + kalanGun + " Gün</b>\n" +
                    "<i>Süre dolmadan dolandırıcılık yaparak kalan tutarı biriktir!</i>";
            }
        }
    }

    private IEnumerator AltinciSeviyeGecisRoutine()
    {
        if (seviyeGecisPaneli == null && oyunIciGrubu != null)
        {
            Transform sp = oyunIciGrubu.transform.Find("Seviye_Gecis_Paneli");
            if (sp != null) seviyeGecisPaneli = sp.gameObject;
        }

        if (seviyeGecisPaneli != null)
        {
            SadeceAktifPaneliGoster(seviyeGecisPaneli);

            if (seviyeGecisCanvasGroup == null)
                seviyeGecisCanvasGroup = seviyeGecisPaneli.GetComponent<CanvasGroup>();
            if (seviyeGecisText == null)
                seviyeGecisText = seviyeGecisPaneli.GetComponentInChildren<TMP_Text>();

            if (seviyeGecisText != null)
                seviyeGecisText.text = "<b>6. SEVİYE</b>";

            if (seviyeGecisCanvasGroup != null)
            {
                seviyeGecisCanvasGroup.alpha = 0f;
                float t = 0f;
                while (t < 0.6f)
                {
                    t += Time.deltaTime;
                    seviyeGecisCanvasGroup.alpha = Mathf.Clamp01(t / 0.6f);
                    yield return null;
                }
                seviyeGecisCanvasGroup.alpha = 1f;

                yield return new WaitForSeconds(1.2f);

                t = 0f;
                float fadeOutSure = 1.8f;
                while (t < fadeOutSure)
                {
                    t += Time.deltaTime;
                    seviyeGecisCanvasGroup.alpha = Mathf.Clamp01(1f - (t / fadeOutSure));
                    yield return null;
                }
                seviyeGecisCanvasGroup.alpha = 0f;
            }
            else
            {
                yield return new WaitForSeconds(2.5f);
            }

            seviyeGecisPaneli.SetActive(false);
        }

        altinciSeviyeAktif = true;
        sonGelistirmeBildirimi += "<color=#33FF66><b>* [ŞANTAJ ÖDENDİ — DOSYA İMHA EDİLDİ!] 5. Seviye tamamlandı, 6. Seviye başladı! *</b></color>\n";
        UIGuncelle(true);
        if (!sekizinciSeviyeAktif) OyunuKaydet();
        UcuncuSeviyeAkisiniYonet();
    }

    // =========================================================================
    // 6. SEVİYE: EMNİYET SORGUSU (1. SEFER 4 DİYALOG, 2. SEFER 6 ZOR DİYALOG, 3. SEFER DİREKT TUTUKLANMA)
    // =========================================================================
    public void AltinciSeviyeSorguPaneliniHazirla()
    {
        if (oyunIciGrubu == null) return;

        if (sorguPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Sorgu_Paneli");
            if (mevcut != null)
            {
                sorguPaneli = mevcut.gameObject;
            }
            else
            {
                sorguPaneli = new GameObject("Sorgu_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                sorguPaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var rt = sorguPaneli.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(780f, 415f);

                Tema.PanelStili2(sorguPaneli);

                // Başlık
                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(sorguPaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(0f, 176f);
                bRt.sizeDelta = new Vector2(730f, 36f);

                sorguBaslikText = baslikGo.GetComponent<TextMeshProUGUI>();
                sorguBaslikText.enableAutoSizing = true;
                sorguBaslikText.fontSizeMin = 13f;
                sorguBaslikText.fontSizeMax = 20f;
                sorguBaslikText.alignment = TextAlignmentOptions.Center;
                sorguBaslikText.color = new Color(1f, 0.35f, 0.35f, 1f);

                // Komiser Sorusu
                GameObject soruGo = new GameObject("Soru_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                soruGo.transform.SetParent(sorguPaneli.transform, false);
                var sRt = soruGo.GetComponent<RectTransform>();
                sRt.anchorMin = new Vector2(0.5f, 0.5f);
                sRt.anchorMax = new Vector2(0.5f, 0.5f);
                sRt.pivot = new Vector2(0.5f, 0.5f);
                sRt.anchoredPosition = new Vector2(0f, 88f);
                sRt.sizeDelta = new Vector2(720f, 125f);

                sorguSoruText = soruGo.GetComponent<TextMeshProUGUI>();
                sorguSoruText.enableAutoSizing = true;
                sorguSoruText.fontSizeMin = 10.5f;
                sorguSoruText.fontSizeMax = 15f;
                sorguSoruText.alignment = TextAlignmentOptions.Center;
                sorguSoruText.color = Tema.AnaYazi;

                // 3 Adet Geniş Sorgu Cevap Butonu (Dikey dizilim, tam okunaklı)
                sorguSecenekButonlari = new Button[3];
                float[] yPoslar = { -16f, -82f, -148f };
                for (int i = 0; i < 3; i++)
                {
                    GameObject btnGo = new GameObject("Btn_SorguSecenek_" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                    btnGo.transform.SetParent(sorguPaneli.transform, false);
                    var btRt = btnGo.GetComponent<RectTransform>();
                    btRt.anchorMin = new Vector2(0.5f, 0.5f);
                    btRt.anchorMax = new Vector2(0.5f, 0.5f);
                    btRt.pivot = new Vector2(0.5f, 0.5f);
                    btRt.anchoredPosition = new Vector2(0f, yPoslar[i]);
                    btRt.sizeDelta = new Vector2(700f, 54f);

                    btnGo.GetComponent<Image>().color = new Color(0.15f, 0.21f, 0.32f, 1f);

                    GameObject tGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                    tGo.transform.SetParent(btnGo.transform, false);
                    var tRt = tGo.GetComponent<RectTransform>();
                    tRt.anchorMin = Vector2.zero;
                    tRt.anchorMax = Vector2.one;
                    tRt.offsetMin = new Vector2(12f, 4f);
                    tRt.offsetMax = new Vector2(-12f, -4f);

                    var tmp = tGo.GetComponent<TextMeshProUGUI>();
                    tmp.enableAutoSizing = true;
                    tmp.fontSizeMin = 9.5f;
                    tmp.fontSizeMax = 13.5f;
                    tmp.alignment = TextAlignmentOptions.Center;
                    tmp.color = Tema.AnaYazi;
                }
            }
        }

        if (sorguPaneli != null)
        {
            if (sorguBaslikText == null)
            {
                Transform bT = sorguPaneli.transform.Find("Baslik_Text");
                if (bT != null) sorguBaslikText = bT.GetComponent<TMP_Text>();
            }
            if (sorguSoruText == null)
            {
                Transform sT = sorguPaneli.transform.Find("Soru_Text");
                if (sT != null) sorguSoruText = sT.GetComponent<TMP_Text>();
            }
            if (sorguSecenekButonlari == null || sorguSecenekButonlari.Length < 3)
                sorguSecenekButonlari = new Button[3];

            for (int i = 0; i < 3; i++)
            {
                int secimNo = i + 1;
                Transform btnT = sorguPaneli.transform.Find("Btn_SorguSecenek_" + i);
                if (btnT != null)
                {
                    Button b = btnT.GetComponent<Button>();
                    sorguSecenekButonlari[i] = b;
                    if (b != null)
                    {
                        b.onClick = new Button.ButtonClickedEvent();
                        b.onClick.AddListener(() => SorguSecimiYap(secimNo));
                    }
                }
            }
        }
    }

    private CokAdimliAsama[] SorguSorulariniGetir(int sorguNo)
    {
        if (sorguNo == 1)
        {
            // 1. SORGU: 4 Diyalog
            return new CokAdimliAsama[]
            {
                AsamaOlustur(
                    "Komiser: \"Şikayetçi aramalarından birinin çıkış noktası senin mahallendeki baz istasyonuna düşmüş. Bunu nasıl açıklıyorsun?\"",
                    "Aynı baz istasyonuna binlerce kişi bağlanıyor, tek başına şahsi bağlantı kanıtı sayılamaz.",
                    "O gün telefonumu evde bırakmıştım ama arkadaşım benim hattımla birkaç kişiyi aramış olabilir.",
                    "VPN kullandığım için konumumun orada görünmesi imkansız, sisteminiz yanlış kayıt tutmuş.", 1,
                    "Komiser kaşlarını çattı: \"Teknik itirazın not edildi, ancak sıradaki soruya geçelim...\"",
                    "Komiser gülümsedi: \"VPN itirafı veya başkasının hattını kullanması suçlamayı doğruladı, tutuklusun!\""),
                AsamaOlustur(
                    "Komiser: \"Hesabına son haftalarda farklı kişilerden yüksek tutarlı transferler gelmiş. Bu paraların kaynağı nedir?\"",
                    "Hepsi nakit borç verdiğim eski tanıdıklarımın elden değil bankadan geri ödediği şahsi borçlar.",
                    "Bağımsız danışmanlık faturalarım ve sözleşmeli proje ödemelerim var, muhasebecimden isteyebilirsiniz.",
                    "Paraların kimden geldiğini bilmiyorum, bazen hesabıma yanlışlıkla büyük meblağlar yatıyor.", 2,
                    "Komiser dosyaya not aldı: \"Fatura kayıtlarını isteyeceğiz. Peki şuna ne diyeceksin...\"",
                    "Komiser dosyayı kapattı: \"Kaynağını açıklayamadığın transferler MASAK raporuyla örtüşüyor, tutuklusun!\""),
                AsamaOlustur(
                    "Komiser: \"Mağdurlardan biri telefondaki sesin sana çok benzediğini söyledi. Ses örneği vermeye hazır mısın?\"",
                    "Hayır ses örneği vermiyorum, telefon kayıtlarının tamamı zaten yasa dışı dinleme sayılır.",
                    "O tarihte grip olduğum için sesim kısıktı, beni başka bir arayanla karıştırmış olmaları normal.",
                    "Avukatım eşliğinde resmi adli tıp ses analizine hazırım, subjektif beyan delil oluşturmaz.", 3,
                    "Komiser derin bir nefes aldı: \"Usulü iyi biliyorsun... Son bir sorum daha var.\"",
                    "Komiser başını salladı: \"Analizden kaçınman ve çelişkili savunman şüpheyi kesinleştirdi, tutuklusun!\""),
                AsamaOlustur(
                    "Komiser: \"İtiraf edersen etkin pişmanlıktan yararlanırsın, aksi halde seni bu akşam savcılığa sevk edeceğim!\"",
                    "Somut delil olmadan isnat edilen suçu kabul etmiyorum, avukatım gelmeden ek beyan vermeyeceğim.",
                    "Sadece birkaç kişiyi aradım ama paraların çoğunu zaten ben almadım, ortaklarımı söylerim.",
                    "Tamam dosyayı kapatalım, dışarıda bu işi sessizce çözmenin bir yolunu mutlaka buluruz.", 1,
                    "Komiser dosyayı kapattı: \"Yeterli somut delil yok, şimdilik serbestsin ama gözümüz üstünde!\"",
                    "Komiser kelepçeyi masaya koydu: \"İtiraf ve rüşvet teklifi tutanağa geçti, tutuklusun!\"")
            };
        }

        // 2. SORGU: 6 Diyalog (Daha zor ve ince hukuki/mantık detayları)
        return new CokAdimliAsama[]
        {
            AsamaOlustur(
                "Başkomiser: \"İkinci kez buradasın! Bu sefer hem aynı saatte baz kaydın hem de banka şubesi kamera görüntün var.\"",
                "Banka şubesine kendi şahsi faturalarımı ödemek için gittim, arama saatinde orada işlem yapıyordum.",
                "Kamera görüntüsü o şubede bulunduğumu gösterir ama aynı anda telefon görüşmesi yaptığımı kanıtlamaz.",
                "O gün şehir dışındaydım, kamera görüntüsündeki kişi bana çok benzeyen başka bir müşteri olmalı.", 2,
                "Başkomiser gözlerini kıstı: \"Zaman damgası çakışmasını boşa çıkardın, devam edelim...\"",
                "Başkomiser ekrana bastı: \"Kendi beyanınla kamera saatleri çelişti, yalan beyandan tutuklusun!\""),
            AsamaOlustur(
                "Başkomiser: \"Yurt dışı kripto cüzdanından senin soğuk cüzdanına geçen 3 ayrı transfer tespit ettik!\"",
                "Kripto borsasında anonim alım satım yapıyorum, karşı cüzdan sahibinin kimliğini bilmem mümkün değil.",
                "O cüzdan bana ait değil, arkadaşım şifresini saklamam için cüzdan adresini bana göndermişti.",
                "Transferlerin hepsi reklam geliri, zaten kripto transferlerinde hiçbir vergi veya denetim yok.", 1,
                "Başkomiser not düştü: \"P2P borsa savunması... Bakalım sıradaki delile ne diyeceksin.\"",
                "Başkomiser güldü: \"Başkasının cüzdanı veya denetimsiz gelir bahanesi kurtarmaz, tutuklusun!\""),
            AsamaOlustur(
                "Başkomiser: \"Gizli tanık ifadesinde senin ismini verdi ve operasyonları tek başına yönettiğini iddia etti!\"",
                "Gizli tanığın kim olduğunu bana hemen söyleyin, onu şahsen tanıyorsam iftira davası açarım.",
                "Tek başına soyut gizli tanık beyanı maddi delille desteklenmedikçe tutuklama gerekçesi yapılamaz.",
                "O tanık kesinlikle eski ortağım, kendi suçunu örtmek için bütün suçu bana atıyor.", 2,
                "Başkomiser masaya vurdu: \"Yargıtay içtihadını ezberlemişsin ama henüz bitmedi!\"",
                "Başkomiser kaydı durdurdu: \"Eski ortağından bahsederek suç bağlantısını kendin doğruladın, tutuklusun!\""),
            AsamaOlustur(
                "Başkomiser: \"El koyduğumuz dizüstü bilgisayarında şifreli bir bölüm var. Şifreyi vermezsen suçunu gizliyorsun demektir!\"",
                "Kendi aleyhine delil sunmama hakkım var; şifreli alan ticari sırlarımı içeriyor, zorla açılamaz.",
                "Şifreyi gerçekten unuttum, zaten içinde sadece eski aile fotoğraflarım ve müzik arşivim vardı.",
                "Bilgisayar bana ait değil, ikinci el aldığım için önceki sahibinin koyduğu şifreyi bilmiyorum.", 1,
                "Başkomiser sustu: \"Anayasal susma ve ticari sır hakkı... Peki ya şu çapraz kayıt?\"",
                "Başkomiser gülümsedi: \"İkinci el bahanesi fatura kaydınla çürütüldü, tutuklusun!\""),
            AsamaOlustur(
                "Başkomiser: \"Az önce kız arkadaşın Defne'yi aradık, senin gece gizli telefon kullandığını bize itiraf etti!\"",
                "Defne öyle bir şey söylemiş olamaz, onu hemen buraya çağırıp yüzleştirin, yalan söylüyor!",
                "Gece telefon kullanmam sadece yurt dışı iş saatleri yüzündendi, Defne yanlış anlamış olabilir.",
                "Tanık beyanı tutanakta yoksa blöf yapıyorsunuz; resmi imzalı ifade görmeden yorum yapmam.", 3,
                "Başkomiser geriye yaslandı: \"Blöfü yemedin... Savcılık öncesi son sorudayız!\"",
                "Başkomiser zaferle gülümsedi: \"Blöfü yutup gece gizli telefonu kendin itiraf ettin, tutuklusun!"),
            AsamaOlustur(
                "Başkomiser: \"Savcı tutuklama talebiyle nöbetçi hakimliğe sevk yazısı hazırlıyor. Son savunman nedir?\"",
                "Yurt dışına kaçma şüphem yok, sabit ikametgahım var; delil yetersizliğinden adli kontrol bile haksız.",
                "Beni serbest bırakırsanız zarara uğrayan tüm mağdurların parasını yarın faiziyle geri öderim.",
                "Bu soruşturmayı yürüten ekibi basına şikayet edeceğim, beni burada bir dakika bile tutamazsınız.", 1,
                "Başkomiser kalemi bıraktı: \"Savcı tutuklama talebini reddetti, serbestsin. Ama 3. kez gelirsen kurtuluşun yok!\"",
                "Başkomiser dosyayı mühürledi: \"Mağdurlara ödeme teklifi suçu kabullenmedir, tutuklusun!\"")
        };
    }

    public void SorguBaslat(int sorguNo)
    {
        AltinciSeviyeSorguPaneliniHazirla();
        sorguAktif = true;
        aktifSorguNo = sorguNo;
        sorguAdimIndex = 0;
        aktifSorguAsamalari = SorguSorulariniGetir(sorguNo);

        SorguEkraniniGuncelle("");
        if (sorguPaneli != null)
        {
            SadeceAktifPaneliGoster(sorguPaneli);
        }
    }

    private void SorguEkraniniGuncelle(string oncekiTepki)
    {
        if (aktifSorguAsamalari == null || sorguAdimIndex >= aktifSorguAsamalari.Length) return;
        var asama = aktifSorguAsamalari[sorguAdimIndex];
        int toplam = aktifSorguAsamalari.Length;

        if (sorguBaslikText != null)
        {
            string zorlukEtiket = aktifSorguNo == 1 ? "1. EMNİYET SORGUSU" : "2. EMNİYET SORGUSU (ZOR)";
            sorguBaslikText.text = "<b>[" + zorlukEtiket + " | DİYALOG " + (sorguAdimIndex + 1) + "/" + toplam + "]</b>";
        }

        if (sorguSoruText != null)
        {
            string tepkiSatiri = !string.IsNullOrEmpty(oncekiTepki)
                ? "<color=#33FF66><i>" + oncekiTepki + "</i></color>\n\n"
                : "<color=#FFB000><i>Risk barı tetiklendi ve emniyete götürüldün! Tutuklanmamak için tüm soruları doğru yanıtla!</i></color>\n\n";
            sorguSoruText.text = tepkiSatiri + "<b>" + asama.kurbanCumlesi + "</b>";
        }

        string[] secenekler = { asama.secenek1Yazi, asama.secenek2Yazi, asama.secenek3Yazi };
        for (int i = 0; i < 3; i++)
        {
            if (sorguSecenekButonlari != null && i < sorguSecenekButonlari.Length && sorguSecenekButonlari[i] != null)
            {
                TMP_Text tmp = sorguSecenekButonlari[i].GetComponentInChildren<TMP_Text>();
                if (tmp != null) tmp.text = "<b>" + (i + 1) + ")</b> " + secenekler[i];
            }
        }
    }

    public void SorguSecimiYap(int secilenButon)
    {
        if (!sorguAktif || aktifSorguAsamalari == null || sorguAdimIndex >= aktifSorguAsamalari.Length) return;

        var asama = aktifSorguAsamalari[sorguAdimIndex];
        if (secilenButon == asama.dogruSecenek)
        {
            if (sorguAdimIndex < aktifSorguAsamalari.Length - 1)
            {
                sorguAdimIndex++;
                SorguEkraniniGuncelle(asama.basariliTepki);
            }
            else
            {
                // Tüm sorgu diyalogları başarıyla geçildi -> Serbest bırakıldın!
                sorguAktif = false;
                sorguGecirmeSayisi++;
                riskSeviyesi = 35f; // Tekrar hemen yakalanmamak için risk düşer

                string uyari = sorguGecirmeSayisi == 1
                    ? "Bir dahaki yakalanmada <b>6 diyaloglu çok daha zor</b> bir sorguya alınacaksın!"
                    : "<color=#FF4D4D><b>SON UYARI:</b> 3. kez yakalanırsan sorgusuz doğrudan tutuklanacaksın!</color>";

                sonGelistirmeBildirimi +=
                    "<color=#33FF66><b>[+ " + sorguGecirmeSayisi + ". SORGUDAN KURTULDUN!]</b></color> " +
                    asama.basariliTepki + " (Risk %35'e indi). " + uyari + "\n";

                if (sorguPaneli != null) sorguPaneli.SetActive(false);
                UIGuncelle(true);
                UcuncuSeviyeAkisiniYonet();
            }
        }
        else
        {
            // Yanlış cevap -> Tutuklandın!
            sorguAktif = false;
            OyunBittiEkraniGoster(
                "SORGUDAN ÇIKAMADIN — TUTUKLANDIN!",
                asama.basarisizTepki + "\n\nSorguda kendini ele verdin ve savcılık tutuklama kararı çıkardı.\nDemir parmaklıklar ardındasın. Oyun Bitti!"
            );
        }
    }


    // =========================================================================
    // 7. SEVİYE: 3 ÇAYLAK PROFİLİ SEÇİMİ & 3 FARKLI OYUN SENARYOSU
    // =========================================================================
    public string CaylakKisaAdi()
    {
        if (secilenCaylakIndex == 1) return "Kerem 'Gölge' (Siber / Gizlilik)";
        if (secilenCaylakIndex == 2) return "Tarık 'Tatlı Dil' (Yüksek Gelir / İkna)";
        if (secilenCaylakIndex == 3) return "Emre 'Hızlı' (Pasif Gelir / +1 Event)";
        return "Seçilmedi";
    }

    public void CaylakGunlukEtkiUygula()
    {
        if (!yedinciSeviyeAktif) return;

        // Senaryo 3: Emre "Hızlı" -> Her gün +45.000 TL ekip geliri, -10.000 TL gider (net +35.000 TL) ve +%8 mutluluk!
        if (secilenCaylakIndex == 3)
        {
            float netEkipGeliri = 35000f;
            para += netEkipGeliri;
            mutluluk = Mathf.Clamp(mutluluk + 8f, 0f, 100f);
            sonGelistirmeBildirimi +=
                "<color=#33FF66><b>[EMRE EKİP RAPORU]</b></color> Emre arka planda operasyonları yürüttü: <b>+45.000 TL gelir, -10.000 TL gider (Net +35.000 TL)</b> ve <b>+%8 Mutluluk</b>!\n";
        }
    }

    private IEnumerator YedinciSeviyeGecisRoutine()
    {
        if (seviyeGecisPaneli == null && oyunIciGrubu != null)
        {
            Transform sp = oyunIciGrubu.transform.Find("Seviye_Gecis_Paneli");
            if (sp != null) seviyeGecisPaneli = sp.gameObject;
        }

        if (seviyeGecisPaneli != null)
        {
            SadeceAktifPaneliGoster(seviyeGecisPaneli);

            if (seviyeGecisCanvasGroup == null)
                seviyeGecisCanvasGroup = seviyeGecisPaneli.GetComponent<CanvasGroup>();
            if (seviyeGecisText == null)
                seviyeGecisText = seviyeGecisPaneli.GetComponentInChildren<TMP_Text>();

            if (seviyeGecisText != null)
                seviyeGecisText.text = "<b>7. SEVİYE</b>";

            if (seviyeGecisCanvasGroup != null)
            {
                seviyeGecisCanvasGroup.alpha = 0f;
                float t = 0f;
                while (t < 0.6f)
                {
                    t += Time.deltaTime;
                    seviyeGecisCanvasGroup.alpha = Mathf.Clamp01(t / 0.6f);
                    yield return null;
                }
                seviyeGecisCanvasGroup.alpha = 1f;

                yield return new WaitForSeconds(1.2f);

                t = 0f;
                float fadeOutSure = 1.8f;
                while (t < fadeOutSure)
                {
                    t += Time.deltaTime;
                    seviyeGecisCanvasGroup.alpha = Mathf.Clamp01(1f - (t / fadeOutSure));
                    yield return null;
                }
                seviyeGecisCanvasGroup.alpha = 0f;
            }
            else
            {
                yield return new WaitForSeconds(2.5f);
            }

            seviyeGecisPaneli.SetActive(false);
        }

        yedinciSeviyeAktif = true;
        YedinciSeviyeCaylakPaneliniHazirla();
        UIGuncelle(true);
        CaylakSecimPaneliniAc();
    }

    public void YedinciSeviyeCaylakPaneliniHazirla()
    {
        if (oyunIciGrubu == null) return;

        if (caylakSecimPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Yedinci_Seviye_Caylak_Secim_Paneli");
            if (mevcut != null)
            {
                caylakSecimPaneli = mevcut.gameObject;
            }
            else
            {
                caylakSecimPaneli = new GameObject("Yedinci_Seviye_Caylak_Secim_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                caylakSecimPaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var rt = caylakSecimPaneli.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(790f, 415f);

                Tema.PanelStili2(caylakSecimPaneli);

                // Üst Başlık ve Hikaye Yazısı
                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(caylakSecimPaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(0f, 152f);
                bRt.sizeDelta = new Vector2(750f, 88f);

                var bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true;
                bTmp.fontSizeMin = 10.5f;
                bTmp.fontSizeMax = 15.5f;
                bTmp.alignment = TextAlignmentOptions.Center;
                bTmp.color = Tema.AnaYazi;
                bTmp.text =
                    "<b><color=#FFB000>* 7. SEVİYE — EKİBİNİ KUR (3 FARKLI SENARYO) *</color></b>\n" +
                    "Artık tek başına değilsin. İşleri büyütmek istiyorsun. 3 tane çaylak adam yanına geldi ve \"Senin yanında çalışmak istiyoruz.\" dediler. Sen 3'ünden birini seçeceksin:";

                // 3 Çaylak Profil Kartı
                string[] kartYazilari = {
                    "<b><color=#33E0E0>1) KEREM \"GÖLGE\" (22)</color></b>\n<size=11><i>Siber Güvenlik & Yazılım Çaylağı</i></size>\n\n" +
                    "<color=#33FF66><b>AVANTAJLAR:</b>\n• Tüm işlemlerde Risk artışı -%35 azalır!\n• Dijital izleri temizler: Defne şüphe artışı yarıya iner (+%6)!</color>\n\n" +
                    "<color=#FF4D4D><b>DEZAVANTAJLAR:</b>\n• Teknoloji ve sunucu payı olarak her vurgundan %25 keser.\n• İkna bonusu yoktur.</color>\n\n" +
                    "<b><color=#FFB000>[SENARYO 1: GİZLİ AĞ SEÇ]</color></b>",

                    "<b><color=#FFB000>2) TARIK \"TATLI DİL\" (26)</color></b>\n<size=11><i>İkna & Saha Pazarlık Çaylağı</i></size>\n\n" +
                    "<color=#33FF66><b>AVANTAJLAR:</b>\n• Her vurgundan +%40 ekstra gelir!\n• Yüksek tutarlarda +%20 ikna şansı!\n• Rüşvet ve Bağışta %25 indirim!</color>\n\n" +
                    "<color=#FF4D4D><b>DEZAVANTAJLAR:</b>\n• Çok dikkat çeker: Risk artışı +%30 fazladır!\n• Defne şüphe artışı +%16'ya çıkar!</color>\n\n" +
                    "<b><color=#FFB000>[SENARYO 2: BÜYÜK VURGUN SEÇ]</color></b>",

                    "<b><color=#33FF66>3) EMRE \"HIZLI\" (24)</color></b>\n<size=11><i>Saha Operasyon & Lojistik Çaylağı</i></size>\n\n" +
                    "<color=#33FF66><b>AVANTAJLAR:</b>\n• Her gün +45.000 TL pasif ekip geliri ve +%8 Mutluluk!\n• Günlük Defne etkinlik hakkına kalıcı +1 bonus!</color>\n\n" +
                    "<color=#FF4D4D><b>DEZAVANTAJLAR:</b>\n• Her gün -10.000 TL ekip masrafı kesilir.\n• %18 ihtimalle acemi hatası yapıp +12 Risk ekler!</color>\n\n" +
                    "<b><color=#FFB000>[SENARYO 3: EKİP SİSTEMİ SEÇ]</color></b>"
                };

                Color[] kartRenkleri = {
                    new Color(0.10f, 0.22f, 0.34f, 1f),
                    new Color(0.32f, 0.20f, 0.10f, 1f),
                    new Color(0.12f, 0.28f, 0.18f, 1f)
                };

                for (int i = 0; i < 3; i++)
                {
                    GameObject kartGo = new GameObject("Btn_Caylak_" + (i + 1), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                    kartGo.transform.SetParent(caylakSecimPaneli.transform, false);
                    var kRt = kartGo.GetComponent<RectTransform>();
                    kRt.anchorMin = new Vector2(0.5f, 0.5f);
                    kRt.anchorMax = new Vector2(0.5f, 0.5f);
                    kRt.pivot = new Vector2(0.5f, 0.5f);
                    kRt.anchoredPosition = new Vector2(-252f + (i * 252f), -44f);
                    kRt.sizeDelta = new Vector2(240f, 286f);

                    kartGo.GetComponent<Image>().color = kartRenkleri[i];

                    GameObject ktGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                    ktGo.transform.SetParent(kartGo.transform, false);
                    var ktRt = ktGo.GetComponent<RectTransform>();
                    ktRt.anchorMin = Vector2.zero;
                    ktRt.anchorMax = Vector2.one;
                    ktRt.offsetMin = new Vector2(10f, 8f);
                    ktRt.offsetMax = new Vector2(-10f, -8f);

                    var ktTmp = ktGo.GetComponent<TextMeshProUGUI>();
                    ktTmp.enableAutoSizing = true;
                    ktTmp.fontSizeMin = 8.5f;
                    ktTmp.fontSizeMax = 12.5f;
                    ktTmp.alignment = TextAlignmentOptions.Center;
                    ktTmp.color = Tema.AnaYazi;
                    ktTmp.text = kartYazilari[i];
                }
            }
        }

        if (caylakSecimPaneli != null)
        {
            for (int i = 0; i < 3; i++)
            {
                int caylakNo = i + 1;
                Transform kT = caylakSecimPaneli.transform.Find("Btn_Caylak_" + caylakNo);
                if (kT != null)
                {
                    Button kb = kT.GetComponent<Button>();
                    if (kb != null)
                    {
                        kb.onClick = new Button.ButtonClickedEvent();
                        kb.onClick.AddListener(() => CaylakSec(caylakNo));
                    }
                }
            }
        }
    }

    public void CaylakSecimPaneliniAc()
    {
        YedinciSeviyeCaylakPaneliniHazirla();
        if (caylakSecimPaneli != null)
        {
            SadeceAktifPaneliGoster(caylakSecimPaneli);
        }
    }

    public void CaylakSec(int caylakNo)
    {
        secilenCaylakIndex = Mathf.Clamp(caylakNo, 1, 3);
        yedinciSeviyeAktif = true;

        string senaryoMesaji = "";
        if (secilenCaylakIndex == 1)
        {
            senaryoMesaji = "<b>Senaryo 1 (Kerem 'Gölge') Başladı!</b> Artık işlemlerin çok daha gizli (Risk -%35, Defne şüphe artışı yarıda), ancak Kerem her vurgundan %25 teknoloji payı alır.";
        }
        else if (secilenCaylakIndex == 2)
        {
            senaryoMesaji = "<b>Senaryo 2 (Tarık 'Tatlı Dil') Başladı!</b> Gelirlerin +%40 artar, ikna şansın +%20 yükselir ve Rüşvet/Bağışta %25 indirim alırsın; ancak Risk +%30 ve Defne şüphesi daha hızlı artar!";
        }
        else
        {
            senaryoMesaji = "<b>Senaryo 3 (Emre 'Hızlı') Başladı!</b> Her gün net +35.000 TL ekip geliri, +%8 Mutluluk ve kalıcı +1 günlük Defne etkinliği kazandın; ancak Emre %18 ihtimalle acemi hatası yapıp +12 Risk yükleyebilir!";
        }

        sonGelistirmeBildirimi += "<color=#FFB000><b>* [7. SEVİYE EKİP KURULDU!] *</b></color> " + senaryoMesaji + "\n";

        if (caylakSecimPaneli != null) caylakSecimPaneli.SetActive(false);
        UIGuncelle(true);
        if (!sekizinciSeviyeAktif) OyunuKaydet();
        UcuncuSeviyeAkisiniYonet();
    }

    public void AnaMenuyeDon()
    {
        DuraklatmaVeAyarlariKapatSifirla();
        StopAllCoroutines();
        if (ersanSecilSonucPaneli != null) ersanSecilSonucPaneli.SetActive(false);
        if (yakalandinPaneli != null) yakalandinPaneli.SetActive(false);
        if (oyunIciGrubu != null) oyunIciGrubu.SetActive(false);
        if (anaMenuGrubu != null) anaMenuGrubu.SetActive(true);
        AnaMenuKayitArayuzunuGuncelle();
        SesYoneticisi.MuzikGecis("muzik_menu");
    }

    // Sahnedeki eski butonlar için geriye dönük uyumluluk
    public void ButonDusukRisk() { RiskSecimiYap(1); }
    public void ButonYuksekRisk() { RiskSecimiYap(3); }
    public void CevapVer(int secim) { RiskSecimiYap(secim); }
#if UNITY_EDITOR
    [ContextMenu("Tema Test: Panel+Buton Ornegi")]
    private void TemaTestPanelButonOrnegi()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("[Tema Test] Lütfen Play Mode içinde çalıştırın.");
            return;
        }

        Transform hedefParent = null;
        if (oyunIciGrubu != null && oyunIciGrubu.activeInHierarchy)
            hedefParent = oyunIciGrubu.transform;
        else if (anaMenuGrubu != null && anaMenuGrubu.activeInHierarchy)
        {
            Canvas c = anaMenuGrubu.GetComponentInChildren<Canvas>(false);
            hedefParent = c != null ? c.transform : anaMenuGrubu.transform;
        }
        if (hedefParent == null)
        {
            Canvas anyC = FindFirstObjectByType<Canvas>();
            if (anyC != null) hedefParent = anyC.transform;
        }
        if (hedefParent == null) return;

        Transform eski = hedefParent.Find("Tema_Test_Ornek_Paneli");
        if (eski != null) Destroy(eski.gameObject);

        GameObject panel = new GameObject("Tema_Test_Ornek_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(hedefParent, false);
        RectTransform pRt = panel.GetComponent<RectTransform>();
        pRt.anchorMin = new Vector2(0.5f, 0.5f);
        pRt.anchorMax = new Vector2(0.5f, 0.5f);
        pRt.pivot = new Vector2(0.5f, 0.5f);
        pRt.anchoredPosition = Vector2.zero;
        pRt.sizeDelta = new Vector2(540f, 260f);
        Tema.PanelStili2(panel, Tema.Kenarlik);

        // Başlık
        GameObject baslikGo = new GameObject("Baslik", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        baslikGo.transform.SetParent(panel.transform, false);
        RectTransform bRt = baslikGo.GetComponent<RectTransform>();
        bRt.anchoredPosition = new Vector2(0f, 92f);
        bRt.sizeDelta = new Vector2(480f, 32f);
        TextMeshProUGUI bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
        Tema.MetinStili(bTmp, true);
        bTmp.alignment = TextAlignmentOptions.Center;
        bTmp.fontSize = 18f;
        bTmp.text = "TEMA 2.0 TEST // 9-SLICE + SEGMENT BAR";

        // 3 Örnek Buton (Normal, Vurgu, Tehlike)
        string[] adlar = { "NORMAL", "VURGU", "TEHLİKE" };
        Tema.Rol[] roller = { Tema.Rol.Normal, Tema.Rol.Vurgu, Tema.Rol.Tehlike };
        for (int i = 0; i < 3; i++)
        {
            GameObject btnGo = new GameObject("TestBtn_" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(panel.transform, false);
            RectTransform rt = btnGo.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(-160f + (i * 160f), 14f);
            rt.sizeDelta = new Vector2(142f, 40f);

            GameObject tGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(btnGo.transform, false);
            RectTransform trt = tGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(8f, 4f); trt.offsetMax = new Vector2(-8f, -4f);
            TextMeshProUGUI t = tGo.GetComponent<TextMeshProUGUI>();
            t.alignment = TextAlignmentOptions.Center;
            t.fontSize = 14f;
            t.text = adlar[i];

            Tema.ButonStili2(btnGo.GetComponent<Button>(), roller[i]);
        }

        // Segmentli Bar (Slider) + Yüzde Etiketi
        GameObject barGo = new GameObject("Test_SegmentBar", typeof(RectTransform), typeof(Slider));
        barGo.transform.SetParent(panel.transform, false);
        RectTransform sRt = barGo.GetComponent<RectTransform>();
        sRt.anchoredPosition = new Vector2(-40f, -66f);
        sRt.sizeDelta = new Vector2(360f, 22f);

        GameObject bgGo = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bgGo.transform.SetParent(barGo.transform, false);
        RectTransform bgRt = bgGo.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero; bgRt.offsetMax = Vector2.zero;

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(barGo.transform, false);
        RectTransform faRt = fillArea.GetComponent<RectTransform>();
        faRt.anchorMin = Vector2.zero; faRt.anchorMax = Vector2.one;
        faRt.offsetMin = Vector2.zero; faRt.offsetMax = Vector2.zero;

        GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        fillGo.transform.SetParent(fillArea.transform, false);
        RectTransform fRt = fillGo.GetComponent<RectTransform>();
        fRt.anchorMin = Vector2.zero; fRt.anchorMax = Vector2.one;
        fRt.offsetMin = Vector2.zero; fRt.offsetMax = Vector2.zero;

        Slider sl = barGo.GetComponent<Slider>();
        sl.minValue = 0f; sl.maxValue = 100f; sl.value = 65f;
        sl.fillRect = fRt;
        sl.interactable = false;
        Tema.BarStili(sl, 65f);

        GameObject pctGo = new GameObject("Yuzde_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        pctGo.transform.SetParent(panel.transform, false);
        RectTransform pctRt = pctGo.GetComponent<RectTransform>();
        pctRt.anchoredPosition = new Vector2(190f, -66f);
        pctRt.sizeDelta = new Vector2(80f, 24f);
        TextMeshProUGUI pctTmp = pctGo.GetComponent<TextMeshProUGUI>();
        Tema.MetinStili(pctTmp, true);
        pctTmp.color = Tema.VurguAmber;
        pctTmp.alignment = TextAlignmentOptions.Left;
        pctTmp.fontSize = 14f;
        pctTmp.text = "%65";

        panel.transform.SetAsLastSibling();
        StartCoroutine(TemaTestPaneliniSil(panel, 5f));
    }

    private System.Collections.IEnumerator TemaTestPaneliniSil(GameObject panel, float sure)
    {
        yield return new WaitForSecondsRealtime(sure);
        if (panel != null) Destroy(panel);
    }

    [ContextMenu("Portre Test: Tum Anahtarlar")]
    private void PortreTestTumAnahtarlar()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.AppendLine("=== PORTRE TEST: RESOURCES/PORTRELER (14 ANAHTAR) ===");
        int bulunan = 0;
        for (int i = 0; i < TemaPortre.TumAnahtarlar.Length; i++)
        {
            string k = TemaPortre.TumAnahtarlar[i];
            Sprite sp = TemaPortre.AnahtardanYukle(k);
            bool varMi = sp != null;
            if (varMi) bulunan++;
            sb.AppendLine("  " + k + " -> " + (varMi ? "BULUNDU" : "EKSIK (siluet fallback)"));
        }
        sb.AppendLine("Toplam bulunan: " + bulunan + "/" + TemaPortre.TumAnahtarlar.Length);

        sb.AppendLine("=== ORNEK 12 KURBAN ESLEMESI ===");
        string[] ornekler = new string[]
        {
            "Emekli Memur Osman Bey(65)",
            "Üniversite Öğrencisi Tuncer(23)",
            "Sekreter Dürdane Hanım(29)",
            "Ev Hanımı Safiye Hanım (52)",
            "Holding Patronu Servet Bey (58)",
            "Defne Karahan (29)",
            "Influencer Melis (26)",
            "Sosyetik Modacı Çağla (41)",
            "Fabrikatör Orhan Bey (47)",
            "Yat Brokerı Aylin Hanım (38)",
            "Emekli Mualla Hanım (67)",
            "Emekli Öğretmen Nermin Hanım (64)"
        };
        for (int i = 0; i < ornekler.Length; i++)
        {
            sb.AppendLine("  " + ornekler[i] + " => " + TemaPortre.AnahtarBul(ornekler[i]));
        }
        Debug.Log(sb.ToString());
    }
#endif
}

[System.Serializable]
public class AktifHedefSlotu
{
    public bool doluMu = false;
    public int listeIndex = -1;
    public KurbanVerisi kurban;
    public int asama = 0; // 0: 5 Adımlı Seçenek Bekliyor, 1: Miktar Bekliyor, 2: Tamamla Bekliyor
    public int cokAdimliAsamaIndex = 0; // 0..4 (Adım 1/5 .. Adım 5/5)
    public int secilenYontem = 0;
    public string diyalogMetni = "";
}

[System.Serializable]
public class CokAdimliKurban
{
    public string kurbanTanimi;
    public string hikayeNotu;
    public float temelOdul;
    public CokAdimliAsama[] asamalar;
}

[System.Serializable]
public class CokAdimliAsama
{
    [TextArea(2, 4)]
    public string kurbanCumlesi;
    public string secenek1Yazi; // Hediye/SMS butonu yazısı
    public string secenek2Yazi; // Banka butonu yazısı
    public string secenek3Yazi; // Polis butonu yazısı
    public int dogruSecenek;     // 1: Hediye/SMS, 2: Banka, 3: Polis
    [TextArea(2, 4)]
    public string basariliTepki;
    [TextArea(2, 4)]
    public string basarisizTepki;
}

[System.Serializable]
public class KurbanVerisi
{
    public string kurbanTanimi;
    public string baslangicCumlesi;
    public int dogruRiskSeviyesi; // 1: Hediye/SMS, 2: Banka/Kredi, 3: Polis
    public float temelOdul;
    public string hikayeNotu;

    [Header("Tepki Cümleleri (1: Hediye/SMS, 2: Banka, 3: Polis)")]
    public string secenek1Tepkisi; // Buton 1 (Hediye/SMS) tepkisi
    public string secenek2Tepkisi; // Buton 2 (Banka/Kredi) tepkisi
    public string secenek3Tepkisi; // Buton 3 (Polis) tepkisi

    [Header("2. Seviye 5 Adımlı Diyalog Zinciri")]
    public CokAdimliAsama[] seviye2Asamalari;

    [Header("3. Seviye (Bahaddin Uman Sonrası) Detaylı İstihbarat Dosyası")]
    [TextArea(4, 8)]
    public string detayliIstihbarat;
}
