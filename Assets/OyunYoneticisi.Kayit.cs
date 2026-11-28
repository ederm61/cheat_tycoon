using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class OyunKayitVerisi
{
    // Meta
    public int kayitVersiyonu = 1;
    public int kayitSeviye = 1;
    public int kayitGun = 1;

    // Ana Kaynaklar
    public float para;
    public float mutluluk;
    public float riskSeviyesi;
    public int rusvetSayisi;

    // Sv 1-2 İlerleme
    public int suankiKurbanSirasi;
    public bool luksMarketAcildi;
    public bool evAlindi;
    public bool arabaAlindi;
    public int sonLuksMutlulukGunu;
    public bool gizemliAdamAnlasmasiYapildi;
    public bool kolayKurbanlarModu;
    public bool envanterAcildi;
    public bool[] kolayKurbanTamamlandi = new bool[10];
    public bool ikinciSeviyeGosterildi;
    public bool ikinciSeviyeAktif;
    public bool vurduranTezcanOlayiYasandi;
    public bool kurbanListesiModuAktif;
    public bool[] kurbanListesiYedekGeldi = new bool[10];
    public int tamamlananKurbanListesiSayisi;

    // Kaçak Bahis
    public bool kacakBahisOzelligiAcildi;
    public bool bahisSunucuAlindi;
    public bool bahisEkipmanAlindi;
    public bool bahisReklamAlindi;
    public bool kacakBahisSitesiKuruldu;
    public bool kacakBahisCoktu;

    // Geliştirmeler
    public bool vpnAlindi;
    public bool sesDegistiriciAlindi;
    public bool vpnKilidiAcildi;
    public int vpnKalanKurban;
    public int sesDegistiriciKalanKurban;

    // Sv 3 & Gün & Mafya
    public bool ucuncuSeviyeGosterildi;
    public bool ucuncuSeviyeAktif;
    public int suankiGun;
    public int gunIcindeTamamlananKurban;
    public bool bahaddinUmanAradi;
    public bool bahaddinUmanAnlasmali;
    public int sonMafyaGorusmeGunu;
    public bool bahaddinUmanOldu;

    // Tekrar Üretilemeyen Kurban Geçmişi (JsonUtility için HashSet yerine List)
    public int benzersizKurbanSayaci;
    public List<string> kullanilmisKurbanIsimleri = new List<string>();

    // Sv 4 & Fon
    public bool dorduncuSeviyeGosterildi;
    public bool dorduncuSeviyeAktif;
    public bool yatirimFonuAcildi;
    public int yatirimFonuAdimIndex;
    public float fonaYatirilanToplamPara;
    public bool dorduncuSeviyeBitti;

    // Sv 5 & Defne
    public bool besinciSeviyeAktif;
    public bool besinciSeviyeToparlanmaTamamlandi;
    public bool askTanismaGosterildi;
    public bool kizArkadasTavlandi;
    public float defneMutluluk;
    public float defneSuphe;
    public int defneBaslangicGunu;

    // Şantaj
    public bool isimsizSantajBasladi;
    public bool isimsizSantajOdendi;
    public int santajSonGun;
    public float santajIstenenMiktar;

    // Sv 6 & Sorgu & Spor
    public bool altinciSeviyeAktif;
    public int sorguGecirmeSayisi;
    public int toplamSporSayisi;
    public int bugunEnerjiIcecegiBonusEvent;
    public int bugunYapilanDefneEventSayisi;
    public int altinciSeviyeTamamlananKurban;

    // Sv 7 & Çaylak
    public bool yedinciSeviyeGosterildi;
    public bool yedinciSeviyeAktif;
    public int secilenCaylakIndex;

    // Saygınlık
    public int yedinciSeviyeTamamlananKurban;
    public bool sayginlikSecimiGosterildi;
    public bool sayginlikSistemiAktif;
    public int secilenSayginlikYolu;
    public float sayginlik;

    // Sv 8 Ponzi
    public int holdingTamamlananKurban;
    public bool sekizinciSeviyeGosterildi;
    public bool sekizinciSeviyeAktif;
    public bool ponziHedefTamamlandi;
    public bool dokuzuncuSeviyeAktif;
    public float ponziHedefPara;
    public float sistemGuven;
    public int ponziUyeSayisi;
    public float ponziOrtalamaVaat;
    public int ponziAdayIndex;

    // Sv 9-10 Final
    public bool tvProgramiGosterildi;
    public bool tvProgramiTamamlandi;
    public bool onuncuSeviyeAktif;
    public int onuncuSeviyeTamamlananKurban;
    public bool finalOlayiBasladi;
}

public partial class OyunYoneticisi
{
    public const int MEVCUT_KAYIT_VERSIYONU = 1;
    private const string KAYIT_DOSYA_ADI = "save.json";

    private bool testModuAktif = false;

    public string KayitDosyaYolu()
    {
        return Path.Combine(Application.persistentDataPath, KAYIT_DOSYA_ADI);
    }

    public int KayitSeviyesiniHesapla()
    {
        return MevcutSeviyeNumarasi();
    }

    public string KayitEngelSebebi()
    {
        if (oyunBittiMi) return "oyunBittiMi=True";
        if (finalOlayiBasladi) return "finalOlayiBasladi=True";
        if (dokuzuncuSeviyeAktif && tvProgramiGosterildi && !tvProgramiTamamlandi)
            return "dokuzuncuSeviyeAktif=True, tvProgramiGosterildi=True, tvProgramiTamamlandi=False";
        if (mutluluk <= 0f) return "mutluluk=" + mutluluk;
        if (riskSeviyesi >= 100f) return "riskSeviyesi=" + riskSeviyesi;
        if (sekizinciSeviyeAktif && !dokuzuncuSeviyeAktif && sistemGuven <= 0f)
            return "sekizinciSeviyeAktif=True, sistemGuven=" + sistemGuven;
        if (kizArkadasTavlandi && defneSuphe >= 100f)
            return "kizArkadasTavlandi=True, defneSuphe=" + defneSuphe;
        if (isimsizSantajBasladi && !isimsizSantajOdendi && santajSonGun > 0 && suankiGun > santajSonGun)
            return "santajSuresiDoldu (suankiGun=" + suankiGun + ", santajSonGun=" + santajSonGun + ")";
        return null;
    }

    public bool KayitAlinabilirMi()
    {
        return KayitEngelSebebi() == null;
    }

    public bool KayitVarMi()
    {
        return KayitVerisiniOku() != null;
    }

    public bool KayitOzetiOku(out int seviye, out int gun)
    {
        seviye = 1;
        gun = 1;
        OyunKayitVerisi veri = KayitVerisiniOku();
        if (veri == null) return false;
        seviye = Mathf.Max(1, veri.kayitSeviye);
        gun = Mathf.Max(1, veri.kayitGun);
        return true;
    }

    public void KayitSil()
    {
        try
        {
            string yol = KayitDosyaYolu();
            string tmpYol = yol + ".tmp";
            if (File.Exists(yol)) File.Delete(yol);
            if (File.Exists(tmpYol)) File.Delete(tmpYol);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[Kayıt] Kayıt silinirken hata oluştu: " + ex.Message);
        }
    }

    public void OyunuKaydet()
    {
        if (testModuAktif)
        {
            Debug.Log("[Kayıt] Atlandı: test modu aktif");
            return;
        }
        OyunuKaydetInternal();
    }

    private bool OyunuKaydetInternal()
    {
        string engelSebebi = KayitEngelSebebi();
        if (engelSebebi != null)
        {
            Debug.LogWarning("[Kayıt] Engellendi: " + engelSebebi);
            return false;
        }

        try
        {
            OyunKayitVerisi veri = KayitVerisiOlustur();
            string json = JsonUtility.ToJson(veri, true);

            string yol = KayitDosyaYolu();
            string tmpYol = yol + ".tmp";
            string klasor = Path.GetDirectoryName(yol);
            if (!string.IsNullOrEmpty(klasor) && !Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            File.WriteAllText(tmpYol, json);

            if (File.Exists(yol))
            {
                try
                {
                    File.Replace(tmpYol, yol, null);
                }
                catch
                {
                    File.Delete(yol);
                    File.Move(tmpYol, yol);
                }
            }
            else
            {
                File.Move(tmpYol, yol);
            }

            return true;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[Kayıt] Oyun kaydedilemedi: " + ex.Message);
            return false;
        }
    }

    public OyunKayitVerisi KayitVerisiniOku()
    {
        try
        {
            string yol = KayitDosyaYolu();
            if (!File.Exists(yol)) return null;

            string json = File.ReadAllText(yol);
            if (string.IsNullOrWhiteSpace(json)) return null;

            OyunKayitVerisi veri = JsonUtility.FromJson<OyunKayitVerisi>(json);
            if (veri == null) return null;
            if (veri.kayitVersiyonu != MEVCUT_KAYIT_VERSIYONU)
            {
                Debug.LogWarning("[Kayıt] Uyumsuz kayıt sürümü: " + veri.kayitVersiyonu + " (beklenen: " + MEVCUT_KAYIT_VERSIYONU + ")");
                return null;
            }

            return veri;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[Kayıt] Kayıt dosyası okunamadı/bozuk: " + ex.Message);
            return null;
        }
    }

    private OyunKayitVerisi KayitVerisiOlustur()
    {
        OyunKayitVerisi v = new OyunKayitVerisi();

        // Meta
        v.kayitVersiyonu = MEVCUT_KAYIT_VERSIYONU;
        v.kayitSeviye = KayitSeviyesiniHesapla();
        v.kayitGun = Mathf.Max(1, suankiGun);

        // Ana Kaynaklar
        v.para = para;
        v.mutluluk = mutluluk;
        v.riskSeviyesi = riskSeviyesi;
        v.rusvetSayisi = rusvetSayisi;

        // Sv 1-2 İlerleme
        v.suankiKurbanSirasi = suankiKurbanSirasi;
        v.luksMarketAcildi = luksMarketAcildi;
        v.evAlindi = evAlindi;
        v.arabaAlindi = arabaAlindi;
        v.sonLuksMutlulukGunu = sonLuksMutlulukGunu;
        v.gizemliAdamAnlasmasiYapildi = gizemliAdamAnlasmasiYapildi;
        v.kolayKurbanlarModu = kolayKurbanlarModu;
        v.envanterAcildi = envanterAcildi;
        v.kolayKurbanTamamlandi = KopyalaBoolDizisi(kolayKurbanTamamlandi, 10);
        v.ikinciSeviyeGosterildi = ikinciSeviyeGosterildi;
        v.ikinciSeviyeAktif = ikinciSeviyeAktif;
        v.vurduranTezcanOlayiYasandi = vurduranTezcanOlayiYasandi;
        v.kurbanListesiModuAktif = kurbanListesiModuAktif;
        v.kurbanListesiYedekGeldi = KopyalaBoolDizisi(kurbanListesiYedekGeldi, 10);
        v.tamamlananKurbanListesiSayisi = tamamlananKurbanListesiSayisi;

        // Kaçak Bahis
        v.kacakBahisOzelligiAcildi = kacakBahisOzelligiAcildi;
        v.bahisSunucuAlindi = bahisSunucuAlindi;
        v.bahisEkipmanAlindi = bahisEkipmanAlindi;
        v.bahisReklamAlindi = bahisReklamAlindi;
        v.kacakBahisSitesiKuruldu = kacakBahisSitesiKuruldu;
        v.kacakBahisCoktu = kacakBahisCoktu;

        // Geliştirmeler
        v.vpnAlindi = vpnAlindi;
        v.sesDegistiriciAlindi = sesDegistiriciAlindi;
        v.vpnKilidiAcildi = vpnKilidiAcildi;
        v.vpnKalanKurban = vpnKalanKurban;
        v.sesDegistiriciKalanKurban = sesDegistiriciKalanKurban;

        // Sv 3 & Gün & Mafya
        v.ucuncuSeviyeGosterildi = ucuncuSeviyeGosterildi;
        v.ucuncuSeviyeAktif = ucuncuSeviyeAktif;
        v.suankiGun = suankiGun;
        v.gunIcindeTamamlananKurban = gunIcindeTamamlananKurban;
        v.bahaddinUmanAradi = bahaddinUmanAradi;
        v.bahaddinUmanAnlasmali = bahaddinUmanAnlasmali;
        v.sonMafyaGorusmeGunu = sonMafyaGorusmeGunu;
        v.bahaddinUmanOldu = bahaddinUmanOldu;

        // Tekrar Üretilemeyen Kurban Geçmişi
        v.benzersizKurbanSayaci = benzersizKurbanSayaci;
        v.kullanilmisKurbanIsimleri = kullanilmisKurbanIsimleri != null
            ? new List<string>(kullanilmisKurbanIsimleri)
            : new List<string>();

        // Sv 4 & Fon
        v.dorduncuSeviyeGosterildi = dorduncuSeviyeGosterildi;
        v.dorduncuSeviyeAktif = dorduncuSeviyeAktif;
        v.yatirimFonuAcildi = yatirimFonuAcildi;
        v.yatirimFonuAdimIndex = yatirimFonuAdimIndex;
        v.fonaYatirilanToplamPara = fonaYatirilanToplamPara;
        v.dorduncuSeviyeBitti = dorduncuSeviyeBitti;

        // Sv 5 & Defne
        v.besinciSeviyeAktif = besinciSeviyeAktif;
        v.besinciSeviyeToparlanmaTamamlandi = besinciSeviyeToparlanmaTamamlandi;
        v.askTanismaGosterildi = askTanismaGosterildi;
        v.kizArkadasTavlandi = kizArkadasTavlandi;
        v.defneMutluluk = defneMutluluk;
        v.defneSuphe = defneSuphe;
        v.defneBaslangicGunu = defneBaslangicGunu;

        // Şantaj
        v.isimsizSantajBasladi = isimsizSantajBasladi;
        v.isimsizSantajOdendi = isimsizSantajOdendi;
        v.santajSonGun = santajSonGun;
        v.santajIstenenMiktar = santajIstenenMiktar;

        // Sv 6 & Sorgu & Spor
        v.altinciSeviyeAktif = altinciSeviyeAktif;
        v.sorguGecirmeSayisi = sorguGecirmeSayisi;
        v.toplamSporSayisi = toplamSporSayisi;
        v.bugunEnerjiIcecegiBonusEvent = bugunEnerjiIcecegiBonusEvent;
        v.bugunYapilanDefneEventSayisi = bugunYapilanDefneEventSayisi;
        v.altinciSeviyeTamamlananKurban = altinciSeviyeTamamlananKurban;

        // Sv 7 & Çaylak
        v.yedinciSeviyeGosterildi = yedinciSeviyeGosterildi;
        v.yedinciSeviyeAktif = yedinciSeviyeAktif;
        v.secilenCaylakIndex = secilenCaylakIndex;

        // Saygınlık
        v.yedinciSeviyeTamamlananKurban = yedinciSeviyeTamamlananKurban;
        v.sayginlikSecimiGosterildi = sayginlikSecimiGosterildi;
        v.sayginlikSistemiAktif = sayginlikSistemiAktif;
        v.secilenSayginlikYolu = secilenSayginlikYolu;
        v.sayginlik = sayginlik;

        // Sv 8 Ponzi
        v.holdingTamamlananKurban = holdingTamamlananKurban;
        v.sekizinciSeviyeGosterildi = sekizinciSeviyeGosterildi;
        v.sekizinciSeviyeAktif = sekizinciSeviyeAktif;
        v.ponziHedefTamamlandi = ponziHedefTamamlandi;
        v.dokuzuncuSeviyeAktif = dokuzuncuSeviyeAktif;
        v.ponziHedefPara = ponziHedefPara;
        v.sistemGuven = sistemGuven;
        v.ponziUyeSayisi = ponziUyeSayisi;
        v.ponziOrtalamaVaat = ponziOrtalamaVaat;
        v.ponziAdayIndex = ponziAdayIndex;

        // Sv 9-10 Final
        v.tvProgramiGosterildi = tvProgramiGosterildi;
        v.tvProgramiTamamlandi = tvProgramiTamamlandi;
        v.onuncuSeviyeAktif = onuncuSeviyeAktif;
        v.onuncuSeviyeTamamlananKurban = onuncuSeviyeTamamlananKurban;
        v.finalOlayiBasladi = finalOlayiBasladi;

        return v;
    }

    // Yalnızca DTO alanlarını OyunYoneticisi alanlarına yazar; panel/UI/seviye yeniden kurmaz.
    public void KayitVerisiniUygula(OyunKayitVerisi v)
    {
        if (v == null) return;

        // Ana Kaynaklar
        para = v.para;
        mutluluk = v.mutluluk;
        riskSeviyesi = v.riskSeviyesi;
        rusvetSayisi = v.rusvetSayisi;

        // Sv 1-2 İlerleme
        suankiKurbanSirasi = v.suankiKurbanSirasi;
        luksMarketAcildi = v.luksMarketAcildi;
        evAlindi = v.evAlindi;
        arabaAlindi = v.arabaAlindi;
        sonLuksMutlulukGunu = v.sonLuksMutlulukGunu;
        gizemliAdamAnlasmasiYapildi = v.gizemliAdamAnlasmasiYapildi;
        kolayKurbanlarModu = v.kolayKurbanlarModu;
        envanterAcildi = v.envanterAcildi;
        kolayKurbanTamamlandi = KopyalaBoolDizisi(v.kolayKurbanTamamlandi, 10);
        ikinciSeviyeGosterildi = v.ikinciSeviyeGosterildi;
        ikinciSeviyeAktif = v.ikinciSeviyeAktif;
        vurduranTezcanOlayiYasandi = v.vurduranTezcanOlayiYasandi;
        kurbanListesiModuAktif = v.kurbanListesiModuAktif;
        kurbanListesiYedekGeldi = KopyalaBoolDizisi(v.kurbanListesiYedekGeldi, 10);
        tamamlananKurbanListesiSayisi = v.tamamlananKurbanListesiSayisi;

        // Kaçak Bahis
        kacakBahisOzelligiAcildi = v.kacakBahisOzelligiAcildi;
        bahisSunucuAlindi = v.bahisSunucuAlindi;
        bahisEkipmanAlindi = v.bahisEkipmanAlindi;
        bahisReklamAlindi = v.bahisReklamAlindi;
        kacakBahisSitesiKuruldu = v.kacakBahisSitesiKuruldu;
        kacakBahisCoktu = v.kacakBahisCoktu;

        // Geliştirmeler
        vpnAlindi = v.vpnAlindi;
        sesDegistiriciAlindi = v.sesDegistiriciAlindi;
        vpnKilidiAcildi = v.vpnKilidiAcildi;
        vpnKalanKurban = v.vpnKalanKurban;
        sesDegistiriciKalanKurban = v.sesDegistiriciKalanKurban;

        // Sv 3 & Gün & Mafya
        ucuncuSeviyeGosterildi = v.ucuncuSeviyeGosterildi;
        ucuncuSeviyeAktif = v.ucuncuSeviyeAktif;
        suankiGun = v.suankiGun;
        gunIcindeTamamlananKurban = v.gunIcindeTamamlananKurban;
        bahaddinUmanAradi = v.bahaddinUmanAradi;
        bahaddinUmanAnlasmali = v.bahaddinUmanAnlasmali;
        sonMafyaGorusmeGunu = v.sonMafyaGorusmeGunu;
        bahaddinUmanOldu = v.bahaddinUmanOldu;

        // Tekrar Üretilemeyen Kurban Geçmişi
        benzersizKurbanSayaci = v.benzersizKurbanSayaci;
        if (kullanilmisKurbanIsimleri == null)
            kullanilmisKurbanIsimleri = new HashSet<string>();
        else
            kullanilmisKurbanIsimleri.Clear();

        if (v.kullanilmisKurbanIsimleri != null)
        {
            for (int i = 0; i < v.kullanilmisKurbanIsimleri.Count; i++)
            {
                if (!string.IsNullOrEmpty(v.kullanilmisKurbanIsimleri[i]))
                    kullanilmisKurbanIsimleri.Add(v.kullanilmisKurbanIsimleri[i]);
            }
        }

        // Sv 4 & Fon
        dorduncuSeviyeGosterildi = v.dorduncuSeviyeGosterildi;
        dorduncuSeviyeAktif = v.dorduncuSeviyeAktif;
        yatirimFonuAcildi = v.yatirimFonuAcildi;
        yatirimFonuAdimIndex = v.yatirimFonuAdimIndex;
        fonaYatirilanToplamPara = v.fonaYatirilanToplamPara;
        dorduncuSeviyeBitti = v.dorduncuSeviyeBitti;

        // Sv 5 & Defne
        besinciSeviyeAktif = v.besinciSeviyeAktif;
        besinciSeviyeToparlanmaTamamlandi = v.besinciSeviyeToparlanmaTamamlandi;
        askTanismaGosterildi = v.askTanismaGosterildi;
        kizArkadasTavlandi = v.kizArkadasTavlandi;
        defneMutluluk = v.defneMutluluk;
        defneSuphe = v.defneSuphe;
        defneBaslangicGunu = v.defneBaslangicGunu;

        // Şantaj
        isimsizSantajBasladi = v.isimsizSantajBasladi;
        isimsizSantajOdendi = v.isimsizSantajOdendi;
        santajSonGun = v.santajSonGun;
        santajIstenenMiktar = v.santajIstenenMiktar;

        // Sv 6 & Sorgu & Spor
        altinciSeviyeAktif = v.altinciSeviyeAktif;
        sorguGecirmeSayisi = v.sorguGecirmeSayisi;
        toplamSporSayisi = v.toplamSporSayisi;
        bugunEnerjiIcecegiBonusEvent = v.bugunEnerjiIcecegiBonusEvent;
        bugunYapilanDefneEventSayisi = v.bugunYapilanDefneEventSayisi;
        altinciSeviyeTamamlananKurban = v.altinciSeviyeTamamlananKurban;

        // Sv 7 & Çaylak
        yedinciSeviyeGosterildi = v.yedinciSeviyeGosterildi;
        yedinciSeviyeAktif = v.yedinciSeviyeAktif;
        secilenCaylakIndex = v.secilenCaylakIndex;

        // Saygınlık
        yedinciSeviyeTamamlananKurban = v.yedinciSeviyeTamamlananKurban;
        sayginlikSecimiGosterildi = v.sayginlikSecimiGosterildi;
        sayginlikSistemiAktif = v.sayginlikSistemiAktif;
        secilenSayginlikYolu = v.secilenSayginlikYolu;
        sayginlik = v.sayginlik;

        // Sv 8 Ponzi
        holdingTamamlananKurban = v.holdingTamamlananKurban;
        sekizinciSeviyeGosterildi = v.sekizinciSeviyeGosterildi;
        sekizinciSeviyeAktif = v.sekizinciSeviyeAktif;
        ponziHedefTamamlandi = v.ponziHedefTamamlandi;
        dokuzuncuSeviyeAktif = v.dokuzuncuSeviyeAktif;
        ponziHedefPara = v.ponziHedefPara;
        sistemGuven = v.sistemGuven;
        ponziUyeSayisi = v.ponziUyeSayisi;
        ponziOrtalamaVaat = v.ponziOrtalamaVaat;
        ponziAdayIndex = v.ponziAdayIndex;

        // Sv 9-10 Final
        tvProgramiGosterildi = v.tvProgramiGosterildi;
        tvProgramiTamamlandi = v.tvProgramiTamamlandi;
        onuncuSeviyeAktif = v.onuncuSeviyeAktif;
        onuncuSeviyeTamamlananKurban = v.onuncuSeviyeTamamlananKurban;
        finalOlayiBasladi = v.finalOlayiBasladi;
    }

    public bool KayittanDevamEt()
    {
        OyunKayitVerisi veri = KayitVerisiniOku();
        if (veri == null)
        {
            Debug.LogWarning("[Kayıt] Yüklenecek geçerli kayıt bulunamadı.");
            return false;
        }

        // Mevcut oyun durumunu ve panelleri temizle (YeniKurbanGetir çağırmadan; testModuAktif = false yapılır)
        OyunDurumunuVePanelleriSifirla();
        KayitVerisiniUygula(veri);

        if (ucuncuSeviyeAktif || sekizinciSeviyeAktif || dokuzuncuSeviyeAktif || onuncuSeviyeAktif)
        {
            // Sv 3-10 ortak panel ve UI kurulumları (mevcut panelleri yeniden oluşturmaz)
            UcuncuSeviyePanelleriniHazirla();
            GunSayaciVeSantajPanelleriniHazirla();

            if (kacakBahisOzelligiAcildi && !kacakBahisCoktu)
            {
                KacakBahisPaneliniHazirla();
            }
            if (dorduncuSeviyeAktif || yatirimFonuAcildi)
            {
                DorduncuSeviyePanelleriniHazirla();
            }
            if (besinciSeviyeAktif || kizArkadasTavlandi)
            {
                BesinciSeviyeAskPanelleriniHazirla();
            }
            if (altinciSeviyeAktif)
            {
                AltinciSeviyeSorguPaneliniHazirla();
                AltinciSeviyeMarketEsyalariniHazirla();
            }
            if (yedinciSeviyeAktif)
            {
                YedinciSeviyeCaylakPaneliniHazirla();
            }
            if (sayginlikSistemiAktif)
            {
                SayginlikSecimPaneliniHazirla();
            }

            // Sv 8: Ponzi Sistemi
            if (sekizinciSeviyeAktif && !dokuzuncuSeviyeAktif && !onuncuSeviyeAktif)
            {
                PonziSisteminiHazirla();
                EnvanterGuncelle();
                MarketButonlariniGuncelle();
                UIGuncelle(true);
                PonziPaneliniAcKapat(true);
                return true;
            }

            // Sv 9-10: Canlı TV & Final
            if (dokuzuncuSeviyeAktif || onuncuSeviyeAktif)
            {
                if (dokuzuncuSeviyeAktif && !onuncuSeviyeAktif && tvProgramiGosterildi && !tvProgramiTamamlandi)
                {
                    tvProgramiGosterildi = false;
                }
                FinalPanelleriniHazirla();
            }

            if (bahaddinUmanAnlasmali || dorduncuSeviyeAktif || dokuzuncuSeviyeAktif || onuncuSeviyeAktif)
            {
                UcuncuSeviyeKurbanListesiniDoldur();
                CokluSlotBarHazirla();
                CokluSlotBarGuncelle();
            }

            EnvanterGuncelle();
            MarketButonlariniGuncelle();
            UIGuncelle(true);
            UcuncuSeviyeAkisiniYonet();
            return true;
        }

        // Sv 1-2 kurban havuzlarını ve gerekli panelleri yeniden kur
        KolayKurbanlariHazirla();
        if (kurbanListesiModuAktif)
        {
            KurbanListesi20Hazirla();
            if (kolayKurbanlar == null || kolayKurbanlar.Length < 10)
                kolayKurbanlar = new KurbanVerisi[10];
            for (int i = 0; i < 10; i++)
            {
                kolayKurbanlar[i] = (kurbanListesiYedekGeldi != null && i < kurbanListesiYedekGeldi.Length && kurbanListesiYedekGeldi[i])
                    ? kurbanListesiYedek10[i]
                    : kurbanListesiIlk10[i];
            }
        }

        if (kacakBahisOzelligiAcildi)
        {
            KacakBahisPaneliniHazirla();
        }
        if (ikinciSeviyeAktif)
        {
            CokluSlotBarHazirla();
            CokluSlotBarGuncelle();
        }

        EnvanterGuncelle();
        MarketButonlariniGuncelle();
        UIGuncelle(true);
        YeniKurbanGetir();
        return true;
    }

    private bool[] KopyalaBoolDizisi(bool[] kaynak, int uzunluk)
    {
        bool[] sonuc = new bool[uzunluk];
        if (kaynak != null)
        {
            int kopya = Mathf.Min(kaynak.Length, uzunluk);
            for (int i = 0; i < kopya; i++) sonuc[i] = kaynak[i];
        }
        return sonuc;
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    [ContextMenu("Kayit Test: Kaydet")]
    private void KayitTestKaydet()
    {
        bool ok = OyunuKaydetInternal();
        string yol = KayitDosyaYolu();
        if (!ok || !File.Exists(yol))
        {
            Debug.LogWarning("[Kayit Test: Kaydet] Kayıt alınamadı: " + (KayitEngelSebebi() ?? "bilinmeyen hata") + " | Yol: " + yol);
            return;
        }
        string icerik = File.ReadAllText(yol);
        string onizleme = icerik.Length > 300 ? icerik.Substring(0, 300) + "..." : icerik;
        Debug.Log("[Kayit Test: Kaydet] BASARILI -> " + yol + "\n" + onizleme);
    }

    [ContextMenu("Kayit Test: Gidis-Donus")]
    private void KayitTestGidisDonus()
    {
        OyunKayitVerisi onceki = KayitVerisiOlustur();
        bool ok = OyunuKaydetInternal();
        if (!ok)
        {
            Debug.LogWarning("[Kayit Test: Gidis-Donus] Kaydedilemedi (KayitAlinabilirMi=" + KayitAlinabilirMi() + ").");
            return;
        }

        OyunKayitVerisi okunan = KayitVerisiniOku();
        if (okunan == null)
        {
            Debug.LogError("[Kayit Test: Gidis-Donus] HATA: KayitVerisiniOku() null döndü!");
            return;
        }

        KayitVerisiniUygula(okunan);
        OyunKayitVerisi sonraki = KayitVerisiOlustur();

        List<string> farklar = new List<string>();
        if (!Mathf.Approximately(onceki.para, sonraki.para)) farklar.Add("para");
        if (!Mathf.Approximately(onceki.mutluluk, sonraki.mutluluk)) farklar.Add("mutluluk");
        if (!Mathf.Approximately(onceki.riskSeviyesi, sonraki.riskSeviyesi)) farklar.Add("riskSeviyesi");
        if (onceki.rusvetSayisi != sonraki.rusvetSayisi) farklar.Add("rusvetSayisi");
        if (onceki.suankiGun != sonraki.suankiGun) farklar.Add("suankiGun");
        if (onceki.kayitSeviye != sonraki.kayitSeviye) farklar.Add("kayitSeviye");
        if (onceki.ikinciSeviyeAktif != sonraki.ikinciSeviyeAktif) farklar.Add("ikinciSeviyeAktif");
        if (onceki.ucuncuSeviyeAktif != sonraki.ucuncuSeviyeAktif) farklar.Add("ucuncuSeviyeAktif");
        if (onceki.dorduncuSeviyeAktif != sonraki.dorduncuSeviyeAktif) farklar.Add("dorduncuSeviyeAktif");
        if (onceki.besinciSeviyeAktif != sonraki.besinciSeviyeAktif) farklar.Add("besinciSeviyeAktif");
        if (onceki.altinciSeviyeAktif != sonraki.altinciSeviyeAktif) farklar.Add("altinciSeviyeAktif");
        if (onceki.yedinciSeviyeAktif != sonraki.yedinciSeviyeAktif) farklar.Add("yedinciSeviyeAktif");
        if (onceki.sekizinciSeviyeAktif != sonraki.sekizinciSeviyeAktif) farklar.Add("sekizinciSeviyeAktif");
        if (onceki.dokuzuncuSeviyeAktif != sonraki.dokuzuncuSeviyeAktif) farklar.Add("dokuzuncuSeviyeAktif");
        if (onceki.onuncuSeviyeAktif != sonraki.onuncuSeviyeAktif) farklar.Add("onuncuSeviyeAktif");
        if (onceki.secilenCaylakIndex != sonraki.secilenCaylakIndex) farklar.Add("secilenCaylakIndex");
        if (onceki.secilenSayginlikYolu != sonraki.secilenSayginlikYolu) farklar.Add("secilenSayginlikYolu");
        if (!Mathf.Approximately(onceki.sayginlik, sonraki.sayginlik)) farklar.Add("sayginlik");
        if (!Mathf.Approximately(onceki.sistemGuven, sonraki.sistemGuven)) farklar.Add("sistemGuven");
        if (onceki.kullanilmisKurbanIsimleri.Count != sonraki.kullanilmisKurbanIsimleri.Count) farklar.Add("kullanilmisKurbanIsimleri.Count");

        for (int i = 0; i < 10; i++)
        {
            if (onceki.kolayKurbanTamamlandi[i] != sonraki.kolayKurbanTamamlandi[i])
                farklar.Add("kolayKurbanTamamlandi[" + i + "]");
            if (onceki.kurbanListesiYedekGeldi[i] != sonraki.kurbanListesiYedekGeldi[i])
                farklar.Add("kurbanListesiYedekGeldi[" + i + "]");
        }

        if (farklar.Count == 0)
        {
            Debug.Log("[Kayit Test: Gidis-Donus] OK (Tüm alanlar ve diziler birebir eşleşti | Sv " + sonraki.kayitSeviye + " · Gün " + sonraki.kayitGun + ")");
        }
        else
        {
            Debug.LogError("[Kayit Test: Gidis-Donus] FARK BULUNDU: " + string.Join(", ", farklar));
        }
    }

    [ContextMenu("Kayit Test: Yukle")]
    private void KayitTestYukle()
    {
        bool ok = KayittanDevamEt();
        Debug.Log("[Kayit Test: Yukle] Sonuc=" + ok + " | Sv=" + KayitSeviyesiniHesapla() + " | Para=" + (int)para + " | testModuAktif=" + testModuAktif);
    }

    [ContextMenu("Kayit Test: Sil")]
    private void KayitTestSil()
    {
        KayitSil();
        Debug.Log("[Kayit Test: Sil] Kayıt silindi. KayitVarMi=" + KayitVarMi());
    }
#endif
}
