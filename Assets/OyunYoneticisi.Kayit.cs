using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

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
    public int gunIcindeBagisSayisi;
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
    private Button anaMenuOynaButonu;
    private GameObject devamEtMenuButonuObjesi;
    private GameObject yeniOyunOnayPaneli;
    private GameObject gameOverDevamEtButonuObjesi;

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
        v.gunIcindeBagisSayisi = gunIcindeBagisSayisi;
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
        gunIcindeBagisSayisi = Mathf.Clamp(v.gunIcindeBagisSayisi, 0, GUNLUK_BAGIS_LIMITI);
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
        SesYoneticisi.MuzikGecis("muzik_oyun");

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

    // --- ANA MENÜ DEVAM ET / YENİ OYUN ONAYI & GAME OVER DEVAM ET ---
    public void AnaMenuKayitArayuzunuGuncelle()
    {
        if (anaMenuGrubu == null) return;

        if (yeniOyunOnayPaneli != null) yeniOyunOnayPaneli.SetActive(false);

        Button oynaBtn = null;
        Button[] menuButonlari = anaMenuGrubu.GetComponentsInChildren<Button>(true);
        foreach (var b in menuButonlari)
        {
            if (b != null && b.name == "Oyna_Button")
            {
                oynaBtn = b;
                break;
            }
        }
        if (oynaBtn == null)
        {
            Debug.LogWarning("[Menü] Oyna_Button bulunamadı!");
            return;
        }
        anaMenuOynaButonu = oynaBtn;

        // Oyna_Button tıklanabilirliğini garantiye al ve Yeni Oyun onay akışına bağla
        oynaBtn.interactable = true;
        if (oynaBtn.targetGraphic != null) oynaBtn.targetGraphic.raycastTarget = true;
        oynaBtn.onClick = new Button.ButtonClickedEvent();
        oynaBtn.onClick.AddListener(AnaMenuYeniOyunButonunaBasildi);

        int kayitSv, kayitGun;
        bool kayitVar = KayitOzetiOku(out kayitSv, out kayitGun);

        ButonMetniniAyarla(oynaBtn.gameObject, kayitVar ? "Yeni Oyun" : "Oyuna Başla");

        if (devamEtMenuButonuObjesi == null)
        {
            Transform mevcut = oynaBtn.transform.parent != null
                ? oynaBtn.transform.parent.Find("Button_DevamEt")
                : null;
            if (mevcut != null)
            {
                devamEtMenuButonuObjesi = mevcut.gameObject;
            }
            else
            {
                devamEtMenuButonuObjesi = Instantiate(oynaBtn.gameObject, oynaBtn.transform.parent);
                devamEtMenuButonuObjesi.name = "Button_DevamEt";

                for (int c = devamEtMenuButonuObjesi.transform.childCount - 1; c >= 0; c--)
                {
                    Transform ch = devamEtMenuButonuObjesi.transform.GetChild(c);
                    if (ch.GetComponent<TMP_Text>() == null && ch.GetComponent<Text>() == null)
                    {
                        Destroy(ch.gameObject);
                    }
                }

                RectTransform oynaRt = oynaBtn.GetComponent<RectTransform>();
                RectTransform devRt = devamEtMenuButonuObjesi.GetComponent<RectTransform>();
                if (oynaRt != null && devRt != null)
                {
                    devRt.anchorMin = oynaRt.anchorMin;
                    devRt.anchorMax = oynaRt.anchorMax;
                    devRt.pivot = oynaRt.pivot;
                    devRt.sizeDelta = oynaRt.sizeDelta;
                    float yukseklik = oynaRt.sizeDelta.y > 0f ? oynaRt.sizeDelta.y : 30f;
                    devRt.anchoredPosition = new Vector2(oynaRt.anchoredPosition.x, oynaRt.anchoredPosition.y + yukseklik + 10f);
                }
            }
        }

        if (devamEtMenuButonuObjesi != null)
        {
            Button devBtn = devamEtMenuButonuObjesi.GetComponent<Button>();
            if (devBtn != null)
            {
                Tema.ButonStili2(devBtn, Tema.Rol.Vurgu);
                devBtn.onClick = new Button.ButtonClickedEvent();
                devBtn.onClick.AddListener(AnaMenuDevamEtButonunaBasildi);
            }

            if (kayitVar)
            {
                ButonMetniniAyarla(devamEtMenuButonuObjesi, "Devam Et (Sv " + kayitSv + " · Gün " + kayitGun + ")");
                TMP_Text devTmp = devamEtMenuButonuObjesi.GetComponentInChildren<TMP_Text>(true);
                if (devTmp != null)
                {
                    devTmp.enableAutoSizing = true;
                    devTmp.fontSizeMin = 8f;
                    devTmp.fontSizeMax = 15f;
                    devTmp.textWrappingMode = TextWrappingModes.NoWrap;
                    devTmp.overflowMode = TextOverflowModes.Truncate;
                    devTmp.raycastTarget = false;
                }
                Text devLeg = devamEtMenuButonuObjesi.GetComponentInChildren<Text>(true);
                if (devLeg != null) devLeg.raycastTarget = false;
            }
            devamEtMenuButonuObjesi.SetActive(kayitVar);
        }

        if (rehberGrubu != null)
        {
            rehberGrubu.transform.SetAsLastSibling();
        }
    }

    private void ButonMetniniAyarla(GameObject btnGo, string metin)
    {
        if (btnGo == null) return;
        TMP_Text tmp = btnGo.GetComponentInChildren<TMP_Text>(true);
        if (tmp != null)
        {
            tmp.text = metin;
            return;
        }
        Text legacy = btnGo.GetComponentInChildren<Text>(true);
        if (legacy != null)
        {
            legacy.text = metin;
        }
    }

    public void AnaMenuYeniOyunButonunaBasildi()
    {
        bool kayitVar = KayitVarMi();
        Debug.Log("[Menü] Yeni Oyun tıklandı (KayitVarMi=" + kayitVar + ")");
        if (kayitVar)
        {
            YeniOyunOnayPaneliniAc();
        }
        else
        {
            OyunuBaslat();
        }
    }

    public void AnaMenuDevamEtButonunaBasildi()
    {
        if (!KayittanDevamEt())
        {
            Debug.LogWarning("[Kayıt] Devam Et başarısız: kayıt okunamadı veya bozuk. Ana menüde kalındı.");
            AnaMenuyeDon();
        }
    }

    public void GameOverSonKayittanDevamEt()
    {
        if (!KayittanDevamEt())
        {
            Debug.LogWarning("[Kayıt] Son Kayıttan Devam Et başarısız: kayıt okunamadı veya bozuk. Ana menüye dönülüyor.");
            AnaMenuyeDon();
        }
    }

    private void YeniOyunOnayPaneliniAc()
    {
        if (anaMenuGrubu == null)
        {
            Debug.LogWarning("[Menü] YeniOyunOnayPaneliniAc: anaMenuGrubu null!");
            return;
        }

        // Ana_Menu kendisi Canvas değil, altında 3 ayrı Canvas var -> Oyna_Button'un ait olduğu Canvas'ı bul!
        Canvas hedefCanvas = anaMenuOynaButonu != null ? anaMenuOynaButonu.GetComponentInParent<Canvas>() : null;
        if (hedefCanvas == null) hedefCanvas = anaMenuGrubu.GetComponentInChildren<Canvas>(true);
        if (hedefCanvas == null) hedefCanvas = FindFirstObjectByType<Canvas>();

        if (hedefCanvas == null)
        {
            Debug.LogWarning("[Menü] YeniOyunOnayPaneliniAc: Uygun Canvas bulunamadı!");
            return;
        }

        Transform onayParent = hedefCanvas.rootCanvas != null ? hedefCanvas.rootCanvas.transform : hedefCanvas.transform;

        if (yeniOyunOnayPaneli == null)
        {
            Transform mevcut = onayParent.Find("Yeni_Oyun_Onay_Paneli");
            if (mevcut != null)
            {
                yeniOyunOnayPaneli = mevcut.gameObject;
            }
            else
            {
                // Tam ekran yarı saydam engelleyici + overrideSorting=999 (Ana_Menu altındaki tüm 3 Canvas'ın en üstünde görünür ve tıklamaları engeller)
                yeniOyunOnayPaneli = new GameObject("Yeni_Oyun_Onay_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Canvas), typeof(GraphicRaycaster));
                yeniOyunOnayPaneli.transform.SetParent(onayParent, false);

                var modalCanvas = yeniOyunOnayPaneli.GetComponent<Canvas>();
                modalCanvas.overrideSorting = true;
                modalCanvas.sortingOrder = 999;

                var overlayRt = yeniOyunOnayPaneli.GetComponent<RectTransform>();
                overlayRt.anchorMin = Vector2.zero;
                overlayRt.anchorMax = Vector2.one;
                overlayRt.offsetMin = Vector2.zero;
                overlayRt.offsetMax = Vector2.zero;
                overlayRt.localScale = Vector3.one;

                var overlayImg = yeniOyunOnayPaneli.GetComponent<Image>();
                overlayImg.color = new Color(0f, 0f, 0f, 0.72f);
                overlayImg.raycastTarget = true;

                // Ortadaki onay kutusu
                GameObject kutuGo = new GameObject("Onay_Kutusu", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                kutuGo.transform.SetParent(yeniOyunOnayPaneli.transform, false);
                var kRt = kutuGo.GetComponent<RectTransform>();
                kRt.anchorMin = new Vector2(0.5f, 0.5f);
                kRt.anchorMax = new Vector2(0.5f, 0.5f);
                kRt.pivot = new Vector2(0.5f, 0.5f);
                kRt.anchoredPosition = Vector2.zero;
                kRt.sizeDelta = new Vector2(440f, 185f);
                Tema.PanelStili2(kutuGo);

                // Metin
                GameObject txtGo = new GameObject("Soru_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                txtGo.transform.SetParent(kutuGo.transform, false);
                var tRt = txtGo.GetComponent<RectTransform>();
                tRt.anchorMin = new Vector2(0.5f, 0.5f);
                tRt.anchorMax = new Vector2(0.5f, 0.5f);
                tRt.pivot = new Vector2(0.5f, 0.5f);
                tRt.anchoredPosition = new Vector2(0f, 34f);
                tRt.sizeDelta = new Vector2(400f, 76f);

                var tmp = txtGo.GetComponent<TextMeshProUGUI>();
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin = 13f;
                tmp.fontSizeMax = 20f;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.color = Tema.AnaYazi;
                tmp.text = "<b>Mevcut kayıt silinecek, emin misin?</b>";

                // Evet Butonu
                GameObject evetGo = new GameObject("Btn_OnayEvet", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                evetGo.transform.SetParent(kutuGo.transform, false);
                var eRt = evetGo.GetComponent<RectTransform>();
                eRt.anchorMin = new Vector2(0.5f, 0.5f);
                eRt.anchorMax = new Vector2(0.5f, 0.5f);
                eRt.pivot = new Vector2(0.5f, 0.5f);
                eRt.anchoredPosition = new Vector2(-95f, -46f);
                eRt.sizeDelta = new Vector2(160f, 42f);
                evetGo.GetComponent<Image>().color = new Color(0.75f, 0.16f, 0.16f, 1f);

                GameObject etGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                etGo.transform.SetParent(evetGo.transform, false);
                var etRt = etGo.GetComponent<RectTransform>();
                etRt.anchorMin = Vector2.zero;
                etRt.anchorMax = Vector2.one;
                etRt.offsetMin = Vector2.zero;
                etRt.offsetMax = Vector2.zero;
                var etTmp = etGo.GetComponent<TextMeshProUGUI>();
                etTmp.alignment = TextAlignmentOptions.Center;
                etTmp.fontSize = 16f;
                etTmp.color = Tema.AnaYazi;
                etTmp.text = "<b>Evet</b>";

                var evetBtn = evetGo.GetComponent<Button>();
                Tema.ButonStili2(evetBtn, Tema.Rol.Tehlike);
                evetBtn.onClick.AddListener(YeniOyunOnayla);

                // Hayır Butonu
                GameObject hayirGo = new GameObject("Btn_OnayHayir", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                hayirGo.transform.SetParent(kutuGo.transform, false);
                var hRt = hayirGo.GetComponent<RectTransform>();
                hRt.anchorMin = new Vector2(0.5f, 0.5f);
                hRt.anchorMax = new Vector2(0.5f, 0.5f);
                hRt.pivot = new Vector2(0.5f, 0.5f);
                hRt.anchoredPosition = new Vector2(95f, -46f);
                hRt.sizeDelta = new Vector2(160f, 42f);
                hayirGo.GetComponent<Image>().color = new Color(0.24f, 0.30f, 0.42f, 1f);

                GameObject htGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                htGo.transform.SetParent(hayirGo.transform, false);
                var htRt = htGo.GetComponent<RectTransform>();
                htRt.anchorMin = Vector2.zero;
                htRt.anchorMax = Vector2.one;
                htRt.offsetMin = Vector2.zero;
                htRt.offsetMax = Vector2.zero;
                var htTmp = htGo.GetComponent<TextMeshProUGUI>();
                htTmp.alignment = TextAlignmentOptions.Center;
                htTmp.fontSize = 16f;
                htTmp.color = Tema.AnaYazi;
                htTmp.text = "<b>Hayır</b>";

                var hayirBtn = hayirGo.GetComponent<Button>();
                Tema.ButonStili2(hayirBtn, Tema.Rol.Normal);
                hayirBtn.onClick.AddListener(YeniOyunIptal);
            }
        }

        yeniOyunOnayPaneli.SetActive(true);
        yeniOyunOnayPaneli.transform.SetAsLastSibling();
    }

    private void YeniOyunOnayla()
    {
        if (yeniOyunOnayPaneli != null) yeniOyunOnayPaneli.SetActive(false);
        KayitSil();
        OyunuBaslat();
    }

    private void YeniOyunIptal()
    {
        if (yeniOyunOnayPaneli != null) yeniOyunOnayPaneli.SetActive(false);
    }

    private void GameOverDevamEtButonunuGuncelle(bool finalSonuMu)
    {
        if (yakalandinPaneli == null) return;

        if (gameOverDevamEtButonuObjesi == null)
        {
            Transform mevcut = yakalandinPaneli.transform.Find("Button_SonKayittanDevam");
            if (mevcut != null)
            {
                gameOverDevamEtButonuObjesi = mevcut.gameObject;
            }
            else
            {
                Transform yenidenBtn = yakalandinPaneli.transform.Find("Button_YenidenBaslat");
                if (yenidenBtn != null)
                {
                    gameOverDevamEtButonuObjesi = Instantiate(yenidenBtn.gameObject, yakalandinPaneli.transform);
                    gameOverDevamEtButonuObjesi.name = "Button_SonKayittanDevam";

                    RectTransform yRt = yenidenBtn.GetComponent<RectTransform>();
                    RectTransform dRt = gameOverDevamEtButonuObjesi.GetComponent<RectTransform>();
                    if (yRt != null && dRt != null)
                    {
                        dRt.anchorMin = yRt.anchorMin;
                        dRt.anchorMax = yRt.anchorMax;
                        dRt.pivot = yRt.pivot;
                        dRt.sizeDelta = yRt.sizeDelta;
                        dRt.localScale = yRt.localScale;
                        float yukseklik = yRt.sizeDelta.y > 0f ? yRt.sizeDelta.y : 50f;
                        dRt.anchoredPosition = new Vector2(yRt.anchoredPosition.x, yRt.anchoredPosition.y - yukseklik - 12f);
                    }
                }
                else
                {
                    gameOverDevamEtButonuObjesi = new GameObject("Button_SonKayittanDevam", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                    gameOverDevamEtButonuObjesi.transform.SetParent(yakalandinPaneli.transform, false);
                    var dRt = gameOverDevamEtButonuObjesi.GetComponent<RectTransform>();
                    dRt.anchorMin = new Vector2(0.5f, 0.5f);
                    dRt.anchorMax = new Vector2(0.5f, 0.5f);
                    dRt.pivot = new Vector2(0.5f, 0.5f);
                    dRt.anchoredPosition = new Vector2(0f, -142f);
                    dRt.sizeDelta = new Vector2(220f, 50f);

                    GameObject tGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
                    tGo.transform.SetParent(gameOverDevamEtButonuObjesi.transform, false);
                    var tRt = tGo.GetComponent<RectTransform>();
                    tRt.anchorMin = Vector2.zero;
                    tRt.anchorMax = Vector2.one;
                    tRt.offsetMin = Vector2.zero;
                    tRt.offsetMax = Vector2.zero;
                    var leg = tGo.GetComponent<Text>();
                    leg.alignment = TextAnchor.MiddleCenter;
                    leg.color = Color.black;
                    leg.fontSize = 14;
                }
            }
        }

        if (gameOverDevamEtButonuObjesi != null)
        {
            Button btn = gameOverDevamEtButonuObjesi.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick = new Button.ButtonClickedEvent();
                btn.onClick.AddListener(GameOverSonKayittanDevamEt);
            }
            ButonMetniniAyarla(gameOverDevamEtButonuObjesi, "SON KAYITTAN DEVAM ET");
            bool goster = !finalSonuMu && KayitVarMi();
            gameOverDevamEtButonuObjesi.SetActive(goster);
            if (goster) gameOverDevamEtButonuObjesi.transform.SetAsLastSibling();
        }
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
