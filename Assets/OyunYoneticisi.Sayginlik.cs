using UnityEngine;
using UnityEngine.UI;
using TMPro;

public partial class OyunYoneticisi
{
    // --- MARKET FİYAT ÜST SINIRLARI (CAP) ---
    public const float VPN_FIYAT_UST_SINIR = 150000f;
    public const float SES_DEGISTIRICI_FIYAT_UST_SINIR = 300000f;
    public const float SPOR_FIYAT_UST_SINIR = 200000f;
    public const float ENERJI_ICECEGI_FIYAT_UST_SINIR = 120000f;

    [Header("25 Kurban Sonrası: Holding vs Futbol Kulübü & Saygınlık Sistemi")]
    public int yedinciSeviyeTamamlananKurban = 0; // 7. seviyede 25 kurban dolandırılınca Holding/Futbol Kulübü seçimi açılır
    public bool sayginlikSecimiGosterildi = false;
    public bool sayginlikSistemiAktif = false;
    public int secilenSayginlikYolu = 0; // 0: Yok, 1: Kendi Holdingini Kur, 2: Futbol Kulübü Satın Al
    public float sayginlik = 0f; // 0..100 (Risk barını saygınlığın 0.25 oranında düşürür!)
    public GameObject sayginlikSecimPaneli;

    // --- SEVİYEYE GÖRE 3 KAT ARTAN MARKET FİYATLARI ---
    public int MevcutSeviyeNumarasi()
    {
        if (onuncuSeviyeAktif) return 10;
        if (dokuzuncuSeviyeAktif) return 9;
        if (sekizinciSeviyeAktif) return 8;
        if (yedinciSeviyeAktif) return 7;
        if (altinciSeviyeAktif) return 6;
        if (besinciSeviyeAktif) return 5;
        if (dorduncuSeviyeAktif) return 4;
        if (ucuncuSeviyeAktif) return 3;
        if (ikinciSeviyeAktif) return 2;
        return 1;
    }

    public float VpnFiyati()
    {
        float hesaplanan = 2500f * Mathf.Pow(3f, Mathf.Max(0, MevcutSeviyeNumarasi() - 1));
        return Mathf.Min(hesaplanan, VPN_FIYAT_UST_SINIR);
    }

    public float SesDegistiriciFiyati()
    {
        float hesaplanan = 10000f * Mathf.Pow(3f, Mathf.Max(0, MevcutSeviyeNumarasi() - 1));
        return Mathf.Min(hesaplanan, SES_DEGISTIRICI_FIYAT_UST_SINIR);
    }

    public float SporFiyati()
    {
        // 6. Seviyede açılır -> 6. Sv: 15.000 TL, 7. Sv: 45.000 TL, 8. Sv: 135.000 TL (üst sınır: 200.000 TL)
        float hesaplanan = 15000f * Mathf.Pow(3f, Mathf.Max(0, MevcutSeviyeNumarasi() - 6));
        return Mathf.Min(hesaplanan, SPOR_FIYAT_UST_SINIR);
    }

    public float EnerjiIcecegiFiyati()
    {
        // 6. Seviyede açılır -> 6. Sv: 10.000 TL, 7. Sv: 30.000 TL, 8. Sv: 90.000 TL (üst sınır: 120.000 TL)
        float hesaplanan = 10000f * Mathf.Pow(3f, Mathf.Max(0, MevcutSeviyeNumarasi() - 6));
        return Mathf.Min(hesaplanan, ENERJI_ICECEGI_FIYAT_UST_SINIR);
    }

    // --- SAYGINLIK SİSTEMİ ---
    public void SayginlikDurumunuSifirla()
    {
        yedinciSeviyeTamamlananKurban = 0;
        sayginlikSecimiGosterildi = false;
        sayginlikSistemiAktif = false;
        secilenSayginlikYolu = 0;
        sayginlik = 0f;
    }

    public string SayginlikYoluAdi()
    {
        if (secilenSayginlikYolu == 1) return "Holding Patronu";
        if (secilenSayginlikYolu == 2) return "Futbol Kulübü Başkanı";
        return "Yok";
    }

    public bool FutbolKulubuYolundaMi()
    {
        return secilenSayginlikYolu == 2;
    }

    // Holding yolunda metinler birebir aynı kalır; Futbol Kulübü yolunda Türkçe ek uyumlu karşılık döner.
    public string KurumMetni(string holdingMetin, string kulupMetin)
    {
        return FutbolKulubuYolundaMi() ? kulupMetin : holdingMetin;
    }

    public string SayginlikHudMetni()
    {
        float riskDususu = sayginlik * 0.25f;
        return "\n<b>" + SayginlikYoluAdi() + " | Saygınlık:</b> <color=#33FF66>%" + (int)sayginlik + " (-" + riskDususu.ToString("0.0") + " Risk)</color>";
    }

    public void SayginlikRiskEtkisiUygula(ref float finalRisk)
    {
        if (!sayginlikSistemiAktif) return;

        // Holding vs Futbol Kulübü yol etkisi
        if (secilenSayginlikYolu == 1)
        {
            finalRisk *= 0.85f; // Holding kurumsal prestiji: -%15 daha az risk artışı
        }
        else if (secilenSayginlikYolu == 2)
        {
            finalRisk *= 1.20f; // Futbol kulübü medya gözü önünde: +%20 daha fazla risk artışı
        }

        // Saygınlık parametresi ne kadar yüksekse risk barı saygınlığın 0.25 oranında düşer!
        float sayginlikKoruma = sayginlik * 0.25f;
        finalRisk = Mathf.Max(0f, finalRisk - sayginlikKoruma);
    }

    public void SayginlikBagisBonusuUygula()
    {
        if (!sayginlikSistemiAktif) return;

        float artis = secilenSayginlikYolu == 1 ? 10f : 5f; // Holding: bağışta +10 Saygınlık, Kulüp: +5 Saygınlık
        sayginlik = Mathf.Clamp(sayginlik + artis, 0f, 100f);
        riskSeviyesi = Mathf.Clamp(riskSeviyesi - (artis * 0.25f), 0f, 100f);
    }

    public void SayginlikGunlukEtkiUygula()
    {
        if (!sayginlikSistemiAktif) return;

        if (secilenSayginlikYolu == 1)
        {
            // SENARYO A: KENDİ HOLDİNGİNİ KUR
            // Avantaj: +4 Saygınlık, +80.000 TL temettü | Dezavantaj: -30.000 TL yönetim gideri (net +50K), -%5 Mutluluk, -%4 Defne Mutluluk
            sayginlik = Mathf.Clamp(sayginlik + 4f, 0f, 100f);
            para += 50000f;
            mutluluk = Mathf.Clamp(mutluluk - 5f, 0f, 100f);
            if (kizArkadasTavlandi) defneMutluluk = Mathf.Clamp(defneMutluluk - 4f, 0f, 100f);

            float riskDususu = sayginlik * 0.25f;
            riskSeviyesi = Mathf.Clamp(riskSeviyesi - riskDususu, 0f, 100f);

            sonGelistirmeBildirimi +=
                "<color=#FFB000><b>[HOLDİNG GÜNLÜK RAPORU]</b></color> Net <b>+50.000 TL</b> temettü, <b>+4 Saygınlık</b> (Risk <b>-" + riskDususu.ToString("0.0") + "</b> düştü), ancak yoğun toplantılardan <b>-%5 Mutluluk</b>!\n";
        }
        else if (secilenSayginlikYolu == 2)
        {
            // SENARYO B: FUTBOL KULÜBÜ SATIN AL
            // Avantaj: +6 Saygınlık, +%10 Mutluluk, +%8 Defne Mutluluk, her 2 günde 1 +120.000 TL maç günü geliri
            // Dezavantaj: Her gün -55.000 TL futbolcu maaş & kulüp gideri
            sayginlik = Mathf.Clamp(sayginlik + 6f, 0f, 100f);
            mutluluk = Mathf.Clamp(mutluluk + 10f, 0f, 100f);
            if (kizArkadasTavlandi) defneMutluluk = Mathf.Clamp(defneMutluluk + 8f, 0f, 100f);

            float gelirGider = -55000f;
            string macNotu = "";
            if (suankiGun % 2 == 0)
            {
                gelirGider += 120000f;
                macNotu = " + Maç Günü (+120.000 TL)";
            }
            para = Mathf.Max(0f, para + gelirGider);

            float riskDususu = sayginlik * 0.25f;
            riskSeviyesi = Mathf.Clamp(riskSeviyesi - riskDususu, 0f, 100f);

            sonGelistirmeBildirimi +=
                "<color=#33FF66><b>[FUTBOL KULÜBÜ GÜNLÜK RAPORU]</b></color> <b>+6 Saygınlık</b> (Risk <b>-" + riskDususu.ToString("0.0") + "</b> düştü), <b>+%10 Mutluluk</b> | Kulüp Gideri (-55.000 TL)" + macNotu + "!\n";
        }
    }

    public void SayginlikSecimPaneliniHazirla()
    {
        if (oyunIciGrubu == null) return;

        if (sayginlikSecimPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Sayginlik_Secim_Paneli");
            if (mevcut != null)
            {
                sayginlikSecimPaneli = mevcut.gameObject;
            }
            else
            {
                sayginlikSecimPaneli = new GameObject("Sayginlik_Secim_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                sayginlikSecimPaneli.transform.SetParent(oyunIciGrubu.transform, false);

                var rt = sayginlikSecimPaneli.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(790f, 415f);

                sayginlikSecimPaneli.GetComponent<Image>().color = new Color(0.06f, 0.08f, 0.14f, 0.99f);

                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(sayginlikSecimPaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(0f, 148f);
                bRt.sizeDelta = new Vector2(750f, 94f);

                var bTmp = baslikGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true;
                bTmp.fontSizeMin = 10.5f;
                bTmp.fontSizeMax = 15.5f;
                bTmp.alignment = TextAlignmentOptions.Center;
                bTmp.color = Color.white;
                bTmp.text =
                    "<b><color=#FFB000>* YENİ DÖNEM — SAYGINLIK SİSTEMİ AÇILIYOR *</color></b>\n" +
                    "Artık iyi bir dolandırıcıdan çok daha fazlasını, saygın bir iş adamı olmayı istiyorsun. Bunun için önünde iki seçenek var: Kendi holdingini kur veya bir futbol kulübü satın al.\n" +
                    "<size=11><color=#33FF66>(Saygınlık parametresi eklenecek: Saygınlık arttıkça Risk barı saygınlığın 0.25 oranında düşer!)</color></size>";

                string[] kartYazilari = {
                    "<b><color=#FFB000>1) KENDİ HOLDİNGİNİ KUR</color></b>\n<size=11><i>Kurumsal Güç & Finansal İstikrar Yolu</i></size>\n\n" +
                    "<color=#33FF66><b>AVANTAJLAR:</b>\n" +
                    "• +25 Başlangıç Saygınlığı (her gün +4 Saygınlık)\n" +
                    "• Her gün +80.000 TL kurumsal temettü geliri\n" +
                    "• Bağış yaptığında ekstra +10 Saygınlık\n" +
                    "• Kurumsal kalkan: Dolandırıcılıkta Risk -%15 azalır</color>\n\n" +
                    "<color=#FF4D4D><b>DEZAVANTAJLAR:</b>\n" +
                    "• Her gün -30.000 TL şirket işletme gideri\n" +
                    "• Yoğun iş yükü: Her gün -%5 Mutluluk ve -%4 Defne Mutluluk</color>\n\n" +
                    "<b><color=#33E0E0>[HOLDİNG KUR VE DEVAM ET]</color></b>",

                    "<b><color=#33FF66>2) BİR FUTBOL KULÜBÜ SATIN AL</color></b>\n<size=11><i>Medya Gücü, Taraftar Sevgisi & Büyük Prestij Yolu</i></size>\n\n" +
                    "<color=#33FF66><b>AVANTAJLAR:</b>\n" +
                    "• +35 Başlangıç Saygınlığı (her gün +6 Saygınlık)\n" +
                    "• Her gün +%10 Mutluluk ve +%8 Defne Mutluluk\n" +
                    "• Her 2 günde 1 maç günü +120.000 TL gelir\n" +
                    "• Medya gücüyle her vurgundan +%20 ekstra kazanç</color>\n\n" +
                    "<color=#FF4D4D><b>DEZAVANTAJLAR:</b>\n" +
                    "• Her gün -55.000 TL futbolcu maaşı ve kulüp gideri\n" +
                    "• Sürekli kameralar önündesin: İşlemlerde Risk +%20 artar</color>\n\n" +
                    "<b><color=#33E0E0>[FUTBOL KULÜBÜ AL VE DEVAM ET]</color></b>"
                };

                Color[] kartRenkleri = {
                    new Color(0.14f, 0.22f, 0.36f, 1f),
                    new Color(0.10f, 0.32f, 0.22f, 1f)
                };

                for (int i = 0; i < 2; i++)
                {
                    GameObject kartGo = new GameObject("Btn_Sayginlik_" + (i + 1), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                    kartGo.transform.SetParent(sayginlikSecimPaneli.transform, false);
                    var kRt = kartGo.GetComponent<RectTransform>();
                    kRt.anchorMin = new Vector2(0.5f, 0.5f);
                    kRt.anchorMax = new Vector2(0.5f, 0.5f);
                    kRt.pivot = new Vector2(0.5f, 0.5f);
                    kRt.anchoredPosition = new Vector2(i == 0 ? -190f : 190f, -48f);
                    kRt.sizeDelta = new Vector2(365f, 282f);

                    kartGo.GetComponent<Image>().color = kartRenkleri[i];

                    GameObject ktGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                    ktGo.transform.SetParent(kartGo.transform, false);
                    var ktRt = ktGo.GetComponent<RectTransform>();
                    ktRt.anchorMin = Vector2.zero;
                    ktRt.anchorMax = Vector2.one;
                    ktRt.offsetMin = new Vector2(12f, 8f);
                    ktRt.offsetMax = new Vector2(-12f, -8f);

                    var ktTmp = ktGo.GetComponent<TextMeshProUGUI>();
                    ktTmp.enableAutoSizing = true;
                    ktTmp.fontSizeMin = 8.5f;
                    ktTmp.fontSizeMax = 12.5f;
                    ktTmp.alignment = TextAlignmentOptions.Center;
                    ktTmp.color = Color.white;
                    ktTmp.text = kartYazilari[i];
                }
            }
        }

        if (sayginlikSecimPaneli != null)
        {
            for (int i = 0; i < 2; i++)
            {
                int yolNo = i + 1;
                Transform kT = sayginlikSecimPaneli.transform.Find("Btn_Sayginlik_" + yolNo);
                if (kT != null)
                {
                    Button kb = kT.GetComponent<Button>();
                    if (kb != null)
                    {
                        kb.onClick = new Button.ButtonClickedEvent();
                        kb.onClick.AddListener(() => SayginlikYoluSec(yolNo));
                    }
                }
            }
        }
    }

    public void SayginlikSecimPaneliniAc()
    {
        SayginlikSecimPaneliniHazirla();
        if (sayginlikSecimPaneli != null)
        {
            SadeceAktifPaneliGoster(sayginlikSecimPaneli);
        }
    }

    public void SayginlikYoluSec(int yolNo)
    {
        secilenSayginlikYolu = Mathf.Clamp(yolNo, 1, 2);
        sayginlikSistemiAktif = true;
        sayginlik = secilenSayginlikYolu == 1 ? 25f : 35f;

        // İlk saygınlık bonusuyla risk barı saygınlığın 0.25 oranında düşer!
        float ilkRiskDususu = sayginlik * 0.25f;
        riskSeviyesi = Mathf.Clamp(riskSeviyesi - ilkRiskDususu, 0f, 100f);

        string yolMesaji = secilenSayginlikYolu == 1
            ? "<b>Kendi Holdingini Kurdun!</b> (+25 Saygınlık, Risk -" + ilkRiskDususu.ToString("0.0") + " düştü! Her gün +50.000 TL net temettü & +4 Saygınlık, ancak -%5 Mutluluk)."
            : "<b>Bir Futbol Kulübü Satın Aldın!</b> (+35 Saygınlık, Risk -" + ilkRiskDususu.ToString("0.0") + " düştü! Her gün +6 Saygınlık & +%10 Mutluluk & 2 günde 1 maç geliri, ancak -55.000 TL maaş gideri & +%20 işlem riski).";

        sonGelistirmeBildirimi += "<color=#FFB000><b>* [SAYGINLIK SİSTEMİ AKTİF!] *</b></color> " + yolMesaji + "\n";

        if (sayginlikSecimPaneli != null) sayginlikSecimPaneli.SetActive(false);
        MarketButonlariniGuncelle();
        UIGuncelle(true);
        if (!sekizinciSeviyeAktif) OyunuKaydet();
        UcuncuSeviyeAkisiniYonet();
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    // Tek tıkla 25 kurban sonrasındaki Holding / Futbol Kulübü seçim ekranına atlar
    public void TestSayginlikSecimAtla()
    {
        TestSporVeEnerjiAtla();
        testModuAktif = true;
        StopAllCoroutines();
        if (seviyeGecisPaneli != null) seviyeGecisPaneli.SetActive(false);
        altinciSeviyeTamamlananKurban = 6;
        yedinciSeviyeGosterildi = true;
        yedinciSeviyeAktif = true;
        secilenCaylakIndex = 1;
        yedinciSeviyeTamamlananKurban = 25;
        sayginlikSecimiGosterildi = false;
        sayginlikSistemiAktif = false;
        para = 2500000f;
        riskSeviyesi = 50f;
        SayginlikSecimPaneliniHazirla();
        UIGuncelle(true);
        UcuncuSeviyeAkisiniYonet();
    }
#endif
}
