using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public partial class OyunYoneticisi
{
    [Header("9. Seviye: Saygınlık > %90 TV Programı (10 Diyalog) & 10. Seviye (BÜYÜK FİNAL)")]
    public bool tvProgramiGosterildi = false;
    public bool tvProgramiAktif = false;
    public bool tvProgramiTamamlandi = false;
    public int tvAdimIndex = 0; // 0..9 (10 diyalog)
    public bool onuncuSeviyeAktif = false;
    public int onuncuSeviyeTamamlananKurban = 0; // 10. seviyede 15 kurban bitince Defne final konuşması gelir
    public bool finalOlayiBasladi = false;
    public int finalDefneKonusmaAdimi = 0;

    public GameObject tvDavetPaneli;
    public GameObject tvProgramPaneli;
    public TMP_Text tvBaslikText;
    public TMP_Text tvDurumText;
    public TMP_Text tvSoruText;
    public Button[] tvSecenekButonlari = new Button[3];

    public GameObject finalDefneSecimPaneli;
    public GameObject finalDefneKonusmaPaneli;
    public TMP_Text finalDefneKonusmaText;
    public Button finalDefneDevamBtn;

    private CokAdimliAsama[] tvProgramSorulari;
    private int tvSoruYolu = -1;

    public void FinalDurumunuSifirla()
    {
        tvProgramiGosterildi = false;
        tvProgramiAktif = false;
        tvProgramiTamamlandi = false;
        tvAdimIndex = 0;
        onuncuSeviyeAktif = false;
        onuncuSeviyeTamamlananKurban = 0;
        finalOlayiBasladi = false;
        finalDefneKonusmaAdimi = 0;
    }

    public void FinalPanelleriniGizle()
    {
        if (tvDavetPaneli != null) tvDavetPaneli.SetActive(false);
        if (tvProgramPaneli != null) tvProgramPaneli.SetActive(false);
        if (finalDefneSecimPaneli != null) finalDefneSecimPaneli.SetActive(false);
        if (finalDefneKonusmaPaneli != null) finalDefneKonusmaPaneli.SetActive(false);
    }

    public void FinalKontrolleriniGuncelle()
    {
        if (oyunBittiMi) return;

        // 9. Seviyede bağış veya günlük artışla Saygınlık %90'ı geçtiği an canlı TV daveti gelir!
        if (dokuzuncuSeviyeAktif && !onuncuSeviyeAktif && !tvProgramiGosterildi && sayginlik > 90f)
        {
            tvProgramiGosterildi = true;
            TvDavetPaneliniAc();
        }
    }

    public bool FinalAkisiniKontrolEt()
    {
        if (oyunBittiMi) return false;

        // 9. Seviye: Saygınlık %90'ı aştıysa TV Programı daveti
        if (dokuzuncuSeviyeAktif && !onuncuSeviyeAktif && !tvProgramiGosterildi && sayginlik > 90f)
        {
            tvProgramiGosterildi = true;
            TvDavetPaneliniAc();
            return true;
        }

        // 10. Seviye (FİNAL): 15 kurban tamamlandığında Defne konuşmak ister!
        if (onuncuSeviyeAktif && !finalOlayiBasladi && onuncuSeviyeTamamlananKurban >= 15)
        {
            OyunuKaydet(); // Final başlamadan hemen önce son temiz kayıt (finalOlayiBasladi == false)
            finalOlayiBasladi = true;
            FinalDefneSecimPaneliniAc();
            return true;
        }

        return false;
    }

    private void TvProgramSorulariniHazirla()
    {
        if (tvProgramSorulari != null && tvProgramSorulari.Length == 10 && tvSoruYolu == secilenSayginlikYolu) return;
        tvSoruYolu = secilenSayginlikYolu;

        tvProgramSorulari = new CokAdimliAsama[]
        {
            AsamaOlustur(
                "Sunucu: \"Hoş geldiniz! Birkaç yıl içinde ülkenin en çok konuşulan iş insanlarından biri oldunuz. Bu hızlı yükselişin sırrı nedir?\"",
                "Disiplinli strateji, güçlü finansal öngörü ve kazancımızın önemli kısmını topluma bağışlamamız.",
                "Piyasadaki saf insanları ikna edip nakit akışını hızla kendi lehime çevirmem.",
                "Sadece şansım yaver gitti, açıkçası bu kadar paranın nereden geldiğini ben de bilmiyorum.", 1,
                "Stüdyodan alkış yükseldi! Sunucu: \"Çok etkileyici bir açılış...\"",
                "Stüdyoda buz gibi bir sessizlik! Sunucu: \"Canlı yayında çok talihsiz bir açıklama oldu!\""),
            AsamaOlustur(
                "Sunucu: \"Geçmişte adınızın yeraltı dünyasından Bahaddin Uman ile anıldığı iddiaları var. Ne diyorsunuz?\"",
                "Bahaddin Uman ile yıllarca ortak iş yaptık ama o ölünce yollarımız ayrıldı.",
                "Tamamen rakiplerimizin ürettiği asılsız dedikodular; hayatım boyunca sadece yasal ticaret yaptım.",
                "Bu soruyu soramazsınız, mikrofonu çıkarıp stüdyoyu şimdi terk ediyorum!", 2,
                "Sunucu başını salladı: \"Net ve kararlı bir yanıt oldu.\"",
                "Sunucu kameraya döndü: \"İzleyiciler bu gergin tepkiyi mutlaka not edecektir!\""),
            AsamaOlustur(
                "Sunucu: \"Bankacı Ersan Seçil skandalında sizin de büyük para kaybettiğiniz konuşuluyor. Nasıl kandırıldınız?\"",
                "İhtiyaç sahipleri adına kurulan bir fon dendiği için iyi niyetle destek olduk, hukuki süreci başlattık.",
                "Beş katı kara para aklamak için girmiştim ama adam benden hızlı davranıp kaçtı.",
                "Ben kimseye para kaptırmadım, Ersan Seçil aslında benim yakın arkadaşımdı.", 1,
                "Sunucu: \"Hayırseverliğinizin suistimal edilmesi halkta sempati uyandırdı.\"",
                "Sunucu kaşlarını çattı: \"Bu sözler canlı yayında büyük tartışma yaratacak!\""),
            AsamaOlustur(
                "Sunucu: \"" + KurumMetni("Holdinginizin", "Kulübünüzün") + " arkasında yüksek kâr vaat eden bir Ponzi ağı kurduğunuz yönünde ihbarlar var!\"",
                "Yatırımcılarımız düzenli kâr payı alan kurumsal ortaklarımızdır; şeffaf bilançomuz denetime açıktır.",
                "Sisteme yeni adam girdikçe eskilere para ödüyoruz, piyasadaki herkes böyle yapıyor.",
                "İhbar edenler kıskanç rakipler, zaten yakında bütün parayı toplayıp kapatacağım.", 1,
                "Sunucu: \"Kurumsal duruşunuz izleyicilere güven veriyor.\"",
                "Sunucu şaşkınlıkla baktı: \"Söyledikleriniz doğrudan savcılık ihbarı niteliğinde!\""),
            AsamaOlustur(
                "Sunucu: \"Yaptığınız büyük bağışların vergi kaçırmak veya kamuoyunu oyalamak için olduğu söyleniyor.\"",
                "Evet, bağış yapınca hem risk azalıyor hem de insanlar bana daha kolay inanıyor.",
                "Vergi kayıtlarımız tamamen şeffaf; kazancını toplumla paylaşmak her iş insanının görevidir.",
                "Bağışları sadece kameralar varken yapıyorum, yoksa kimse duymaz.", 2,
                "Stüdyoda güçlü bir alkış koptu!",
                "Sosyal medyada aleyhinize binlerce paylaşım yapılmaya başlandı!"),
            AsamaOlustur(
                "Sunucu: \"Eski çalışanlarınızdan bazıları gece yarısı gizli telefon hatlarıyla operasyon yaptığınızı iddia ediyor.\"",
                "Uluslararası saat farkları nedeniyle gece yurt dışı finans piyasalarını takip etmem son derece doğal.",
                "Gece arayınca insanlar daha uykulu ve savunmasız oluyor, ikna etmek kolaylaşıyor.",
                "O çalışanların hepsini susturacağım, yarın sabah hepsini işten atıyorum!", 1,
                "Sunucu: \"Küresel piyasalar açısından gayet mantıklı bir açıklama.\"",
                "Sunucu: \"Canlı yayında tehdit savurmanız kamuoyunda büyük tepki çekti!\""),
            AsamaOlustur(
                "Sunucu: \"Yanınızda çalışan genç ekibinizle nasıl bir liderlik tarzı benimsiyorsunuz?\"",
                "Onlara sadece komisyon veriyorum, hata yaparlarsa bütün suçu onların üstüne yıkarım.",
                "Genç yeteneklere fırsat tanıyor, profesyonel eğitim ve kurumsal disiplinle büyümelerini destekliyoruz.",
                "Çaylakları kontrol etmek zor, zaten hiçbiriyle güven ilişkim yok.", 2,
                "Sunucu: \"Gençlere yatırım yapmanız takdir topladı.\"",
                "Sunucu: \"Ekibiniz hakkında bu sözler iş dünyasında hiç hoş karşılanmadı!\""),
            AsamaOlustur(
                "Sunucu: \"Özel hayatınız da merak ediliyor; kız arkadaşınız Defne Hanım ile ilişkiniz iş temponuzu nasıl etkiliyor?\"",
                "Defne benden şüphelenmesin diye arada kahve içmeye götürüp oyalıyorum.",
                "Özel hayatım iş yoğunluğumda bana denge ve huzur veriyor, değer verdiğim insanlara daima saygı duyarım.",
                "İş hayatında duygusallığa yer yok, kimseye tam olarak güvenmiyorum.", 2,
                "Sunucu gülümsedi: \"İzleyiciler bu samimi cevabı çok sevdi!\"",
                "Sunucu donup kaldı: \"Eminim Defne Hanım şu an ekran başında bunu izliyordur...\""),
            AsamaOlustur(
                "Sunucu: \"Emniyet ve MASAK'ın mali inceleme başlatması halinde tutumunuz ne olur?\"",
                "Belgelerimizi saklayıp yurt dışına çıkarım, kimseye hesap vermem.",
                "Devletimizin tüm denetim kurumlarına kapımız ardına kadar açıktır, gizleyecek hiçbir şeyimiz yok.",
                "Tanıdık memurlara rüşvet verip dosyayı en baştan kapatırım.", 2,
                "Sunucu: \"Devlet kurumlarına duyduğunuz saygı büyük alkış aldı!\"",
                "Sunucu: \"Canlı yayında bu itirafın sonuçları çok ağır olacaktır!\""),
            AsamaOlustur(
                "Sunucu: \"Programı kapatırken sizi izleyen milyonlara son mesajınız nedir?\"",
                "Sadece kendi cebini düşünen kazanır, gerisi hikaye!",
                "Bana güvenen herkes yakında ne kadar büyük bir oyun oynadığımı görecek.",
                "Ülkemiz için üretmeye, istihdam sağlamaya ve topluma değer katmaya kararlılıkla devam edeceğiz!", 3,
                "Büyük alkışlar eşliğinde canlı yayın tamamlandı! 9. Seviye bitti!",
                "Yayın tepkiler altında kapandı; saygınlığın ağır darbe aldı!")
        };
    }

    public void FinalPanelleriniHazirla()
    {
        if (oyunIciGrubu == null) return;
        TvProgramSorulariniHazirla();

        // 1) TV DAVET PANELİ
        if (tvDavetPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("TV_Davet_Paneli");
            if (mevcut != null) tvDavetPaneli = mevcut.gameObject;
            else
            {
                tvDavetPaneli = new GameObject("TV_Davet_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                tvDavetPaneli.transform.SetParent(oyunIciGrubu.transform, false);
                var rt = tvDavetPaneli.GetComponent<RectTransform>();
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(760f, 380f);
                tvDavetPaneli.GetComponent<Image>().color = new Color(0.06f, 0.11f, 0.20f, 0.99f);

                GameObject bGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                bGo.transform.SetParent(tvDavetPaneli.transform, false);
                var brt = bGo.GetComponent<RectTransform>();
                brt.anchoredPosition = new Vector2(0f, 134f);
                brt.sizeDelta = new Vector2(700f, 44f);
                var bTmp = bGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true; bTmp.fontSizeMin = 14f; bTmp.fontSizeMax = 22f;
                bTmp.alignment = TextAlignmentOptions.Center; bTmp.color = new Color(0.30f, 0.85f, 1f, 1f);
                bTmp.text = "<b>[CANLI YAYIN DAVETİ] ULUSAL TV PROGRAMINA DAVET EDİLDİN!</b>";

                GameObject iGo = new GameObject("Icerik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                iGo.transform.SetParent(tvDavetPaneli.transform, false);
                var irt = iGo.GetComponent<RectTransform>();
                irt.anchoredPosition = new Vector2(0f, 14f);
                irt.sizeDelta = new Vector2(690f, 165f);
                var iTmp = iGo.GetComponent<TextMeshProUGUI>();
                iTmp.enableAutoSizing = true; iTmp.fontSizeMin = 11f; iTmp.fontSizeMax = 15.5f;
                iTmp.alignment = TextAlignmentOptions.Center; iTmp.color = Color.white;
                iTmp.text =
                    "Saygınlığın <b><color=#33FF66>%90'ı aştı</color></b>! Ülkenin en çok izlenen canlı tartışma programından özel davet aldın!\n\n" +
                    "• Canlı yayında <b>10 zorlu soru-cevap diyaloguna</b> çıkacaksın.\n" +
                    "• <color=#FFB000>Her yanlış cevapta Saygınlığın <b>-%5 düşer</b> ve Risk barın artar, ancak yayın devam eder!</color>\n" +
                    "• Program bittiğinde 9. Seviye sona erecek ve <b>10. SEVİYE (FİNAL)</b> başlayacak!";

                GameObject btnGo = new GameObject("Btn_TvKatil", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                btnGo.transform.SetParent(tvDavetPaneli.transform, false);
                var krt = btnGo.GetComponent<RectTransform>();
                krt.anchoredPosition = new Vector2(0f, -124f);
                krt.sizeDelta = new Vector2(380f, 54f);
                btnGo.GetComponent<Image>().color = new Color(0.14f, 0.50f, 0.78f, 1f);
                GameObject ktGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                ktGo.transform.SetParent(btnGo.transform, false);
                var ktrt = ktGo.GetComponent<RectTransform>();
                ktrt.anchorMin = Vector2.zero; ktrt.anchorMax = Vector2.one;
                var ktTmp = ktGo.GetComponent<TextMeshProUGUI>();
                ktTmp.enableAutoSizing = true; ktTmp.fontSizeMin = 11f; ktTmp.fontSizeMax = 15.5f;
                ktTmp.alignment = TextAlignmentOptions.Center; ktTmp.color = Color.white;
                ktTmp.text = "<b>CANLI YAYINA KATIL (10 DİYALOG)</b>";
            }
        }
        if (tvDavetPaneli != null)
        {
            PonziButonBagla(tvDavetPaneli.transform.Find("Btn_TvKatil"), TvProgramiBaslat);
        }

        // 2) TV PROGRAM PANELİ (10 DİYALOG)
        if (tvProgramPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("TV_Program_Paneli");
            if (mevcut != null) tvProgramPaneli = mevcut.gameObject;
            else
            {
                tvProgramPaneli = new GameObject("TV_Program_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                tvProgramPaneli.transform.SetParent(oyunIciGrubu.transform, false);
                var rt = tvProgramPaneli.GetComponent<RectTransform>();
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(790f, 415f);
                tvProgramPaneli.GetComponent<Image>().color = new Color(0.05f, 0.08f, 0.16f, 0.99f);

                GameObject bGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                bGo.transform.SetParent(tvProgramPaneli.transform, false);
                var brt = bGo.GetComponent<RectTransform>();
                brt.anchoredPosition = new Vector2(0f, 178f);
                brt.sizeDelta = new Vector2(750f, 32f);
                tvBaslikText = bGo.GetComponent<TextMeshProUGUI>();
                tvBaslikText.enableAutoSizing = true; tvBaslikText.fontSizeMin = 12f; tvBaslikText.fontSizeMax = 18.5f;
                tvBaslikText.alignment = TextAlignmentOptions.Center; tvBaslikText.color = new Color(0.30f, 0.85f, 1f, 1f);

                GameObject dGo = new GameObject("Durum_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                dGo.transform.SetParent(tvProgramPaneli.transform, false);
                var drt = dGo.GetComponent<RectTransform>();
                drt.anchoredPosition = new Vector2(0f, 146f);
                drt.sizeDelta = new Vector2(750f, 28f);
                tvDurumText = dGo.GetComponent<TextMeshProUGUI>();
                tvDurumText.enableAutoSizing = true; tvDurumText.fontSizeMin = 10f; tvDurumText.fontSizeMax = 13.5f;
                tvDurumText.alignment = TextAlignmentOptions.Center; tvDurumText.color = Color.white;

                GameObject sGo = new GameObject("Soru_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                sGo.transform.SetParent(tvProgramPaneli.transform, false);
                var srt = sGo.GetComponent<RectTransform>();
                srt.anchoredPosition = new Vector2(0f, 70f);
                srt.sizeDelta = new Vector2(740f, 108f);
                tvSoruText = sGo.GetComponent<TextMeshProUGUI>();
                tvSoruText.enableAutoSizing = true; tvSoruText.fontSizeMin = 10f; tvSoruText.fontSizeMax = 14.5f;
                tvSoruText.alignment = TextAlignmentOptions.Center; tvSoruText.color = Color.white;

                tvSecenekButonlari = new Button[3];
                float[] yPos = { -22f, -84f, -146f };
                for (int i = 0; i < 3; i++)
                {
                    GameObject btnGo = new GameObject("Btn_TvSecenek_" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                    btnGo.transform.SetParent(tvProgramPaneli.transform, false);
                    var btrt = btnGo.GetComponent<RectTransform>();
                    btrt.anchoredPosition = new Vector2(0f, yPos[i]);
                    btrt.sizeDelta = new Vector2(720f, 52f);
                    btnGo.GetComponent<Image>().color = new Color(0.14f, 0.24f, 0.38f, 1f);

                    GameObject tGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                    tGo.transform.SetParent(btnGo.transform, false);
                    var trt = tGo.GetComponent<RectTransform>();
                    trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
                    trt.offsetMin = new Vector2(10f, 3f); trt.offsetMax = new Vector2(-10f, -3f);
                    var tmp = tGo.GetComponent<TextMeshProUGUI>();
                    tmp.enableAutoSizing = true; tmp.fontSizeMin = 9f; tmp.fontSizeMax = 13.5f;
                    tmp.alignment = TextAlignmentOptions.Center; tmp.color = Color.white;
                }
            }
        }
        if (tvProgramPaneli != null)
        {
            if (tvBaslikText == null) tvBaslikText = tvProgramPaneli.transform.Find("Baslik_Text")?.GetComponent<TMP_Text>();
            if (tvDurumText == null) tvDurumText = tvProgramPaneli.transform.Find("Durum_Text")?.GetComponent<TMP_Text>();
            if (tvSoruText == null) tvSoruText = tvProgramPaneli.transform.Find("Soru_Text")?.GetComponent<TMP_Text>();
            if (tvSecenekButonlari == null || tvSecenekButonlari.Length < 3) tvSecenekButonlari = new Button[3];
            for (int i = 0; i < 3; i++)
            {
                int secim = i + 1;
                Transform bt = tvProgramPaneli.transform.Find("Btn_TvSecenek_" + i);
                if (bt != null)
                {
                    tvSecenekButonlari[i] = bt.GetComponent<Button>();
                    PonziButonBagla(bt, () => TvProgramSecimYap(secim));
                }
            }
        }

        // 3) 10. SEVİYE FİNAL: DEFNE KONUŞMAK İSTİYOR (EVET / HAYIR)
        if (finalDefneSecimPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Final_Defne_Secim_Paneli");
            if (mevcut != null) finalDefneSecimPaneli = mevcut.gameObject;
            else
            {
                finalDefneSecimPaneli = new GameObject("Final_Defne_Secim_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                finalDefneSecimPaneli.transform.SetParent(oyunIciGrubu.transform, false);
                var rt = finalDefneSecimPaneli.GetComponent<RectTransform>();
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(760f, 380f);
                finalDefneSecimPaneli.GetComponent<Image>().color = new Color(0.12f, 0.05f, 0.10f, 0.99f);

                GameObject bGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                bGo.transform.SetParent(finalDefneSecimPaneli.transform, false);
                var brt = bGo.GetComponent<RectTransform>();
                brt.anchoredPosition = new Vector2(0f, 128f);
                brt.sizeDelta = new Vector2(700f, 44f);
                var bTmp = bGo.GetComponent<TextMeshProUGUI>();
                bTmp.enableAutoSizing = true; bTmp.fontSizeMin = 14f; bTmp.fontSizeMax = 22f;
                bTmp.alignment = TextAlignmentOptions.Center; bTmp.color = new Color(1f, 0.55f, 0.78f, 1f);
                bTmp.text = "<b>* FİNAL KARARI — DEFNE SENİNLE KONUŞMAK İSTİYOR *</b>";

                GameObject iGo = new GameObject("Icerik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                iGo.transform.SetParent(finalDefneSecimPaneli.transform, false);
                var irt = iGo.GetComponent<RectTransform>();
                irt.anchoredPosition = new Vector2(0f, 18f);
                irt.sizeDelta = new Vector2(680f, 140f);
                var iTmp = iGo.GetComponent<TextMeshProUGUI>();
                iTmp.enableAutoSizing = true; iTmp.fontSizeMin = 12f; iTmp.fontSizeMax = 17f;
                iTmp.alignment = TextAlignmentOptions.Center; iTmp.color = Color.white;
                iTmp.text =
                    "15 operasyonun ardından akşam ofisinde otururken telefonuna bir mesaj düştü:\n\n" +
                    "<b>Defne:</b> <i>\"Seninle acilen yüz yüze konuşmam gerekiyor. Her şeyi bitirecek bir konu var... Görüşebilir miyiz?\"</i>";

                GameObject evetGo = new GameObject("Btn_FinalEvet", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                evetGo.transform.SetParent(finalDefneSecimPaneli.transform, false);
                var ert = evetGo.GetComponent<RectTransform>();
                ert.anchoredPosition = new Vector2(-175f, -110f);
                ert.sizeDelta = new Vector2(310f, 64f);
                evetGo.GetComponent<Image>().color = new Color(0.14f, 0.50f, 0.30f, 1f);
                GameObject etGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                etGo.transform.SetParent(evetGo.transform, false);
                var etrt = etGo.GetComponent<RectTransform>(); etrt.anchorMin = Vector2.zero; etrt.anchorMax = Vector2.one;
                var etTmp = etGo.GetComponent<TextMeshProUGUI>();
                etTmp.enableAutoSizing = true; etTmp.fontSizeMin = 11f; etTmp.fontSizeMax = 16f;
                etTmp.alignment = TextAlignmentOptions.Center; etTmp.color = Color.white;
                etTmp.text = "<b>EVET\n<size=11>(Defne ile Yüz Yüze Konuş)</size></b>";

                GameObject hayirGo = new GameObject("Btn_FinalHayir", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                hayirGo.transform.SetParent(finalDefneSecimPaneli.transform, false);
                var hrt = hayirGo.GetComponent<RectTransform>();
                hrt.anchoredPosition = new Vector2(175f, -110f);
                hrt.sizeDelta = new Vector2(310f, 64f);
                hayirGo.GetComponent<Image>().color = new Color(0.62f, 0.14f, 0.16f, 1f);
                GameObject htGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                htGo.transform.SetParent(hayirGo.transform, false);
                var htrt = htGo.GetComponent<RectTransform>(); htrt.anchorMin = Vector2.zero; htrt.anchorMax = Vector2.one;
                var htTmp = htGo.GetComponent<TextMeshProUGUI>();
                htTmp.enableAutoSizing = true; htTmp.fontSizeMin = 11f; htTmp.fontSizeMax = 16f;
                htTmp.alignment = TextAlignmentOptions.Center; htTmp.color = Color.white;
                htTmp.text = "<b>HAYIR\n<size=11>(Konuşmayı Reddet)</size></b>";
            }
        }
        if (finalDefneSecimPaneli != null)
        {
            PonziButonBagla(finalDefneSecimPaneli.transform.Find("Btn_FinalEvet"), FinalDefneKonusmaBaslat);
            PonziButonBagla(finalDefneSecimPaneli.transform.Find("Btn_FinalHayir"), FinalHayirCaylakIhaneti);
        }

        // 4) DEFNE FİNAL KONUŞMA PANELİ (ADIM ADIM İTİRAF)
        if (finalDefneKonusmaPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Final_Defne_Konusma_Paneli");
            if (mevcut != null) finalDefneKonusmaPaneli = mevcut.gameObject;
            else
            {
                finalDefneKonusmaPaneli = new GameObject("Final_Defne_Konusma_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                finalDefneKonusmaPaneli.transform.SetParent(oyunIciGrubu.transform, false);
                var rt = finalDefneKonusmaPaneli.GetComponent<RectTransform>();
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(760f, 380f);
                finalDefneKonusmaPaneli.GetComponent<Image>().color = new Color(0.08f, 0.05f, 0.12f, 0.99f);

                GameObject kGo = new GameObject("Konusma_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                kGo.transform.SetParent(finalDefneKonusmaPaneli.transform, false);
                var krt = kGo.GetComponent<RectTransform>();
                krt.anchoredPosition = new Vector2(0f, 34f);
                krt.sizeDelta = new Vector2(700f, 220f);
                finalDefneKonusmaText = kGo.GetComponent<TextMeshProUGUI>();
                finalDefneKonusmaText.enableAutoSizing = true; finalDefneKonusmaText.fontSizeMin = 12f; finalDefneKonusmaText.fontSizeMax = 18f;
                finalDefneKonusmaText.alignment = TextAlignmentOptions.Center; finalDefneKonusmaText.color = Color.white;

                GameObject dGo = new GameObject("Btn_FinalDevam", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                dGo.transform.SetParent(finalDefneKonusmaPaneli.transform, false);
                var drt = dGo.GetComponent<RectTransform>();
                drt.anchoredPosition = new Vector2(0f, -126f);
                drt.sizeDelta = new Vector2(360f, 54f);
                dGo.GetComponent<Image>().color = new Color(0.58f, 0.18f, 0.34f, 1f);
                GameObject dtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                dtGo.transform.SetParent(dGo.transform, false);
                var dtrt = dtGo.GetComponent<RectTransform>(); dtrt.anchorMin = Vector2.zero; dtrt.anchorMax = Vector2.one;
                var dtTmp = dtGo.GetComponent<TextMeshProUGUI>();
                dtTmp.enableAutoSizing = true; dtTmp.fontSizeMin = 11f; dtTmp.fontSizeMax = 15.5f;
                dtTmp.alignment = TextAlignmentOptions.Center; dtTmp.color = Color.white;
                dtTmp.text = "<b>DEVAM ET</b>";
            }
        }
        if (finalDefneKonusmaPaneli != null)
        {
            if (finalDefneKonusmaText == null) finalDefneKonusmaText = finalDefneKonusmaPaneli.transform.Find("Konusma_Text")?.GetComponent<TMP_Text>();
            Transform dT = finalDefneKonusmaPaneli.transform.Find("Btn_FinalDevam");
            if (dT != null)
            {
                finalDefneDevamBtn = dT.GetComponent<Button>();
                PonziButonBagla(dT, FinalDefneKonusmaIlerle);
            }
        }
    }

    public void TvDavetPaneliniAc()
    {
        FinalPanelleriniHazirla();
        if (tvDavetPaneli != null) SadeceAktifPaneliGoster(tvDavetPaneli);
    }

    public void TvProgramiBaslat()
    {
        FinalPanelleriniHazirla();
        tvProgramiAktif = true;
        tvAdimIndex = 0;
        TvProgramEkraniniGuncelle("");
        if (tvProgramPaneli != null) SadeceAktifPaneliGoster(tvProgramPaneli);
    }

    private void TvProgramEkraniniGuncelle(string tepki)
    {
        if (tvProgramSorulari == null || tvAdimIndex >= tvProgramSorulari.Length) return;
        var asama = tvProgramSorulari[tvAdimIndex];

        if (tvBaslikText != null)
            tvBaslikText.text = "<b>[CANLI TV YAYINI | SORU " + (tvAdimIndex + 1) + "/10]</b>";

        if (tvDurumText != null)
            tvDurumText.text = "<b>Saygınlık: <color=#33FF66>%" + (int)sayginlik + "</color>  |  Risk Barı: <color=#FF4D4D>%" + (int)riskSeviyesi + "</color></b>";

        if (tvSoruText != null)
        {
            string onceki = !string.IsNullOrEmpty(tepki) ? tepki + "\n\n" : "";
            tvSoruText.text = onceki + "<b>" + asama.kurbanCumlesi + "</b>";
        }

        string[] secenekler = { asama.secenek1Yazi, asama.secenek2Yazi, asama.secenek3Yazi };
        for (int i = 0; i < 3; i++)
        {
            if (tvSecenekButonlari != null && i < tvSecenekButonlari.Length && tvSecenekButonlari[i] != null)
            {
                TMP_Text t = tvSecenekButonlari[i].GetComponentInChildren<TMP_Text>();
                if (t != null) t.text = "<b>" + (i + 1) + ")</b> " + secenekler[i];
            }
        }
    }

    public void TvProgramSecimYap(int secilen)
    {
        if (!tvProgramiAktif || tvProgramSorulari == null || tvAdimIndex >= tvProgramSorulari.Length) return;
        var asama = tvProgramSorulari[tvAdimIndex];
        string tepki = "";

        if (secilen == asama.dogruSecenek)
        {
            sayginlik = Mathf.Clamp(sayginlik + 1f, 0f, 100f);
            tepki = "<color=#33FF66><i>" + asama.basariliTepki + "</i></color>";
        }
        else
        {
            // Yanlış cevapta saygınlık %5 düşer ve risk artar, ama diyalog devam eder!
            sayginlik = Mathf.Clamp(sayginlik - 5f, 0f, 100f);
            riskSeviyesi = Mathf.Clamp(riskSeviyesi + 6f, 0f, 100f);
            tepki = "<color=#FF4D4D><b>[SAYGINLIK -%5 | RİSK +6]</b> <i>" + asama.basarisizTepki + "</i></color>";
        }

        UIGuncelle(true);

        if (tvAdimIndex < tvProgramSorulari.Length - 1)
        {
            tvAdimIndex++;
            TvProgramEkraniniGuncelle(tepki);
        }
        else
        {
            // 10 diyalog bitti -> 9. Seviye sona erer, 10. Seviye (FİNAL) başlar!
            tvProgramiAktif = false;
            tvProgramiTamamlandi = true;
            if (tvProgramPaneli != null) tvProgramPaneli.SetActive(false);

            if (Application.isPlaying)
                StartCoroutine(OnuncuSeviyeGecisRoutine());
            else
            {
                onuncuSeviyeAktif = true;
                UIGuncelle(true);
                UcuncuSeviyeAkisiniYonet();
            }
        }
    }

    private IEnumerator OnuncuSeviyeGecisRoutine()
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
                seviyeGecisText.text = "<b>10. SEVİYE</b>\n<size=28><color=#FF4D4D>FİNAL</color></size>";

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

                yield return new WaitForSeconds(1.3f);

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

        onuncuSeviyeAktif = true;
        onuncuSeviyeTamamlananKurban = 0;
        sonGelistirmeBildirimi +=
            "<color=#FF4D4D><b>* 10. SEVİYE (FİNAL) BAŞLADI! *</b></color>\n" +
            "Canlı TV yayını bitti! Kalan Saygınlığın: <b>%" + (int)sayginlik + "</b> (Finalde %80 ve üzeri kritik olacak!).\n" +
            "• <b>15 kurban</b> daha dolandırdığında büyük final yüzleşmesi başlayacak (Gün mantığı ve Defne takibi devam ediyor)!\n";

        AnaOyunEkraninaDon();
        CokluSlotBarGuncelle();
        UIGuncelle(true);
        OyunuKaydet();
        UcuncuSeviyeAkisiniYonet();
    }

    public void FinalDefneSecimPaneliniAc()
    {
        FinalPanelleriniHazirla();
        if (finalDefneSecimPaneli != null) SadeceAktifPaneliGoster(finalDefneSecimPaneli);
    }

    public void FinalDefneKonusmaBaslat()
    {
        FinalPanelleriniHazirla();
        finalDefneKonusmaAdimi = 0;
        FinalDefneKonusmaEkraniniGuncelle();
        if (finalDefneKonusmaPaneli != null) SadeceAktifPaneliGoster(finalDefneKonusmaPaneli);
    }

    private void FinalDefneKonusmaEkraniniGuncelle()
    {
        if (finalDefneKonusmaText == null) return;

        TMP_Text btnTxt = finalDefneDevamBtn != null ? finalDefneDevamBtn.GetComponentInChildren<TMP_Text>() : null;

        if (finalDefneKonusmaAdimi == 0)
        {
            finalDefneKonusmaText.text =
                "<b><color=#FF88CC>[1/3] DEFNE'NİN İTİRAFI</color></b>\n\n" +
                "Defne karşına oturdu ve derin bir nefes aldı:\n\n" +
                "<i>\"Sana en başından beri söylemediğim bir gerçek var... Ben sıradan bir restorasyon mimarı değilim. <b>Devlet tarafından seni takip etmek için gizlice görevlendirildim.</b>\"</i>";
            if (btnTxt != null) btnTxt.text = "<b>DEVAM ET</b>";
        }
        else if (finalDefneKonusmaAdimi == 1)
        {
            finalDefneKonusmaText.text =
                "<b><color=#FF88CC>[2/3] DOSYA MASADA</color></b>\n\n" +
                "Defne çantasından kalın bir klasör çıkarıp masaya koydu:\n\n" +
                "<i>\"Bir süredir tüm hareketlerinden, kurduğun paravan ağlardan ve " + KurumMetni("holdinginin", "kulübünün") + " arkasındaki gizli para trafiğinden şüpheleniyorlardı. Yanında kalarak her şeyi adım adım belgeledim.\"</i>";
            if (btnTxt != null) btnTxt.text = "<b>DEVAM ET</b>";
        }
        else
        {
            finalDefneKonusmaText.text =
                "<b><color=#FF4D4D>[3/3] TESLİM OLMA ÇAĞRISI</color></b>\n\n" +
                "Defne gözlerinin içine baktı:\n\n" +
                "<i>\"Bugüne kadar yaptığın tüm dolandırıcılıkların ve Ponzi sisteminin eksiksiz dosyasını bütün belgeleriyle <b>emniyete sundum</b>. Bina sarıldı... Artık direnme, <b>teslim olmanı istiyorum.</b>\"</i>\n\n" +
                "<size=13><color=#FFB000>(Mevcut Saygınlığın: %" + (int)sayginlik + " | Tutuksuz yargılanma eşiği: %80)</color></size>";
            if (btnTxt != null) btnTxt.text = "<b>TESLİM OL (FİNAL SONUCUNU GÖR)</b>";
        }
    }

    public void FinalDefneKonusmaIlerle()
    {
        if (finalDefneKonusmaAdimi < 2)
        {
            finalDefneKonusmaAdimi++;
            FinalDefneKonusmaEkraniniGuncelle();
            return;
        }

        // EVET SENARYOSU SONUCU: Saygınlık >= %80 -> Tutuksuz yargılanıp yurt dışına kaçış; < %80 -> Direkt müebbet!
        if (finalDefneKonusmaPaneli != null) finalDefneKonusmaPaneli.SetActive(false);

        if (sayginlik >= 80f)
        {
            OyunBittiEkraniGoster(
                "TEBRİKLER! FİNAL — YURT DIŞINA KAÇTIN!",
                "Teslim oldun ancak %" + (int)sayginlik + " seviyesindeki yüksek Saygınlığın ve " + KurumMetni("kurumsal itibarın", "kulüp itibarın") + " sayesinde mahkeme tutuksuz yargılanmana karar verdi!\n" +
                "İlk fırsatta tüm servetinle yurt dışına kaçtın ve yakalanmadan yeni bir hayata başladın.\n\nOyun Bitti — Özgürsün!",
                true
            );
        }
        else
        {
            OyunBittiEkraniGoster(
                "FİNAL — MÜEBBET HAPİS!",
                "Defne'nin emniyete sunduğu eksiksiz belgelerle hakim karşısına çıktın.\n" +
                "Saygınlığın %" + (int)sayginlik + " seviyesinde kaldığı (%80'in altında) için hiçbir kamuoyu veya " + KurumMetni("kurumsal koruma", "camia koruması") + " sağlayamadın ve doğrudan MÜEBBET HAPİS cezasına çarptırıldın!\n\nOyun Bitti!",
                true
            );
        }
    }

    public void FinalHayirCaylakIhaneti()
    {
        if (finalDefneSecimPaneli != null) finalDefneSecimPaneli.SetActive(false);

        string caylak = secilenCaylakIndex > 0 ? CaylakKisaAdi() : "Çaylağın";
        OyunBittiEkraniGoster(
            "FİNAL — İHANET VE ÖLÜM!",
            "Konuşmayı reddettiğin için Defne senden ayrıldı ve hayatından tamamen çıktı.\n\n" +
            "Aynı gece yanında çalıştırdığın çaylağın (" + caylak + ") silahla ofisine girdi: \"Başından beri bu paranın tamamı benim hakkımdı!\" dedi, seni orada öldürdü ve tüm servetini alıp yurt dışına kaçtı.\n\nOyun Bitti!",
            true
        );
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    // Test 18: Doğrudan 9. Seviye Canlı TV Programına (Saygınlık > %90) atlar
    public void TestDokuzuncuSeviyeTvAtla()
    {
        TestSekizinciSeviyePonziAtla();
        testModuAktif = true;
        StopAllCoroutines();
        if (ponziPaneli != null) ponziPaneli.SetActive(false);
        ponziHedefTamamlandi = true;
        dokuzuncuSeviyeAktif = true;
        sayginlik = 92f;
        riskSeviyesi = 25f;
        tvProgramiGosterildi = false;
        tvProgramiTamamlandi = false;
        FinalPanelleriniHazirla();
        UIGuncelle(true);
    }

    // Test 19: Doğrudan 10. Seviye (FİNAL) 15 kurban sonrası Defne Konuşma Seçimine (Evet/Hayır) atlar
    public void TestOnuncuSeviyeFinalAtla()
    {
        TestDokuzuncuSeviyeTvAtla();
        testModuAktif = true;
        StopAllCoroutines();
        FinalPanelleriniGizle();
        tvProgramiGosterildi = true;
        tvProgramiTamamlandi = true;
        onuncuSeviyeAktif = true;
        onuncuSeviyeTamamlananKurban = 14;
        finalOlayiBasladi = false;
        sayginlik = 84f; // >= %80 (Evet'te tutuksuz yargılanıp kaçış; TV'de hata yapıp %80 altına inerse müebbet!)
        UIGuncelle(true);
        UcuncuSeviyeAkisiniYonet();
    }
#endif
}
