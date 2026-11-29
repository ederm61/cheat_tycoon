CHEAT TYCOON - PORTRE DOSYALARI (Assets/Resources/Portreler/)
==============================================================

Bu klasöre koyulan PNG dosyaları Unity tarafından Standalone build'e
otomatik olarak dahil edilir (Resources.Load<Sprite>("Portreler/<ad>")).
Dosya eksikse oyun hata vermez, otomatik olarak prosedürel silüete düşer.

BEKLENEN DOSYA ADLARI (14 adet, 512x512 PNG):
---------------------------------------------
- erkek_genc_01.png      (Erkek, < 35 yaş - varyasyon 1)
- erkek_genc_02.png      (Erkek, < 35 yaş - varyasyon 2)
- erkek_orta_01.png      (Erkek, 35-54 yaş - varyasyon 1)
- erkek_orta_02.png      (Erkek, 35-54 yaş - varyasyon 2)
- erkek_yasli_01.png     (Erkek, 55+ yaş - varyasyon 1)
- erkek_yasli_02.png     (Erkek, 55+ yaş - varyasyon 2)
- kadin_genc_01.png      (Kadın, < 35 yaş - varyasyon 1)
- kadin_genc_02.png      (Kadın, < 35 yaş - varyasyon 2)
- kadin_orta_01.png      (Kadın, 35-54 yaş - varyasyon 1)
- kadin_orta_02.png      (Kadın, 35-54 yaş - varyasyon 2)
- kadin_yasli_01.png     (Kadın, 55+ yaş - varyasyon 1)
- kadin_yasli_02.png     (Kadın, 55+ yaş - varyasyon 2)
- ozel_defne.png         (Defne Karahan)
- ozel_servet.png        (Holding Patronu Servet Bey)

UNITY IMPORT AYARLARI (PNG'leri ekledikten sonra):
--------------------------------------------------
1. Unity Editor'de Assets/Resources/Portreler/ altındaki tüm PNG'leri seçin.
2. Inspector'da şu ayarları uygulayıp "Apply" butonuna basın:
   - Texture Type  : Sprite (2D and UI)
   - Sprite Mode   : Single
   - Filter Mode   : Bilinear
   - Compression   : None
   - Max Size      : 512
3. Görsel önerisi: Gri tonlamalı (grayscale) ve yüksek kontrastlı PNG'ler,
   Image.color = Tema.AnaYazi (#33FF66) monokrom tint ile en net CRT
   terminal görünümünü verir.
