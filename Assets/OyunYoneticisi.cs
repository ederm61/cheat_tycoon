using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class OyunYoneticisi : MonoBehaviour
{
    [Header("İstatistikler")]
    public float para = 0;
    public float mutluluk = 100;
    public float riskSeviyesi = 0;
    public int rusvetSayisi = 0;

    [Header("UI Elemanları")]
    public TMP_Text paraText;
    public TMP_Text mutlulukText;
    public TMP_Text diyalogText;
    public TMP_Text rusvetText;
    public Slider riskSlideri;

    [Header("Paneller")]
    public GameObject kurbanPaneli;
    public GameObject marketPaneli;
    public GameObject yakalandinPaneli;

    [Header("Kurban Havuzu")]
    public KurbanVerisi[] kurbanlar;
    private KurbanVerisi suankiKurban;

    [Header("Geliştirmeler")]
    public bool vpnAlindi = false;
    public bool sesDegistiriciAlindi = false;

    [Header("Ekstra Butonlar")]
    public GameObject rusvetButonuObjesi; // Inspector'dan rüşvet butonunu buraya sürükle
    public GameObject bagisButonuObjesi;

    [Header("Sıralama Ayarı")]
    public int suankiKurbanSirasi = 0; // Kaçıncı kurbanda olduğumuzu tutar

    [Header("Yeni Mekanikler")]
    public TMP_InputField miktarInput; // Unity'den Input Field'ı buraya sürükle

    [Header("Giriş Paneli")]
    public GameObject miktarGirisPaneli; // İçinde InputField ve "Gönder" butonu olan küçük bir Panel

    [Header("Sonuç Ekranı")]
    public GameObject devamEtButonu; // Unity'den "Devam Et" butonunu buraya sürükle

    void Start()
    {
        if (miktarGirisPaneli != null)
        {
            miktarGirisPaneli.SetActive(false);
        }
        marketPaneli.SetActive(false);
        yakalandinPaneli.SetActive(false);
        kurbanPaneli.SetActive(true);
        YeniKurbanGetir();
    }

    void Update()
    {
        // UI Güncellemeleri
        if (paraText != null) paraText.text = "Para: " + (int)para + " TL";
        if (mutlulukText != null) mutlulukText.text = "Mutluluk: %" + (int)mutluluk;
        if (riskSlideri != null) riskSlideri.value = riskSeviyesi;
        if (rusvetText != null) rusvetText.text = "Rüşvet: " + rusvetSayisi;

        mutluluk = Mathf.Clamp(mutluluk, 0, 100);
        riskSeviyesi = Mathf.Clamp(riskSeviyesi, 0, 100);
    }

    public void YeniKurbanGetir()
    {
        if (kurbanlar.Length > 0)
        {
            // 4. kurbana kadar sırayla gider, sonra rastgele döner
            if (suankiKurbanSirasi < 4 && suankiKurbanSirasi < kurbanlar.Length)
            {
                suankiKurban = kurbanlar[suankiKurbanSirasi];
                suankiKurbanSirasi++; // Bir sonrakine hazırla
            }
            else
            {
                // 4 kurban bittikten sonra "Kaos Modu" için rastgele seçmeye başlar
                int rastgele = Random.Range(0, kurbanlar.Length);
                suankiKurban = kurbanlar[rastgele];
            }

            diyalogText.text = "<b><color=#FFD700>HEDEF ANALİZİ:</color></b> " + suankiKurban.hikayeNotu +
                               "\n\n<b><color=#FFFFFF>" + suankiKurban.kurbanTanimi + ":</color></b> " +
                               "\n<i>\"" + suankiKurban.baslangicCumlesi + "\"</i>";
        }
    }

    // Butonlara (1:Düşük, 2:Orta, 3:Yüksek) bağlanacak
    public void RiskSecimiYap(int secilenRisk)
    {
        // 1. Durum: Sahte SMS (Düşük Risk)
        if (secilenRisk == 1)
        {
            diyalogText.text = "<b>Osman Bey:</b> \"Ben SMS işleriyle ilgilenmiyorum evladım, yaşlı adamım ben. Hadi kapat!\"";
            riskSeviyesi += 10f;
            // Yanlış cevapta 2 saniye sonra yeni kurban (veya aynı kurbanda kalabilirsin)
            Invoke("YeniKurbanGetir", 2f);
            return;
        }

        // 2. Durum: Banka (Orta Risk)
        if (secilenRisk == 2)
        {
            diyalogText.text = "<b>Osman Bey:</b> \"Benim banka hesabım yok ki! Kimi kandırıyorsunuz siz? Polisi aratmayın bana!\"";
            riskSeviyesi += 20f;
            Invoke("YeniKurbanGetir", 2f);
            return;
        }

        // 3. Durum: Polis (Doğru Risk - Yüksek)
        if (secilenRisk == 3)
        {
            diyalogText.text = "<b>Osman Bey:</b> \"Buyrun memur bey, vatanımız sağ olsun. Ne yapmam gerekiyor?\"";

            // KRİTİK: Miktar girişini burada aktif ediyoruz
            if (miktarGirisPaneli != null)
            {
                miktarGirisPaneli.SetActive(true);
                // Oyuncuya bilgi mesajı (Sadece ilk girişte rehberlik olsun diye)
                Debug.Log("Sistem: Dolandırmak istediğin miktarı gir ve operasyonu başlat!");
            }
        }
    }

    // Miktar Panelindeki "ONAY" butonuna bu fonksiyonu bağlayacağız kral
    public void MiktariOnaylaVeOperasyonuBitir()
    {
        float istenenMiktar = 0;
        float.TryParse(miktarInput.text, out istenenMiktar);
        if (istenenMiktar <= 0) istenenMiktar = 1000;

        float miktarRiski = (istenenMiktar / 2000f) * 5f;

        // Kullanıcının attığı zarf ve Osman Bey'in cevabı
        string oyuncuMesaji = "<b>SİZ:</b> Terör örgütleri hesabınızdan " + istenenMiktar + " TL çekmiş. Bu parayı operasyon hesabına yatırmazsanız tutuklanacaksınız!";

        SucIsle(5f + miktarRiski, istenenMiktar, -15f);

        // Ekranda sonucu gösteriyoruz
        diyalogText.text = "<b>Osman Bey:</b> \"Tamam memur bey, her şey vatan için. Parayı yolluyorum...\"\n\n" + oyuncuMesaji;

        // Panellerin durumunu ayarla
        miktarGirisPaneli.SetActive(false); // Giriş kutusu kapansın

        if (devamEtButonu != null)
        {
            devamEtButonu.SetActive(true); // "Devam Et" butonu ekrana gelsin
        }
    }

    // "Devam Et" butonuna basınca bu çalışacak kral
    public void SonrakiKurbanaGec()
    {
        if (devamEtButonu != null) devamEtButonu.SetActive(false);
        YeniKurbanGetir();
    }

    public void SucIsle(float rArtis, float gelir, float mEtki)
    {
        para += gelir;
        mutluluk += mEtki;

        float finalRisk = rArtis;
        if (mutluluk < 25f) finalRisk *= 1.2f; // Mutsuzken risk artar
        if (vpnAlindi) finalRisk *= 0.6f; // VPN varsa risk azalır

        riskSeviyesi += finalRisk;

        if (riskSeviyesi > 50f)
        {
            if (Random.Range(0f, 100f) < (riskSeviyesi - 50f) * 0.8f) YakalanmaSorgusu();
        }
    }

    // --- MARKET VE DİĞER ---
    public void VpnAl()
    {
        if (para >= 2500 && !vpnAlindi) { para -= 2500; vpnAlindi = true; }
    }

    public void SesDegistiriciAl()
    {
        if (para >= 5000 && !sesDegistiriciAlindi) { para -= 5000; sesDegistiriciAlindi = true; }
    }

    public void MarketAcKapat(bool ac)
    {
        marketPaneli.SetActive(ac);     // Market açılır/kapanır
        kurbanPaneli.SetActive(!ac);    // Kurban paneli kapanır/açılır

        // Market açıldığında (ac == true) rüşvet ve bağış butonlarını gizle
        // Market kapandığında (ac == false) geri getir
        if (rusvetButonuObjesi != null) rusvetButonuObjesi.SetActive(!ac);
        if (bagisButonuObjesi != null) bagisButonuObjesi.SetActive(!ac);

        if (rusvetText != null) rusvetText.gameObject.SetActive(!ac);
    }
    public void YakalanmaSorgusu() { yakalandinPaneli.SetActive(true); kurbanPaneli.SetActive(false); }
    public void RusvetVer()
    {
        float rusvetBedeli = 5000f; // Rüşvetin bedeli

        if (para >= rusvetBedeli)
        {
            float basariSans = 100f;

            // Senin istediğin o kademeli şans düşüşü:
            if (rusvetSayisi == 3) basariSans = 75f;
            else if (rusvetSayisi >= 4) basariSans = 50f;

            float zar = Random.Range(0f, 100f);

            if (zar < basariSans)
            {
                para -= rusvetBedeli;
                riskSeviyesi = 0f; // Dosyan silindi, risk sıfırlandı!
                rusvetSayisi++;
                Debug.Log("Rüşvet başarılı! Risk sıfırlandı.");
            }
            else
            {
                para -= rusvetBedeli;
                Debug.Log("Polis parayı aldı ama dosyayı silmedi! Yakalandın.");
                YakalanmaSorgusu(); // Rüşvet patlarsa direkt hapis
            }
        }
        else
        {
            Debug.Log("Rüşvet verecek paran yok kral!");
        }
    }

    public void BagisYap()
    {
        float bagisBedeli = 3000f;

        if (para >= bagisBedeli)
        {
            para -= bagisBedeli;
            riskSeviyesi -= 30f; // Riski biraz azaltır
            mutluluk += 20f;     // Bağış yapmak vicdanı rahatlatır, riski dolaylı düşürür

            // Sınırları koruyalım
            riskSeviyesi = Mathf.Clamp(riskSeviyesi, 0, 100);
            mutluluk = Mathf.Clamp(mutluluk, 0, 100);

            Debug.Log("Bağış yapıldı, imaj tazelendi.");
        }
    }

}


[System.Serializable]
public class KurbanVerisi
{
    public string kurbanTanimi;
    public string baslangicCumlesi;
    public int dogruRiskSeviyesi; // 1, 2 veya 3
    public float temelOdul;
    public string hikayeNotu;
}




