# Flappy Bird (Windows Forms)

> Nesne Tabanlı Programlama (YMH 219) — Ek Uygulama Ödevi

Windows Forms üzerinde `Timer` ile oyun döngüsü, klavye olayları ile kontrol ve dikdörtgen tabanlı çarpışma kontrolü kullanılarak geliştirilmiş Flappy Bird benzeri bir oyundur. Oyunun durumu (kuş, engeller, skor, hız, seviye) nesne tabanlı sınıflarla yönetilir; form yalnızca çizim ve kullanıcı girişinden sorumludur.

## Kullanılan Teknolojiler

- C# / .NET 8 (net8.0-windows)
- Windows Forms, GDI+ (`Graphics`) ile çizim
- `System.Windows.Forms.Timer` (oyun döngüsü)
- `KeyDown` ve `PreviewKeyDown` olayları
- Harici NuGet paketi kullanılmamıştır

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/EnesUrek/YMH219-FlappyBird.git`
2. `FlappyBird.sln` dosyasını Visual Studio 2022 (veya üstü) ile açın. **.NET 8 SDK** ve *.NET masaüstü geliştirme* iş yükü gereklidir.
3. NuGet paketleri ilk derlemede otomatik geri yüklenir (Restore).
4. `F5` ile çalıştırın. Komut satırından: `dotnet run --project FlappyBird`

## Temel Özellikler

- **Boşluk / ↑ / W**: kuş yukarı zıplar, yer çekimi ile aşağı iner
- 3 engel sağdan sola hareket eder; ekrandan çıkan engel rastgele yükseklikte yeniden konumlandırılır
- Engele veya zemine çarpınca oyun durur ve **GAME OVER** ekranı gösterilir
- Her geçilen engel için skor +1
- **Yeni Oyun** butonu veya **Enter / R** ile yeniden başlatma
- Her 5 puanda seviye ve hız artar
- En yüksek skor `highscore.txt` dosyasında saklanır
- Çift tamponlu (DoubleBuffered) çizim ile titreşimsiz görüntü

## Proje Yapısı (Sınıflar)

| Dosya / Sınıf | Görevi |
|---|---|
| `Game.cs` | Oyun durumu (`GameState`), skor, seviye, hız, çarpışma ve oyun döngüsü |
| `Bird.cs` | Kuşun konumu, hızı, yer çekimi ve zıplama |
| `Pipe.cs` | Üst/alt boru çifti, hareket ve çarpışma dikdörtgenleri |
| `HighScoreStore.cs` | En yüksek skoru dosyaya yazma/okuma |
| `GameCanvas.cs` | Çift tamponlu çizim paneli ve odak almayan buton |
| `MainForm.cs` | Timer, klavye olayları ve çizim |

## Ekran Görüntüleri

![Oyun sırasında](screenshots/ekran1.png)

*Oyun sırasında*

![Game Over ekranı](screenshots/ekran2.png)

*Game Over ekranı*

## Bilinen Sınırlamalar / Geliştirme Notları

- Grafikler basit şekillerle çizilmiştir (resim dosyası kullanılmamıştır).
- Ses efekti eklenmemiştir.
- Oyun hızı Timer aralığına (20 ms) bağlıdır; çok yavaş bilgisayarlarda oyun yavaşlayabilir.

## Öğrenci

**Mahmut Enes Ürek** — Öğrenci No: **250541050**
