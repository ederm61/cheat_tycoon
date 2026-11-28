using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public partial class OyunYoneticisi
{
    [Header("8. Seviye: Ponzi Sistemi & Sistem Güvenlik Barı")]
    // Holding + 10 kurban sonunda en iyi ihtimalle ulaşılan servet tahmini: ~3.500.000 TL -> 2 katı hedef: 7.000.000 TL
    public const float PONZI_EN_IYI_PARA_TAHMINI = 3500000f;
    public const float PONZI_VARSAYILAN_HEDEF = 7000000f;

    public int holdingTamamlananKurban = 0; // Holding seçildikten sonra 10 kurban tamamlanınca 8. Seviye başlar
    public bool sekizinciSeviyeGosterildi = false;
    public bool sekizinciSeviyeAktif = false;
    public bool ponziHedefTamamlandi = false;
    public bool dokuzuncuSeviyeAktif = false;
    public float ponziHedefPara = PONZI_VARSAYILAN_HEDEF;
    public float sistemGuven = 75f; // %0 - %100 (Risk barının altında görünür; %0 olursa sistem çöker!)
    public int ponziUyeSayisi = 0;
    public float ponziOrtalamaVaat = 40f;
    public int ponziAdayIndex = 0;
    public int ponziDiyalogAdimi = 0; // 0, 1, 2 -> 3'lü ikna diyalogları; 3 -> Teklif Masası (Giriş Parası & Vaat)
    public float ponziTeklifGirisParasi = 250000f;
    public int ponziTeklifVaatYuzdesi = 45;

    public GameObject sistemGuvenBarBg;
    public Image sistemGuvenBarFill;
    public TMP_Text sistemGuvenBarText;
    public GameObject ponziButonuObjesi;
    public GameObject ponziPaneli;
    public TMP_Text ponziBaslikText;
    public TMP_Text ponziDurumText;
    public TMP_Text ponziProfilVeSoruText;
    public Button[] ponziDiyalogButonlari = new Button[3];
    public GameObject ponziTeklifGrubu;
    public TMP_Text ponziTeklifOzetText;
    public Button ponziKarPayiBtn;

    private PonziYatirimci[] ponziYatirimciHavuzu;
    private int ponziHavuzYolu = -1;

    public void PonziDurumunuSifirla()
    {
        holdingTamamlananKurban = 0;
        sekizinciSeviyeGosterildi = false;
        sekizinciSeviyeAktif = false;
        ponziHedefTamamlandi = false;
        dokuzuncuSeviyeAktif = false;
        ponziHedefPara = PONZI_VARSAYILAN_HEDEF;
        sistemGuven = 75f;
        ponziUyeSayisi = 0;
        ponziOrtalamaVaat = 40f;
        ponziAdayIndex = 0;
        ponziDiyalogAdimi = 0;
        ponziTeklifGirisParasi = 250000f;
        ponziTeklifVaatYuzdesi = 45;
    }

    private void PonziYatirimcilariHazirla()
    {
        if (ponziYatirimciHavuzu != null && ponziYatirimciHavuzu.Length >= 12 && ponziHavuzYolu == secilenSayginlikYolu) return;
        ponziHavuzYolu = secilenSayginlikYolu;

        ponziYatirimciHavuzu = new PonziYatirimci[]
        {
            // 1) Kriptocu Serkan — Yüksek getiri/hız arayan (örtük profil)
            new PonziYatirimci {
                ad = "Kriptocu Serkan (31)",
                biyografiNotu = "Bilgisayar mühendisliğini 3. sınıfta bırakıp dijital varlık alım satımına geçti. Son 5 yıldır hiçbir devlet bankası şubesine uğramadı; gün içinde 4 ekranda canlı grafik takip ediyor ve uzun vadeli planları 'zaman kaybı' olarak görüyor.",
                minVaat = 60, maxVaat = 150, maxButce = 550000f,
                asamalar = new CokAdimliAsama[] {
                    AsamaOlustur("Kanka masaya oturduk ama bana klasik mevduat anlatacaksan hiç başlamayalım. Senin sistemin farkı ne?",
                        "Beş yıllık sabit getiri takvimiyle enflasyona yakın ama huzurlu bir birikim modeli kurduk.",
                        "Erken aşama kurucu havuzunda hızlı likidite döngüsüyle kısa sürede yüksek katlama hedefliyoruz.",
                        "Şu an sadece devlet tahvili ve hazine bonosu ağırlıklı temkinli bir portföy yönetiyoruz.", 2, "", ""),
                    AsamaOlustur("İyi de herkes duyunca bu pastadaki pay küçülmez mi? Neden özellikle bugün dahil olayım?",
                        "İlk halkadaki kurucu yatırımcılar sonraki her yeni girişten öncelikli kâr payı dilimi alıyor.",
                        "İstersen birkaç ay dışarıdan izle, sistem oturunca sen de standart listeden katılırsın.",
                        "Sisteme ne zaman girersen gir tüm üyeler yıl sonunda eşit ve sabit oranla pay alıyor.", 1, "", ""),
                    AsamaOlustur("Güzel konuşuyorsun ama paramı içeride yıllarca kilitleyeceksen benim işime yaramaz.",
                        "Anaparan üç yıl boyunca blokeli kalır, sadece vade sonunda çekim talebi verebilirsin.",
                        "İlk kâr payını iki hafta içinde çekebilir, istersen kazancını yeniden katlamaya bırakabilirsin.",
                        "Çekim işlemleri sadece noter onaylı yıllık genel kurul toplantılarında yapılabiliyor.", 2, "", "")
                }
            },
            // 2) Emekli Albay Haluk — Temkinli / abartıdan şüphelenen (örtük profil)
            new PonziYatirimci {
                ad = "Emekli Albay Haluk (62)",
                biyografiNotu = "35 yıl TSK'da lojistik ve denetim görevlerinde bulundu. Emekli ikramiyesini yıllardır altın ve devlet tahvilinde tutuyor. Geçen yıl bir arkadaşının 'üç ayda üç katı' diyen bir fondan battığına şahit oldu.",
                minVaat = 20, maxVaat = 50, maxButce = 400000f,
                asamalar = new CokAdimliAsama[] {
                    AsamaOlustur("Evlat, ben ömrümde bedava peynirin sadece fare kapanında olduğunu gördüm. Bu yapının dayanağı nedir?",
                        "Bir ayda paranızı üçe katlayan gizli bir uluslararası arbitraj havuzumuz var Albayım.",
                        KurumMetni("Holdingimizin", "Kulübümüzün") + " resmi çatısı altında, ölçülü oranlarla ve düzenli raporlamayla işleyen bir fon kurduk.",
                        "Resmi prosedürle vakit kaybetmeden elden nakit toplayıp yüksek marjlı işlemler yapıyoruz.", 2, "", ""),
                    AsamaOlustur(KurumMetni("Holdingin", "Kulübün") + " adını duydum ama yine de sorayım: Uçuk kâr dağıtan yerler hep batıyor, sizin çizginiz ne?",
                        "Sınırlı kontenjanla yüzde 150 garanti getiri veriyoruz, kaybetme ihtimali kesinlikle sıfır.",
                        "Piyasa ne verirse onu paylaşıyoruz, bazen çok büyük vurgun oluyor bazen bekliyoruz.",
                        "Abartılı vaatlerden özellikle kaçınıyoruz; piyasa üstü ama gerçekçi ve sürdürülebilir oranla ilerliyoruz.", 3, "", ""),
                    AsamaOlustur("Peki hesap hareketlerini ve kâr dağıtımını takip etmek istediğimde nasıl bir disiplin var?",
                        "Her ay başında resmi özet tablosu paylaşılır, kâr payları aksatılmadan belirlenen günde yatar.",
                        "Gizlilik gereği hiçbir yazılı kayıt veya tablo paylaşmıyoruz, sadece sözlü güvenle ilerliyoruz.",
                        "Sistem tamamen otomatik işliyor, üyelerin hesap detaylarını sormasına gerek kalmıyor.", 1, "", "")
                }
            },
            // 3) Sanayici İhsan Bey — Analitik / sistem mantığı arayan (örtük profil)
            new PonziYatirimci {
                ad = "Sanayici İhsan Bey (54)",
                biyografiNotu = "Gebze'de iki adet makine parçası fabrikası yönetiyor. Karar vermeden önce her zaman nakit akış şemasını ve tedarik zincirini sorar. Ne aşırı düşük ne de akıl dışı oranlara itibar eder.",
                minVaat = 35, maxVaat = 80, maxButce = 750000f,
                asamalar = new CokAdimliAsama[] {
                    AsamaOlustur("Fabrika işletiyorum, bana süslü reklam cümlesi kurma. Bu havuzun nakit akışı nereden dönüyor?",
                        KurumMetni("Holding iştiraklerimizin", "Kulüp sponsorluklarımızın") + " ticari hacmi ve yeni ortak girişleriyle sürekli dönen bir likidite havuzumuz var.",
                        "Ticari sır olduğu için işleyişi anlatmıyoruz İhsan Bey, sadece sermaye koyup bekliyorsunuz.",
                        "Toplanan nakdi tamamen yüksek kaldıraçlı kripto işlemlerinde değerlendirip şansımızı deniyoruz.", 1, "", ""),
                    AsamaOlustur("Nakit döngüsü mantıklı görünüyor. Peki mevcut yatırımcıların ödeme takvimi nasıl işliyor?",
                        "Henüz kimseye ödeme yapmadık, sermaye biraz daha birikince dağıtıma başlamayı planlıyoruz.",
                        "İlk dönem ortaklarımız kâr paylarını gününde aldı; memnuniyetle yeni referanslar getirmeye devam ediyorlar.",
                        "Ödemeleri yıl sonunda toplu yapıyoruz, ara dönemlerde yatırımcılarla temas kurmuyoruz.", 2, "", ""),
                    AsamaOlustur("Sermayemi bölmek istemiyorum ama büyük tutar koyarsam bana sağlanan kurumsal avantaj ne olacak?",
                        "Büyük sermayeli kurucu ortaklar öncelikli ödeme listesinde yer alır ve doğrudan yönetimle temas kurar.",
                        "Ne kadar yatırırsanız yatırın sıradan küçük yatırımcılarla aynı bekleme sırasına girersiniz.",
                        "Büyük tutarlarda ilk yıl hiç kâr payı verilmez, ikinci yıldan itibaren hak kazanırsınız.", 1, "", "")
                }
            },
            // 4) Sosyetik Hande Hanım — Statü & VIP ayrıcalık arayan (örtük profil)
            new PonziYatirimci {
                ad = "Sosyetik Hande Hanım (38)",
                biyografiNotu = "Nişantaşı'nda özel davetlerin ve sanat müzayedelerinin aranan ismi. Arkadaş çevresinde 'herkesin giremediği' kulüplerden ve yüksek kazançlı özel portföylerden bahsetmeyi çok seviyor.",
                minVaat = 50, maxVaat = 120, maxButce = 650000f,
                asamalar = new CokAdimliAsama[] {
                    AsamaOlustur("Tatlım herkes bir fondan bahsediyor, seninkini sıradan banka ürünlerinden ayıran ne?",
                        "Sadece özel davetle kabul edilen seçkin " + KurumMetni("holding kulübümüz", "VIP kulüp locamız") + ", yüksek getirili elit bir sermaye havuzu sunuyor.",
                        "Herkesin küçük tutarlarla katılabildiği, tamamen halka açık standart bir tasarruf fonu kurduk.",
                        "Küçük esnaf ve memurlar için mütevazı oranlı geleneksel bir yardımlaşma sandığı işletiyoruz.", 1, "", ""),
                    AsamaOlustur("Özel davet kısmı kulağa çok hoş geldi! Peki bu kulüpte kimler var, ortam nasıl?",
                        "Şehirdeki tanınmış iş insanları ve özel portföy sahipleri şimdiden kurucu listede yerini aldı.",
                        "Üyelerimizin çoğu emekli maaşından biriktiren mütevazı vatandaşlar, çok sakin bir ortam.",
                        "Henüz ilk üyemiz siz olacaksınız, sizden sonra reklam verip üye toplamaya çalışacağız.", 1, "", ""),
                    AsamaOlustur("Harika! Peki sezon sonunda arkadaşlarıma gururla anlatabileceğim iddialı bir kazanç olur mu?",
                        "Enflasyonun biraz altında kalabiliriz ama önemli olan paranızın güvende durması.",
                        "Sadece anaparanızı koruyoruz, ekstra bir getiri beklentisiyle girmemenizi öneririm.",
                        "Elit havuzumuz piyasa ortalamasının çok üstünde, statünüze yakışan dikkat çekici bir getiri sağlıyor.", 3, "", "")
                }
            },
            // 5) Eczacı Sevgi Hanım — Güven & şeffaflık odaklı (örtük profil)
            new PonziYatirimci {
                ad = "Eczacı Sevgi Hanım (47)",
                biyografiNotu = "18 yıldır aynı semtte eczane işletiyor. Her akşam kasa defterini kuruşu kuruşuna tutar. Televizyonda yüksek kâr vaat eden ponzi haberlerini izlediğinde hep 'insanlar buna nasıl kanıyor' der.",
                minVaat = 20, maxVaat = 55, maxButce = 350000f,
                asamalar = new CokAdimliAsama[] {
                    AsamaOlustur("Son zamanlarda çok fon battı, yılların emeğini emanet ederken neye güveneceğim?",
                        "Yüzde 200 kazanç için biraz cesaret gerekir Sevgi Hanım, tereddüt eden fırsat kaçırır.",
                        KurumMetni("Holdingimizin", "Kulübümüzün") + " şehirdeki saygın konumu, abartısız makul oranlarımız ve düzenli ödemelerimiz en büyük güvencemiz.",
                        "Paraları yurt dışı gizli hesaplara aktarıp vergisiz büyütüyoruz, kimse izini süremez.", 2, "", ""),
                    AsamaOlustur("Peki ileride sistemde bir tıkanma olursa yatırımcıların paniğini nasıl önlüyorsunuz?",
                        "Sistem güven endeksimizi sürekli yüksek tutuyor, kâr payı rezervlerini önceden ayırarak ilerliyoruz.",
                        "Piyasa koşullarına göre bakarız, bazen ödemeler birkaç ay gecikebiliyor ama sabretmek lazım.",
                        "İçeri giren para kolay kolay çıkmaz, herkes mecbur sistemde kalacağı için sorun olmaz.", 1, "", ""),
                    AsamaOlustur("Bana uçuk rakamlar değil, gerçekten ödenebilir bir düzen lazım. Bu konuda söz verebilir misiniz?",
                        "Kesinlikle; göz boyayan hayali yüzdeler yerine düzenli ve makul bir kâr paylaşımı uyguluyoruz.",
                        "Önümüzdeki ay paranızı üçe katlayacağız, bu fırsat bir daha ömrünüzde karşınıza çıkmaz.",
                        "Hiçbir şeyin garantisi yok, şansımız yaver giderse hep birlikte büyük kazanırız.", 1, "", "")
                }
            },
            // 6) Galerici Murat — Sıcak para & çevre gücü (örtük profil)
            new PonziYatirimci {
                ad = "Galerici Murat (41)",
                biyografiNotu = "Oto galericiler sitesinde 3 dükkan sahibi. Nakdin kasada boş durmasını sevmez, hızlı devir yapan işlere bayılır. Çevresindeki diğer esnaflarla sürekli 'yeni fırsat' konuşur.",
                minVaat = 40, maxVaat = 100, maxButce = 600000f,
                asamalar = new CokAdimliAsama[] {
                    AsamaOlustur("Kardeşim galeride araba çevirmekten yoruldum, bu işte sıcak para gerçekten hızlı dönüyor mu?",
                        "Sıcak para döngüsü çok seri Murat Bey; " + KurumMetni("holding", "kulüp") + " havuzumuz nakdi bekletmeden güçlü kâr üretiyor.",
                        "Sermayemiz 10 yıllık uzun vadeli arazi projelerinde kilitli kalıyor, sıcak para akışı yok.",
                        "Kazanç olup olmayacağı ancak 2 yıl sonraki şirket bilançosu kapanınca belli olacak.", 1, "", ""),
                    AsamaOlustur("Peki sitedeki diğer galerici dostlarımı da bu havuza getirsem benim kazancım nasıl etkilenir?",
                        "Kimseye bahsetme, yeni üye gelmesini istemiyoruz; içerisi zaten yeterince kalabalık.",
                        "Yeni sermaye girişi havuzu büyüttüğü için senin öncelikli kâr payın ve avantajın daha da güçlenir.",
                        "Başka tanıdık getirirsen mevcut kârı aranızda bölmek zorunda kalırız, payın düşer.", 2, "", ""),
                    AsamaOlustur("Eyvallah, peki nakde sıkıştığım bir gün içerideki kârımı hızlıca çekebilir miyim?",
                        "Kâr payı dağıtım günlerinde beklemeden doğrudan hesabına geçiyor, seni hiç yormuyoruz.",
                        "Çekim için önce 6 ay önceden yazılı dilekçe verip yönetim kurulunu beklemen şart.",
                        "Sadece sistem tamamen kapandığında toplu ödeme yapıyoruz, ara çekim mümkün değil.", 1, "", "")
                }
            },
            // 7) Plastik Cerrah Dr. Burak — Gizli servet & elit kulüp (örtük profil)
            new PonziYatirimci {
                ad = "Plastik Cerrah Dr. Burak (44)",
                biyografiNotu = "Özel kliniğinde yurt dışından gelen hastalara işlem yapıyor. Yüksek nakit geliri var ama adının basında veya kalabalık ortamlarda geçmesini hiç istemiyor; elit ve gizli yatırım ortamlarını tercih ediyor.",
                minVaat = 45, maxVaat = 95, maxButce = 800000f,
                asamalar = new CokAdimliAsama[] {
                    AsamaOlustur("Yoğun ameliyat programım arasında zaman ayırdım. Bu yapıda mahremiyet ne kadar korunuyor?",
                        "Üye listelerimiz sosyal medyada reklam olarak paylaşılıyor, herkes kimin ne yatırdığını görüyor.",
                        KurumMetni("Holding", "Kulüp") + " özel portföyümüzde tüm ortaklar gizlilik sözleşmesiyle korunur, isimler kesinlikle dışarı çıkmaz.",
                        "Her hafta basın toplantısı düzenleyip yeni katılan doktor ve iş insanlarını duyuruyoruz.", 2, "", ""),
                    AsamaOlustur("Gizlilik tamam. Peki kliniğin kazancını bağlarken getiri açısından tatmin edici olacak mı?",
                        "Banka faizinin altında kalıyor ama en azından gizli bir kulübe üye olmuş olursunuz.",
                        "Seçkin sermaye havuzumuz klasik finans araçlarının epey üzerinde, güçlü ve prestijli getiri sunuyor.",
                        "İlk iki yıl hiç kâr beklemeden sadece sistemi desteklemek için para yatırmanız gerekiyor.", 2, "", ""),
                    AsamaOlustur("Son soru: Bu süreci bizzat takip edecek vaktim yok, yönetim tarafı nasıl işliyor?",
                        "Her gün iki saat toplantıya katılıp yeni üye bulma işini kendiniz yürütmek zorundasınız.",
                        "Tüm operasyon ve nakit yönetimi " + KurumMetni("holding", "kulüp") + " ekibimizce yürütülür; siz sadece kâr payınızı alırsınız.",
                        "Kendi muhasebecinizle birlikte her hafta şubemize gelip evrak imzalamanız gerekiyor.", 2, "", "")
                }
            },
            // 8) Emekli Öğretmen Nermin Hanım — Güvenli, düşük-orta getiri (örtük profil)
            new PonziYatirimci {
                ad = "Emekli Öğretmen Nermin Hanım (64)",
                biyografiNotu = "30 yıl lise edebiyat öğretmenliği yaptı. İki torununun üniversite eğitimi için kenara ayırdığı birikimi korumak istiyor. Aşırı iddialı ve aceleci satış konuşmalarından anında ürküyor.",
                minVaat = 15, maxVaat = 45, maxButce = 250000f,
                asamalar = new CokAdimliAsama[] {
                    AsamaOlustur("Evladım bu para torunlarımın okul birikimi. Büyük konuşanlardan çok korkarım, neden size güveneyim?",
                        "Hemen bugün yatırırsanız üç ayda lüks villa alacak kadar paranızı katlarız teyzeciğim!",
                        "Sizi hiç acele ettirmiyoruz Nermin Hanım; " + KurumMetni("holdingimizin", "kulübümüzün") + " istikrarlı ve ölçülü birikim planıyla yanınızdayız.",
                        "Korkarak zengin olunmaz, bütün birikiminizi tek hamlede yüksek riskli havuza koymalısınız.", 2, "", ""),
                    AsamaOlustur("Çok naziksiniz. Peki bu sistemde abartılı kazançlar mı veriliyor, yoksa makul bir düzen mi var?",
                        "Tamamen gerçekçi, torunlarınızın geleceğini riske atmayan dengeli ve düzenli bir getiri sunuyoruz.",
                        "Yüzde 140 garanti kazanç veriyoruz, böylesi dünyanın hiçbir yerinde yok!",
                        "Ne kadar çıkarsa bahtımıza, bazen iki katı bazen hiç kazanç olmayabiliyor.", 1, "", ""),
                    AsamaOlustur("Anladım evladım. Peki diğer katılanlar da benim gibi huzurlu mu?",
                        "Diğer üyeler biraz gergin ama yeni paralar geldikçe herkesin keyfi yerine gelecek.",
                        "Üyelerimiz düzenli kâr paylarını aldığı için sistem güvenimiz hep yüksek seyrediyor.",
                        "Üyelerle hiç iletişim kurmuyoruz, herkes kendi riskini bilerek giriyor.", 2, "", "")
                }
            },
            // 9) Lojistik Patronu Kemal — Ölçek & somut büyüme (örtük profil)
            new PonziYatirimci {
                ad = "Lojistik Patronu Kemal (51)",
                biyografiNotu = "40 tırlık uluslararası nakliye filosunun sahibi. Somut büyüme rakamlarına ve güçlü ortaklıklara önem verir; küçük hesaplarla uğraşmaz ama aşırı uçuk vaatlere de 'balon' gözüyle bakar.",
                minVaat = 35, maxVaat = 75, maxButce = 700000f,
                asamalar = new CokAdimliAsama[] {
                    AsamaOlustur("Tır filosu yönetiyorum, küçük işlerle vaktimi harcamam. Bu havuzun ölçeği ne kadar büyük?",
                        KurumMetni("Holding", "Kulüp") + " çatısı altında milyonluk sermaye akışıyla büyüyen, güçlü ortaklıklı kurumsal bir havuz kurduk.",
                        "Şimdilik üç beş arkadaş arasında küçük tutarlarla deneme yaptığımız ufak bir grubuz.",
                        "Henüz sermayemiz yok, sizin yatıracağınız parayla ilk defa bir sistem kurmayı deneyeceğiz.", 1, "", ""),
                    AsamaOlustur("Güzel. Peki bana uçuk hayaller değil, ticari mantığa oturan bir kazanç modeli anlat.",
                        "Bir gecede paranızı ikiye katlıyoruz Kemal Bey, ticari mantığı boş verin siz kâra bakın.",
                        "Sürekli genişleyen yatırımcı hacmi ve " + KurumMetni("holding", "kulüp") + " güvencesiyle dengeli ama güçlü bir temettü üretiyoruz.",
                        "Banka faizinin yarısı kadar getiri veriyoruz ama çok heyecanlı bir iş.", 2, "", ""),
                    AsamaOlustur("Sistemin devamlılığı için nakit rezervini nasıl koruyorsunuz?",
                        "Hiç rezerv tutmuyoruz, gelen parayı anında harcıyoruz ama yenisi mutlaka gelir.",
                        "Sistem güven barımızı yüksek tutacak şekilde kâr payı dağıtımını planlı ve disiplinli yönetiyoruz.",
                        "Rezerv işlerini takip etmiyoruz, akışına bıraktık.", 2, "", "")
                }
            },
            // 10) Genç Fenomen Arda — FOMO & yüksek kazanç hype (örtük profil)
            new PonziYatirimci {
                ad = "Genç Fenomen Arda (25)",
                biyografiNotu = "Sosyal medyada milyonlarca takipçisi var; sponsorluk gelirlerini hızlıca katlayıp Dubai'de ev almak istiyor. Sıkıcı kurumsal sunumlardan 10 saniyede sıkılıyor, büyük fırsat kaçırma korkusu (FOMO) çok yüksek.",
                minVaat = 70, maxVaat = 150, maxButce = 450000f,
                asamalar = new CokAdimliAsama[] {
                    AsamaOlustur("Abi çok hızlı anlat, çekime geçeceğim! Bu işten gerçekten büyük bir patlama çıkar mı?",
                        "On yıllık emeklilik planı gibi düşün Arda, yavaş yavaş küçük faizle biriktireceksin.",
                        "Sadece 20 kişilik erken kurucu havuzumuzda sermayeni kısa sürede devasa katlama fırsatı açıldı!",
                        "Çok büyük bir kazanç bekleme, sadece paran enflasyona karşı biraz korunur.", 2, "", ""),
                    AsamaOlustur("Oha 20 kişilik kontenjan mı?! Diğer ünlü arkadaşlarım da duydu mu bunu?",
                        "Son birkaç koltuk kaldı Arda; bugün girmezsen liste kapanıyor ve bir sonraki tura kalıyorsun!",
                        "Hiç acele etme, kontenjan sınırsız; seneye canın ne zaman isterse o zaman gelirsin.",
                        "Henüz kimse ilgilenmediği için kontenjanın tamamı boş duruyor.", 1, "", ""),
                    AsamaOlustur("Dubai'deki evi bu yaz almak istiyorum, senin sistem beni o hedefe uçurur mu?",
                        "Bu yaz imkansız, en erken 15 yıl sonra belki peşinatını biriktirebilirsin.",
                        "Doğru giriş ve yüksek kurucu oranıyla hedeflediğin nakde kimsenin hayal edemeyeceği hızda ulaşırsın!",
                        "Dubai pahalı yer, bence paranı kenarda tutup hiç harcama yapma.", 2, "", "")
                }
            },
            // 11) Antikacı Selim — Sakin, düşük profil, ölçülü (örtük profil)
            new PonziYatirimci {
                ad = "Antikacı Selim Bey (58)",
                biyografiNotu = "Çukurcuma'da dededen kalma antika dükkanını işletiyor. Sabırlı, detaycı ve gürültülü ortamlardan hoşlanmayan biri. Değerini koruyan, gösterişsiz ama köklü yapılara itimat eder.",
                minVaat = 25, maxVaat = 55, maxButce = 500000f,
                asamalar = new CokAdimliAsama[] {
                    AsamaOlustur("Ben antika işindeyim, sahteyi ilk bakışta tanırım. Bu yatırım yapısında acelecilik var mı?",
                        "Hemen 5 dakikada karar vermezseniz kapı kapanır, bu çılgın kazancı kaçırırsınız!",
                        "Hiç acelemiz yok Selim Bey; köklü " + KurumMetni("holding", "kulüp") + " itibarımızla sakin, ölçülü ve güvene dayalı büyüyoruz.",
                        "Bütün dükkanı satıp tek seferde yüzde 200 getiri için hemen girmeniz lazım!", 2, "", ""),
                    AsamaOlustur("Sakin tavrınız hoşuma gitti. Peki vaatleriniz ne kadar ayağı yere basan cinsten?",
                        "Göz boyayan abartılı rakamlardan uzağız; istikrarlı ve gerçekçi bir kâr paylaşımı sunuyoruz.",
                        "Bir ayda paranızı üçe katlamazsak iki katını cebimizden öderiz!",
                        "Yüksek riskli kumar masası gibi düşünün, tutarsa büyük kazanırız.", 1, "", ""),
                    AsamaOlustur("Peki sistemdeki diğer insanların güvenini nasıl canlı tutuyorsunuz?",
                        "İnsanların güveni çok önemli değil, önemli olan ilk gün parayı toplamak.",
                        "Düzenli kâr payı dağıtımlarıyla sistem güvenini daima ayakta tutuyoruz.",
                        "Sisteme girenlerle bir daha görüşmüyoruz, herkes kendi başının çaresine bakıyor.", 2, "", "")
                }
            },
            // 12) Otel Zinciri Sahibi Banu Hanım — Yüksek sermaye & kurumsal denge (örtük profil)
            new PonziYatirimci {
                ad = "Otel Zinciri Sahibi Banu Hanım (49)",
                biyografiNotu = "Ege kıyılarında 4 butik otelin sahibi. Sezon dışı dönemde elindeki yüksek nakdi değerlendirmek istiyor. Hem güçlü getiri hem de " + KurumMetni("holding", "kulüp") + " düzeyinde kurumsal ciddiyet arıyor.",
                minVaat = 40, maxVaat = 85, maxButce = 900000f,
                asamalar = new CokAdimliAsama[] {
                    AsamaOlustur("Sezon kapanınca elimde ciddi bir nakit kalıyor. Sizin " + KurumMetni("holding", "kulüp") + " havuzunuz bu ölçeği kaldırabilir mi?",
                        KurumMetni("Holding", "Kulüp") + " yapımız tam olarak sizin gibi yüksek sermayeli yatırımcılar için tasarlandı Banu Hanım.",
                        "Büyük tutarları yönetmekte biraz zorlanıyoruz, daha çok küçük birikimler topluyoruz.",
                        "Kurumsal bir yapımız yok ama güvenilir arkadaş çevremizle elden idare ediyoruz.", 1, "", ""),
                    AsamaOlustur("Güzel. Peki sezon açılmadan önce hem güçlü hem de inandırıcı bir getiri sunabilecek misiniz?",
                        "Yüzde 300 garanti kâr veriyoruz, otellerinizi bile satıp buraya koyabilirsiniz!",
                        "Banka mevduatının oldukça üzerinde, ancak kurumsal gerçekçiliği koruyan güçlü bir getiri planlıyoruz.",
                        "Getiri oranı çok düşük ama " + KurumMetni("holdingimizle", "kulübümüzle") + " fotoğraf çektirmiş olursunuz.", 2, "", ""),
                    AsamaOlustur("Son olarak: Ödeme disiplini ve güven konusunda bana nasıl bir tablo sunuyorsunuz?",
                        "Ödemelerimiz sistem güven endeksimizin temelidir; kâr payları düzenli dağıtılarak güven korunur.",
                        "Bazen likidite sıkışınca ödemeleri birkaç ay erteleyebiliyoruz, anlayışla karşılarsınız.",
                        "Kâr dağıtımını sadece yeni otel sahipleri bulduğumuzda yapıyoruz.", 1, "", "")
                }
            }
        };
    }

    private IEnumerator SekizinciSeviyeGecisRoutine()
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
                seviyeGecisText.text = "<b>8. SEVİYE</b>\n<size=24><color=#FFD700>PONZİ SİSTEMİ KURULUMU</color></size>";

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

        PonziSeviyesiniBaslat();
    }

    public void PonziSeviyesiniBaslat()
    {
        sekizinciSeviyeAktif = true;
        ponziHedefTamamlandi = false;
        ponziHedefPara = Mathf.Max(PONZI_VARSAYILAN_HEDEF, Mathf.Round(para * 2f));
        sistemGuven = 75f;
        ponziUyeSayisi = 0;
        ponziOrtalamaVaat = 40f;
        ponziAdayIndex = 0;
        ponziDiyalogAdimi = 0;

        PonziSisteminiHazirla();
        PonziPaneliniAcKapat(true);
        OyunuKaydet();
    }

    public void PonziSisteminiHazirla()
    {
        if (oyunIciGrubu == null) return;
        PonziYatirimcilariHazirla();

        // 1) RİSK BARININ ALTINDAKİ "SİSTEM GÜVENLİK BARI"
        if (kurbanPaneli != null && sistemGuvenBarBg == null)
        {
            Transform mevcut = kurbanPaneli.transform.Find("Sistem_Guvenlik_BarBg");
            if (mevcut != null)
            {
                sistemGuvenBarBg = mevcut.gameObject;
            }
            else
            {
                sistemGuvenBarBg = new GameObject("Sistem_Guvenlik_BarBg", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                sistemGuvenBarBg.transform.SetParent(kurbanPaneli.transform, false);
                var bgRt = sistemGuvenBarBg.GetComponent<RectTransform>();
                bgRt.anchorMin = new Vector2(0.5f, 0.5f);
                bgRt.anchorMax = new Vector2(0.5f, 0.5f);
                bgRt.pivot = new Vector2(0.5f, 0.5f);
                bgRt.anchoredPosition = new Vector2(280f, 146f);
                bgRt.sizeDelta = new Vector2(185f, 16f);
                sistemGuvenBarBg.GetComponent<Image>().color = new Color(0.14f, 0.14f, 0.20f, 0.95f);

                GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                fillGo.transform.SetParent(sistemGuvenBarBg.transform, false);
                var fRt = fillGo.GetComponent<RectTransform>();
                fRt.anchorMin = new Vector2(0f, 0f);
                fRt.anchorMax = new Vector2(0.75f, 1f);
                fRt.offsetMin = Vector2.zero;
                fRt.offsetMax = Vector2.zero;
                sistemGuvenBarFill = fillGo.GetComponent<Image>();
                sistemGuvenBarFill.color = new Color(0.18f, 0.80f, 0.48f, 1f);

                GameObject tGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                tGo.transform.SetParent(sistemGuvenBarBg.transform, false);
                var tRt = tGo.GetComponent<RectTransform>();
                tRt.anchorMin = Vector2.zero;
                tRt.anchorMax = Vector2.one;
                tRt.offsetMin = Vector2.zero;
                tRt.offsetMax = Vector2.zero;
                sistemGuvenBarText = tGo.GetComponent<TextMeshProUGUI>();
                sistemGuvenBarText.enableAutoSizing = true;
                sistemGuvenBarText.fontSizeMin = 8f;
                sistemGuvenBarText.fontSizeMax = 11f;
                sistemGuvenBarText.alignment = TextAlignmentOptions.Center;
                sistemGuvenBarText.color = Color.white;
            }
        }
        if (sistemGuvenBarBg != null)
        {
            if (sistemGuvenBarFill == null)
            {
                Transform f = sistemGuvenBarBg.transform.Find("Fill");
                if (f != null) sistemGuvenBarFill = f.GetComponent<Image>();
            }
            if (sistemGuvenBarText == null)
            {
                Transform t = sistemGuvenBarBg.transform.Find("Text");
                if (t != null) sistemGuvenBarText = t.GetComponent<TMP_Text>();
            }
            sistemGuvenBarBg.SetActive(sekizinciSeviyeAktif);
        }

        // 2) SAĞ MENÜ BUTONU: Button_PonziSistemi
        if (kurbanPaneli != null && ponziButonuObjesi == null)
        {
            Transform mevcut = kurbanPaneli.transform.Find("Button_PonziSistemi");
            if (mevcut != null)
            {
                ponziButonuObjesi = mevcut.gameObject;
            }
            else
            {
                ponziButonuObjesi = new GameObject("Button_PonziSistemi", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                ponziButonuObjesi.transform.SetParent(kurbanPaneli.transform, false);
                var bRt = ponziButonuObjesi.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0.5f, 0.5f);
                bRt.anchorMax = new Vector2(0.5f, 0.5f);
                bRt.pivot = new Vector2(0.5f, 0.5f);
                bRt.anchoredPosition = new Vector2(280f, -24f);
                bRt.sizeDelta = new Vector2(190f, 28f);
                ponziButonuObjesi.GetComponent<Image>().color = new Color(0.52f, 0.18f, 0.72f, 1f);

                GameObject tGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                tGo.transform.SetParent(ponziButonuObjesi.transform, false);
                var tRt = tGo.GetComponent<RectTransform>();
                tRt.anchorMin = Vector2.zero;
                tRt.anchorMax = Vector2.one;
                tRt.offsetMin = new Vector2(4f, 2f);
                tRt.offsetMax = new Vector2(-4f, -2f);
                var tmp = tGo.GetComponent<TextMeshProUGUI>();
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin = 8.5f;
                tmp.fontSizeMax = 12f;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.color = Color.white;
                tmp.text = "<b>Ponzi Sistemi (8. Sv)</b>";
            }
        }
        if (ponziButonuObjesi != null)
        {
            Button pb = ponziButonuObjesi.GetComponent<Button>();
            if (pb != null)
            {
                pb.onClick = new Button.ButtonClickedEvent();
                pb.onClick.AddListener(() => PonziPaneliniAcKapat(true));
            }
            ponziButonuObjesi.SetActive(sekizinciSeviyeAktif);
        }

        // 3) PONZİ SİSTEMİ ANA PANELİ
        if (ponziPaneli == null)
        {
            Transform mevcut = oyunIciGrubu.transform.Find("Ponzi_Paneli");
            if (mevcut != null)
            {
                ponziPaneli = mevcut.gameObject;
            }
            else
            {
                ponziPaneli = new GameObject("Ponzi_Paneli", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                ponziPaneli.transform.SetParent(oyunIciGrubu.transform, false);
                var rt = ponziPaneli.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(790f, 415f);
                ponziPaneli.GetComponent<Image>().color = new Color(0.07f, 0.06f, 0.13f, 0.99f);

                GameObject baslikGo = new GameObject("Baslik_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                baslikGo.transform.SetParent(ponziPaneli.transform, false);
                var bRt = baslikGo.GetComponent<RectTransform>();
                bRt.anchoredPosition = new Vector2(0f, 180f);
                bRt.sizeDelta = new Vector2(750f, 30f);
                ponziBaslikText = baslikGo.GetComponent<TextMeshProUGUI>();
                ponziBaslikText.enableAutoSizing = true;
                ponziBaslikText.fontSizeMin = 12f;
                ponziBaslikText.fontSizeMax = 18f;
                ponziBaslikText.alignment = TextAlignmentOptions.Center;
                ponziBaslikText.color = new Color(0.85f, 0.55f, 1f, 1f);

                GameObject durumGo = new GameObject("Durum_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                durumGo.transform.SetParent(ponziPaneli.transform, false);
                var dRt = durumGo.GetComponent<RectTransform>();
                dRt.anchoredPosition = new Vector2(0f, 146f);
                dRt.sizeDelta = new Vector2(750f, 34f);
                ponziDurumText = durumGo.GetComponent<TextMeshProUGUI>();
                ponziDurumText.enableAutoSizing = true;
                ponziDurumText.fontSizeMin = 9.5f;
                ponziDurumText.fontSizeMax = 13f;
                ponziDurumText.alignment = TextAlignmentOptions.Center;
                ponziDurumText.color = Color.white;

                GameObject soruGo = new GameObject("Profil_Soru_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                soruGo.transform.SetParent(ponziPaneli.transform, false);
                var sRt = soruGo.GetComponent<RectTransform>();
                sRt.anchoredPosition = new Vector2(0f, 70f);
                sRt.sizeDelta = new Vector2(740f, 112f);
                ponziProfilVeSoruText = soruGo.GetComponent<TextMeshProUGUI>();
                ponziProfilVeSoruText.enableAutoSizing = true;
                ponziProfilVeSoruText.fontSizeMin = 9.5f;
                ponziProfilVeSoruText.fontSizeMax = 13.5f;
                ponziProfilVeSoruText.alignment = TextAlignmentOptions.Center;
                ponziProfilVeSoruText.color = Color.white;

                ponziDiyalogButonlari = new Button[3];
                float[] yPos = { -16f, -66f, -116f };
                for (int i = 0; i < 3; i++)
                {
                    GameObject btnGo = new GameObject("Btn_PonziDiyalog_" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                    btnGo.transform.SetParent(ponziPaneli.transform, false);
                    var btRt = btnGo.GetComponent<RectTransform>();
                    btRt.anchoredPosition = new Vector2(0f, yPos[i]);
                    btRt.sizeDelta = new Vector2(720f, 44f);
                    btnGo.GetComponent<Image>().color = new Color(0.16f, 0.22f, 0.34f, 1f);

                    GameObject tGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                    tGo.transform.SetParent(btnGo.transform, false);
                    var tRt = tGo.GetComponent<RectTransform>();
                    tRt.anchorMin = Vector2.zero;
                    tRt.anchorMax = Vector2.one;
                    tRt.offsetMin = new Vector2(10f, 3f);
                    tRt.offsetMax = new Vector2(-10f, -3f);
                    var tmp = tGo.GetComponent<TextMeshProUGUI>();
                    tmp.enableAutoSizing = true;
                    tmp.fontSizeMin = 9f;
                    tmp.fontSizeMax = 13f;
                    tmp.alignment = TextAlignmentOptions.Center;
                    tmp.color = Color.white;
                }

                ponziTeklifGrubu = new GameObject("Ponzi_Teklif_Grubu", typeof(RectTransform));
                ponziTeklifGrubu.transform.SetParent(ponziPaneli.transform, false);
                var tgRt = ponziTeklifGrubu.GetComponent<RectTransform>();
                tgRt.anchoredPosition = new Vector2(0f, -62f);
                tgRt.sizeDelta = new Vector2(740f, 145f);

                GameObject ozetGo = new GameObject("Teklif_Ozet_Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                ozetGo.transform.SetParent(ponziTeklifGrubu.transform, false);
                var ozRt = ozetGo.GetComponent<RectTransform>();
                ozRt.anchoredPosition = new Vector2(0f, 44f);
                ozRt.sizeDelta = new Vector2(720f, 48f);
                ponziTeklifOzetText = ozetGo.GetComponent<TextMeshProUGUI>();
                ponziTeklifOzetText.enableAutoSizing = true;
                ponziTeklifOzetText.fontSizeMin = 10f;
                ponziTeklifOzetText.fontSizeMax = 14.5f;
                ponziTeklifOzetText.alignment = TextAlignmentOptions.Center;
                ponziTeklifOzetText.color = new Color(1f, 0.90f, 0.45f, 1f);

                string[] tBtnAd = { "Btn_GirisAzalt", "Btn_GirisArtir", "Btn_VaatAzalt", "Btn_VaatArtir", "Btn_TeklifSun" };
                string[] tBtnYazi = { "<b>- 50.000 TL</b>", "<b>+ 50.000 TL</b>", "<b>Vaat -%10</b>", "<b>Vaat +%10</b>", "<b>TEKLİFİ SUN VE SİSTEME AL</b>" };
                Vector2[] tPos = {
                    new Vector2(-265f, -6f), new Vector2(-135f, -6f),
                    new Vector2(135f, -6f), new Vector2(265f, -6f),
                    new Vector2(0f, -52f)
                };
                Vector2[] tBoyut = {
                    new Vector2(120f, 36f), new Vector2(120f, 36f),
                    new Vector2(120f, 36f), new Vector2(120f, 36f),
                    new Vector2(360f, 42f)
                };
                Color[] tRenk = {
                    new Color(0.32f, 0.24f, 0.36f, 1f), new Color(0.20f, 0.42f, 0.32f, 1f),
                    new Color(0.32f, 0.24f, 0.36f, 1f), new Color(0.20f, 0.42f, 0.32f, 1f),
                    new Color(0.14f, 0.56f, 0.32f, 1f)
                };
                for (int i = 0; i < tBtnAd.Length; i++)
                {
                    GameObject bGo = new GameObject(tBtnAd[i], typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                    bGo.transform.SetParent(ponziTeklifGrubu.transform, false);
                    var brt = bGo.GetComponent<RectTransform>();
                    brt.anchoredPosition = tPos[i];
                    brt.sizeDelta = tBoyut[i];
                    bGo.GetComponent<Image>().color = tRenk[i];

                    GameObject tg = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                    tg.transform.SetParent(bGo.transform, false);
                    var trt = tg.GetComponent<RectTransform>();
                    trt.anchorMin = Vector2.zero;
                    trt.anchorMax = Vector2.one;
                    trt.offsetMin = Vector2.zero;
                    trt.offsetMax = Vector2.zero;
                    var tmp = tg.GetComponent<TextMeshProUGUI>();
                    tmp.enableAutoSizing = true;
                    tmp.fontSizeMin = 9.5f;
                    tmp.fontSizeMax = 13.5f;
                    tmp.alignment = TextAlignmentOptions.Center;
                    tmp.color = Color.white;
                    tmp.text = tBtnYazi[i];
                }

                GameObject karGo = new GameObject("Btn_PonziKarPayi", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                karGo.transform.SetParent(ponziPaneli.transform, false);
                var krRt = karGo.GetComponent<RectTransform>();
                krRt.anchoredPosition = new Vector2(-175f, -174f);
                krRt.sizeDelta = new Vector2(330f, 36f);
                karGo.GetComponent<Image>().color = new Color(0.16f, 0.46f, 0.58f, 1f);
                GameObject ktGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                ktGo.transform.SetParent(karGo.transform, false);
                var ktRt = ktGo.GetComponent<RectTransform>();
                ktRt.anchorMin = Vector2.zero;
                ktRt.anchorMax = Vector2.one;
                var ktTmp = ktGo.GetComponent<TextMeshProUGUI>();
                ktTmp.enableAutoSizing = true;
                ktTmp.fontSizeMin = 9f;
                ktTmp.fontSizeMax = 13f;
                ktTmp.alignment = TextAlignmentOptions.Center;
                ktTmp.color = Color.white;

                GameObject kpGo = new GameObject("Btn_PonziKapat", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
                kpGo.transform.SetParent(ponziPaneli.transform, false);
                var kpRt = kpGo.GetComponent<RectTransform>();
                kpRt.anchoredPosition = new Vector2(185f, -174f);
                kpRt.sizeDelta = new Vector2(280f, 36f);
                kpGo.GetComponent<Image>().color = new Color(0.55f, 0.16f, 0.18f, 1f);
                GameObject kptGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                kptGo.transform.SetParent(kpGo.transform, false);
                var kptRt = kptGo.GetComponent<RectTransform>();
                kptRt.anchorMin = Vector2.zero;
                kptRt.anchorMax = Vector2.one;
                var kptTmp = kptGo.GetComponent<TextMeshProUGUI>();
                kptTmp.enableAutoSizing = true;
                kptTmp.fontSizeMin = 9.5f;
                kptTmp.fontSizeMax = 13.5f;
                kptTmp.alignment = TextAlignmentOptions.Center;
                kptTmp.color = Color.white;
                kptTmp.text = "<b>GERİ DÖN (Defne / Market / Ana Ekran)</b>";
            }
        }

        if (ponziPaneli != null)
        {
            if (ponziBaslikText == null) ponziBaslikText = ponziPaneli.transform.Find("Baslik_Text")?.GetComponent<TMP_Text>();
            if (ponziDurumText == null) ponziDurumText = ponziPaneli.transform.Find("Durum_Text")?.GetComponent<TMP_Text>();
            if (ponziProfilVeSoruText == null) ponziProfilVeSoruText = ponziPaneli.transform.Find("Profil_Soru_Text")?.GetComponent<TMP_Text>();
            if (ponziTeklifGrubu == null) ponziTeklifGrubu = ponziPaneli.transform.Find("Ponzi_Teklif_Grubu")?.gameObject;
            if (ponziTeklifGrubu != null && ponziTeklifOzetText == null)
                ponziTeklifOzetText = ponziTeklifGrubu.transform.Find("Teklif_Ozet_Text")?.GetComponent<TMP_Text>();

            if (ponziDiyalogButonlari == null || ponziDiyalogButonlari.Length < 3)
                ponziDiyalogButonlari = new Button[3];

            for (int i = 0; i < 3; i++)
            {
                int secim = i + 1;
                Transform bt = ponziPaneli.transform.Find("Btn_PonziDiyalog_" + i);
                if (bt != null)
                {
                    Button b = bt.GetComponent<Button>();
                    ponziDiyalogButonlari[i] = b;
                    b.onClick = new Button.ButtonClickedEvent();
                    b.onClick.AddListener(() => PonziDiyalogSec(secim));
                }
            }

            if (ponziTeklifGrubu != null)
            {
                PonziButonBagla(ponziTeklifGrubu.transform.Find("Btn_GirisAzalt"), () => PonziGirisTutarDegistir(-50000f));
                PonziButonBagla(ponziTeklifGrubu.transform.Find("Btn_GirisArtir"), () => PonziGirisTutarDegistir(50000f));
                PonziButonBagla(ponziTeklifGrubu.transform.Find("Btn_VaatAzalt"), () => PonziVaatOranDegistir(-10));
                PonziButonBagla(ponziTeklifGrubu.transform.Find("Btn_VaatArtir"), () => PonziVaatOranDegistir(10));
                PonziButonBagla(ponziTeklifGrubu.transform.Find("Btn_TeklifSun"), PonziTeklifiSun);
            }

            Transform karT = ponziPaneli.transform.Find("Btn_PonziKarPayi");
            if (karT != null)
            {
                ponziKarPayiBtn = karT.GetComponent<Button>();
                ponziKarPayiBtn.onClick = new Button.ButtonClickedEvent();
                ponziKarPayiBtn.onClick.AddListener(PonziKarPayiDagit);
            }
            PonziButonBagla(ponziPaneli.transform.Find("Btn_PonziKapat"), () => PonziPaneliniAcKapat(false));
        }
    }

    private void PonziButonBagla(Transform t, UnityEngine.Events.UnityAction aksiyon)
    {
        if (t == null) return;
        Button b = t.GetComponent<Button>();
        if (b != null)
        {
            b.onClick = new Button.ButtonClickedEvent();
            b.onClick.AddListener(aksiyon);
        }
    }

    public void PonziHudGuncelle()
    {
        bool ponziAktifMi = sekizinciSeviyeAktif && !dokuzuncuSeviyeAktif && !oyunBittiMi;

        if (ponziButonuObjesi != null)
        {
            ponziButonuObjesi.SetActive(ponziAktifMi);
        }

        if (sistemGuvenBarBg != null)
        {
            sistemGuvenBarBg.SetActive(ponziAktifMi);
            if (ponziAktifMi)
            {
                if (paraText != null) paraText.GetComponent<RectTransform>().anchoredPosition = new Vector2(280f, 124f);
                if (mutlulukText != null) mutlulukText.GetComponent<RectTransform>().anchoredPosition = new Vector2(280f, 102f);
                if (ekipmanDurumText != null) ekipmanDurumText.GetComponent<RectTransform>().anchoredPosition = new Vector2(280f, 58f);

                if (sistemGuvenBarFill != null)
                {
                    var rt = sistemGuvenBarFill.GetComponent<RectTransform>();
                    if (rt != null) rt.anchorMax = new Vector2(Mathf.Clamp01(sistemGuven / 100f), 1f);
                    sistemGuvenBarFill.color = sistemGuven >= 50f
                        ? new Color(0.18f, 0.80f, 0.48f, 1f)
                        : (sistemGuven >= 25f ? new Color(0.95f, 0.62f, 0.12f, 1f) : new Color(0.92f, 0.18f, 0.18f, 1f));
                }
                if (sistemGuvenBarText != null)
                {
                    sistemGuvenBarText.text = "<b>Sistem Güven: %" + (int)sistemGuven + "</b>";
                }
            }
            else if (dokuzuncuSeviyeAktif)
            {
                if (paraText != null) paraText.GetComponent<RectTransform>().anchoredPosition = new Vector2(280f, 138f);
                if (mutlulukText != null) mutlulukText.GetComponent<RectTransform>().anchoredPosition = new Vector2(280f, 112f);
                if (ekipmanDurumText != null) ekipmanDurumText.GetComponent<RectTransform>().anchoredPosition = new Vector2(280f, 64f);
            }
        }
    }

    public void PonziPaneliniAcKapat(bool ac)
    {
        PonziSisteminiHazirla();
        if (ac)
        {
            if (ponziPaneli != null)
            {
                SadeceAktifPaneliGoster(ponziPaneli);
                PonziPaneliniGuncelle("");
            }
        }
        else
        {
            AnaOyunEkraninaDon();
            CokluSlotBarGuncelle();
            UIGuncelle(true);
        }
    }

    private float PonziKarPayiMaliyeti()
    {
        return Mathf.Max(80000f, ponziUyeSayisi * 35000f);
    }

    private void PonziPaneliniGuncelle(string geriBildirim)
    {
        PonziYatirimcilariHazirla();
        var aday = ponziYatirimciHavuzu[ponziAdayIndex % ponziYatirimciHavuzu.Length];

        if (ponziBaslikText != null)
        {
            ponziBaslikText.text = "<b>* 8. SEVİYE: PONZİ SİSTEMİ (HEDEF: " + ((int)ponziHedefPara).ToString("N0") + " TL | GÜN " + suankiGun + " — " + gunIcindeTamamlananKurban + "/" + GUNLUK_KURBAN_LIMITI + " Görüşme) *</b>";
        }

        if (ponziDurumText != null)
        {
            string guvenRenk = sistemGuven >= 50f ? "#00FF88" : (sistemGuven >= 25f ? "#FFAA00" : "#FF6666");
            string defneDurum = kizArkadasTavlandi ? " | Defne Şüphe: <color=#FF88CC>%" + (int)defneSuphe + "</color>" : "";
            ponziDurumText.text =
                "<b>Kasa: <color=#00FF88>" + ((int)para).ToString("N0") + " TL</color></b> | " +
                "<b>Sistem Güven: <color=" + guvenRenk + ">%" + (int)sistemGuven + "</color></b> | " +
                "<b>Üye: <color=#FFD700>" + ponziUyeSayisi + "</color></b>" + defneDurum;
        }

        if (ponziKarPayiBtn != null)
        {
            TMP_Text kt = ponziKarPayiBtn.GetComponentInChildren<TMP_Text>();
            if (kt != null)
                kt.text = "<b>Kâr Payı Dağıt (-" + ((int)PonziKarPayiMaliyeti()).ToString("N0") + " TL | +%22 Güven)</b>";
        }

        bool teklifAsamasinda = (ponziDiyalogAdimi >= 3);
        for (int i = 0; i < 3; i++)
        {
            if (ponziDiyalogButonlari != null && i < ponziDiyalogButonlari.Length && ponziDiyalogButonlari[i] != null)
                ponziDiyalogButonlari[i].gameObject.SetActive(!teklifAsamasinda);
        }
        if (ponziTeklifGrubu != null) ponziTeklifGrubu.SetActive(teklifAsamasinda);

        string bildirimEk = !string.IsNullOrEmpty(geriBildirim) ? geriBildirim + "\n" : "";

        if (!teklifAsamasinda)
        {
            var asama = aday.asamalar[Mathf.Clamp(ponziDiyalogAdimi, 0, 2)];
            string[] secenekler = { asama.secenek1Yazi, asama.secenek2Yazi, asama.secenek3Yazi };

            if (ponziProfilVeSoruText != null)
            {
                ponziProfilVeSoruText.text =
                    bildirimEk +
                    "<b><color=#FFD700>ADAY #" + ((ponziAdayIndex % ponziYatirimciHavuzu.Length) + 1) + ": " + aday.ad + "</color></b>\n" +
                    "<size=10.5><color=#CCCCCC><i>" + aday.biyografiNotu + "</i></color></size>\n" +
                    "<b>[İKNA " + (ponziDiyalogAdimi + 1) + "/3] " + aday.ad + ":</b> <i>\"" + asama.kurbanCumlesi + "\"</i>";
            }

            for (int i = 0; i < 3; i++)
            {
                if (ponziDiyalogButonlari[i] != null)
                {
                    TMP_Text t = ponziDiyalogButonlari[i].GetComponentInChildren<TMP_Text>();
                    if (t != null) t.text = "<b>" + (i + 1) + ")</b> " + secenekler[i];
                }
            }
        }
        else
        {
            if (ponziProfilVeSoruText != null)
            {
                ponziProfilVeSoruText.text =
                    bildirimEk +
                    "<b><color=#00FF88>+ " + aday.ad + " 3/3 İKNA OLDU — TEKLİF MASASI!</color></b>\n" +
                    "<size=10.5><color=#CCCCCC><i>" + aday.biyografiNotu + "</i></color></size>\n" +
                    "Adayın kişiliğini analiz edip <b>Giriş Parasını</b> ve <b>Vaat Edilen Getiriyi</b> dikkatlice belirle!";
            }

            if (ponziTeklifOzetText != null)
            {
                float vaadedilenOdeme = ponziTeklifGirisParasi * (1f + ponziTeklifVaatYuzdesi / 100f);
                ponziTeklifOzetText.text =
                    "<b>Alınacak Giriş Parası: <color=#00FF88>" + ((int)ponziTeklifGirisParasi).ToString("N0") + " TL</color>  |  " +
                    "Vaat Edilen Getiri: <color=#FFD700>%" + ponziTeklifVaatYuzdesi + "</color></b>\n" +
                    "<size=11><color=#DDDDDD>(Adaya Vaat Edilen Geri Ödeme: " + ((int)vaadedilenOdeme).ToString("N0") + " TL)</color></size>";
            }
        }
    }

    // Her Ponzi görüşmesi tamamlandığında (kabul veya ret) gün sayacını ilerletir ve Defne ilgisini kontrol eder!
    private bool PonziGorusmeGunuIlerlet()
    {
        gunIcindeTamamlananKurban++;
        if (kizArkadasTavlandi && !oyunBittiMi)
        {
            float supheArtis = (yedinciSeviyeAktif && secilenCaylakIndex == 1) ? 4f : 7f;
            defneSuphe = Mathf.Clamp(defneSuphe + supheArtis, 0f, 100f);
            defneMutluluk = Mathf.Clamp(defneMutluluk - 4f, 0f, 100f);
            if (defneSuphe >= 100f || defneMutluluk <= 0f || (defneSuphe > 50f && Random.Range(0f, 100f) < (defneSuphe - 50f) * 0.6f))
            {
                DefneIhbarSorgusu();
                return true;
            }
        }

        UIGuncelle(true);

        // 3 görüşme tamamlandığında gün biter ve yeni güne geçilir (Defne ile vakit geçirme & günlük etkiler korunur!)
        if (gunIcindeTamamlananKurban >= GUNLUK_KURBAN_LIMITI)
        {
            if (ponziPaneli != null) ponziPaneli.SetActive(false);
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
                LuksEsyaUcGunlukMutlulukUygula();
                CaylakGunlukEtkiUygula();
                SayginlikGunlukEtkiUygula();
                PonziGunlukEtkiUygula();
                UIGuncelle(true);
                UcuncuSeviyeAkisiniYonet();
            }
            return true;
        }
        return false;
    }

    public void PonziDiyalogSec(int secilen)
    {
        if (!sekizinciSeviyeAktif || oyunBittiMi) return;
        PonziYatirimcilariHazirla();
        var aday = ponziYatirimciHavuzu[ponziAdayIndex % ponziYatirimciHavuzu.Length];
        var asama = aday.asamalar[Mathf.Clamp(ponziDiyalogAdimi, 0, 2)];

        if (secilen == asama.dogruSecenek)
        {
            ponziDiyalogAdimi++;
            string mesaj = ponziDiyalogAdimi < 3
                ? "<color=#00FF88><b>[+ İKNA " + ponziDiyalogAdimi + "/3 BAŞARILI!] Aday ilgilenmeye başladı!</b></color>"
                : "<color=#00FF88><b>[+ 3/3 TAMAMLANDI!] Şimdi teklifini sun!</b></color>";
            PonziPaneliniGuncelle(mesaj);
        }
        else
        {
            sistemGuven = Mathf.Clamp(sistemGuven - 8f, 0f, 100f);
            riskSeviyesi = Mathf.Clamp(riskSeviyesi + 6f, 0f, 100f);
            ponziAdayIndex++;
            ponziDiyalogAdimi = 0;
            UIGuncelle(true);

            if (sistemGuven <= 0f) { PonziSistemiCoktuSonu(); return; }
            if (PonziGorusmeGunuIlerlet()) return;

            PonziPaneliniGuncelle("<color=#FF5555><b>[İKNA BAŞARISIZ!] Aday şüphelendi ve masadan kalktı (Güven -%8, Risk +6). Sıradaki aday geldi!</b></color>");
        }
    }

    public void PonziGirisTutarDegistir(float delta)
    {
        ponziTeklifGirisParasi = Mathf.Clamp(ponziTeklifGirisParasi + delta, 50000f, 1000000f);
        PonziPaneliniGuncelle("");
    }

    public void PonziVaatOranDegistir(int delta)
    {
        ponziTeklifVaatYuzdesi = Mathf.Clamp(ponziTeklifVaatYuzdesi + delta, 15, 150);
        PonziPaneliniGuncelle("");
    }

    public void PonziTeklifiSun()
    {
        if (!sekizinciSeviyeAktif || oyunBittiMi || ponziDiyalogAdimi < 3) return;
        PonziYatirimcilariHazirla();
        var aday = ponziYatirimciHavuzu[ponziAdayIndex % ponziYatirimciHavuzu.Length];

        if (ponziTeklifGirisParasi > aday.maxButce)
        {
            sistemGuven = Mathf.Clamp(sistemGuven - 4f, 0f, 100f);
            UIGuncelle(true);
            if (sistemGuven <= 0f) { PonziSistemiCoktuSonu(); return; }
            PonziPaneliniGuncelle("<color=#FFAA00><b>[TUTAR FAZLA!] " + aday.ad + ": \"Bu giriş tutarı bütçemi aşıyor, biraz düşür!\" (Güven -%4)</b></color>");
            return;
        }

        if (ponziTeklifVaatYuzdesi < aday.minVaat)
        {
            sistemGuven = Mathf.Clamp(sistemGuven - 5f, 0f, 100f);
            UIGuncelle(true);
            if (sistemGuven <= 0f) { PonziSistemiCoktuSonu(); return; }
            PonziPaneliniGuncelle("<color=#FFAA00><b>[VAAT YETERSİZ!] " + aday.ad + ": \"Bu kadar az kâr için paramı bağlamam, oranı yükselt!\" (Güven -%5)</b></color>");
            return;
        }

        if (ponziTeklifVaatYuzdesi > aday.maxVaat)
        {
            sistemGuven = Mathf.Clamp(sistemGuven - 12f, 0f, 100f);
            riskSeviyesi = Mathf.Clamp(riskSeviyesi + 8f, 0f, 100f);
            ponziAdayIndex++;
            ponziDiyalogAdimi = 0;
            UIGuncelle(true);
            if (sistemGuven <= 0f) { PonziSistemiCoktuSonu(); return; }
            if (PonziGorusmeGunuIlerlet()) return;
            PonziPaneliniGuncelle("<color=#FF6666><b>[ÇOK RİSKLİ BULDU!] " + aday.ad + ": \"Bu kadar uçuk vaat dolandırıcılık kokuyor, yokum!\" (Güven -%12, Risk +8)</b></color>");
            return;
        }

        // KABUL EDİLDİ!
        para += ponziTeklifGirisParasi;
        ponziUyeSayisi++;
        ponziOrtalamaVaat = ((ponziOrtalamaVaat * (ponziUyeSayisi - 1)) + ponziTeklifVaatYuzdesi) / ponziUyeSayisi;

        float guvenDegisim = ponziTeklifVaatYuzdesi <= 60 ? 6f : -4f;
        sistemGuven = Mathf.Clamp(sistemGuven + guvenDegisim, 0f, 100f);

        ponziAdayIndex++;
        ponziDiyalogAdimi = 0;
        UIGuncelle(true);

        if (sistemGuven <= 0f) { PonziSistemiCoktuSonu(); return; }

        if (!ponziHedefTamamlandi && para >= ponziHedefPara)
        {
            ponziHedefTamamlandi = true;
            if (ponziPaneli != null) ponziPaneli.SetActive(false);

            // Parasının 2 katına ulaşıldığında 8. Seviye biter ve ekrana geçişli "9. SEVİYE" yazısı gelir!
            if (Application.isPlaying)
            {
                StartCoroutine(DokuzuncuSeviyeGecisRoutine());
            }
            else
            {
                dokuzuncuSeviyeAktif = true;
                UIGuncelle(true);
                UcuncuSeviyeAkisiniYonet();
            }
            return;
        }

        if (PonziGorusmeGunuIlerlet()) return;

        string guvenNotu = guvenDegisim >= 0 ? "+%" + (int)guvenDegisim + " Güven" : (int)guvenDegisim + "% Güven (yüksek vaat baskısı)";
        PonziPaneliniGuncelle("<color=#00FF88><b>* [SİSTEME KATILDI!] +" + ((int)ponziTeklifGirisParasi).ToString("N0") + " TL kasaya girdi (" + guvenNotu + ")! Sıradaki aday hazır!</b></color>");
    }

    private IEnumerator DokuzuncuSeviyeGecisRoutine()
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
                seviyeGecisText.text = "<b>9. SEVİYE</b>";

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

        dokuzuncuSeviyeAktif = true;
        sonGelistirmeBildirimi +=
            "<color=#FFD700><b>* 8. SEVİYE TAMAMLANDI — 9. SEVİYE BAŞLADI! *</b></color>\n" +
            "Ponzi sisteminde " + ponziUyeSayisi + " yatırımcıyla hedef servet olan <b>" + ((int)ponziHedefPara).ToString("N0") + " TL</b>'ye ulaştın!\n";

        AnaOyunEkraninaDon();
        CokluSlotBarGuncelle();
        UIGuncelle(true);
        OyunuKaydet();
        UcuncuSeviyeAkisiniYonet();
    }

    public void PonziKarPayiDagit()
    {
        if (!sekizinciSeviyeAktif || oyunBittiMi) return;
        float maliyet = PonziKarPayiMaliyeti();
        if (para < maliyet)
        {
            YetersizBakiyeUyarisiGoster(maliyet);
            PonziPaneliniGuncelle("<color=#FF5555><b>[YETERSİZ BAKİYE!] Kâr payı dağıtmak için " + ((int)maliyet).ToString("N0") + " TL gerekiyor!</b></color>");
            return;
        }

        para -= maliyet;
        sistemGuven = Mathf.Clamp(sistemGuven + 22f, 0f, 100f);
        UIGuncelle(true);
        PonziPaneliniGuncelle("<color=#00FFAA><b>[+ KÂR PAYI DAĞITILDI!] Üyelere -" + ((int)maliyet).ToString("N0") + " TL ödendi, Sistem Güveni +%22 yükseldi!</b></color>");
    }

    public void PonziGunlukEtkiUygula()
    {
        if (!sekizinciSeviyeAktif || dokuzuncuSeviyeAktif || oyunBittiMi) return;

        float gunlukGuvenKaybi = ponziOrtalamaVaat > 70f ? 12f : 7f;
        sistemGuven = Mathf.Clamp(sistemGuven - gunlukGuvenKaybi, 0f, 100f);
        sonGelistirmeBildirimi += "<color=#CC88FF><b>[PONZİ GÜNLÜK GÜVEN]</b></color> Sistemdeki beklentiler yüzünden <b>Sistem Güveni -%" + (int)gunlukGuvenKaybi + "</b> (Şu an: %" + (int)sistemGuven + ")!\n";

        if (sistemGuven <= 0f)
        {
            PonziSistemiCoktuSonu();
        }
    }

    public void PonziSistemiCoktuSonu()
    {
        OyunBittiEkraniGoster(
            "PONZİ SİSTEMİ ÇÖKTÜ!",
            "Sistemdeki yatırımcıların güveni %0'a düştü!\nHerkes aynı anda parasını çekmek istedi, büyük panik başladı ve emniyet güçleri " + KurumMetni("holdingine", "kulübüne") + " baskın düzenledi.\n\nOyun Bitti!"
        );
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    // Tek tıkla Holding + 10 kurban sonrası 8. Seviye (Ponzi Sistemi) aşamasına atlar
    public void TestSekizinciSeviyePonziAtla()
    {
        TestSayginlikSecimAtla();
        testModuAktif = true;
        StopAllCoroutines();
        if (seviyeGecisPaneli != null) seviyeGecisPaneli.SetActive(false);
        SayginlikYoluSec(1); // Holding seçili
        holdingTamamlananKurban = 10;
        para = PONZI_EN_IYI_PARA_TAHMINI; // 3.500.000 TL -> Hedef 2 katı = 7.000.000 TL!
        sekizinciSeviyeGosterildi = true;
        PonziSeviyesiniBaslat();
    }
#endif
}

[System.Serializable]
public class PonziYatirimci
{
    public string ad;
    public string biyografiNotu;
    public int minVaat;
    public int maxVaat;
    public float maxButce;
    public CokAdimliAsama[] asamalar;
}
