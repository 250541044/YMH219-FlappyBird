# YMH219-FlappyBird — Arı Kaçışı 🐝

**Nesne Tabanlı Programlama (YMH 219) — Ek Uygulama Ödevi 1: Flappy Bird Benzeri Masaüstü Oyunu**

*Arı Kaçışı*, Windows Forms ile geliştirilmiş, Flappy Bird türünde bir masaüstü oyunudur. Oyuncu bir arıyı klavye ile
kanat çırparak yükseltir; arı yer çekimi etkisiyle aşağı düşer. Sağdan sola kayan kristal sütunların arasındaki
boşluklardan geçtikçe skor artar; bir sütuna veya zemine çarpınca oyun biter.

Oyunun bütün görselleri (arı, sütunlar, gökyüzü, zemin) harici resim dosyası kullanılmadan **GDI+ ile kodla çizilir**.
Ses efektleri de çalışma anında bellekte WAV olarak üretilir.

---

## Ekran Görüntüleri

| Başlangıç ekranı | Oyun sırasında | Game Over |
|:---:|:---:|:---:|
| ![Başlangıç](docs/screenshots/01-baslangic.png) | ![Oyun](docs/screenshots/02-oyun.png) | ![Game Over](docs/screenshots/03-game-over.png) |

---

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# 12 / .NET 8 (`net8.0-windows`) | Uygulama dili ve çalışma ortamı |
| Windows Forms | Pencere, butonlar, etiketler, `Timer` ve klavye olayları |
| System.Drawing (GDI+) | Tüm oyun grafiklerinin çizimi |
| System.Media.SoundPlayer | Ses efektleri |
| NuGet paketi | **Yok** — yalnızca .NET'in kendi kütüphaneleri kullanıldı |

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 8 SDK](https://dotnet.microsoft.com/download) veya daha yenisi
(Visual Studio 2022 17.8+ ya da Visual Studio 2026).

**Visual Studio ile:**
1. Depoyu klonlayın: `git clone https://github.com/250541044/YMH219-FlappyBird.git`
2. `YMH219-FlappyBird.sln` dosyasını Visual Studio ile açın.
3. `F5` ile derleyip çalıştırın.

**Komut satırı ile:**
```bash
git clone https://github.com/250541044/YMH219-FlappyBird.git
cd YMH219-FlappyBird
dotnet run --project BeeEscape
```

> Proje .NET 8'i hedefler; `RollForward=Major` ayarı sayesinde bilgisayarda yalnızca daha yeni bir .NET
> (ör. .NET 10) kuruluysa onunla da çalışır.

## Kontroller

| Tuş | İşlev |
|---|---|
| `Space` / `↑` / `W` / sol tık | Kanat çırp (oyun hazırdaysa başlatır) |
| `P` / `Esc` | Duraklat / devam et |
| `Enter` / `R` | Yeni oyun |
| `M` | Sesi aç / kapat |
| `D` | Demo modu (oyun kendi kendine oynar) |

## Uygulamanın Temel Özellikleri

**Asgari gereksinimler**
- ✅ Arı klavye ile yukarı hareket eder, yer çekimi etkisiyle aşağı iner (`Bee.Flap()`, `Bee.Update()`).
- ✅ Aynı anda **3 engel çifti** sağdan sola hareket eder; ekran dışına çıkan engel yeni nesne
  oluşturulmadan en sağa **yeniden konumlandırılır** (`GameEngine.RecycleOffScreenPillars()`).
- ✅ Engel veya zemine çarpınca oyun durur ve **Game Over** paneli gösterilir.
- ✅ Her engel başarıyla geçildiğinde skor 1 artar (`PillarPair.TryMarkPassed()`).
- ✅ **Yeni Oyun** butonu ve `Enter` tuşu ile yeniden başlatma.
- ✅ Hız, skor, seviye ve oyun durumu `GameEngine` sınıfının özellikleri (`Speed`, `Score`, `Level`, `State`)
  ile yönetilir; arayüz yalnızca olayları (`ScoreChanged`, `LevelChanged`, `StateChanged`) dinler.

**İsteğe bağlı geliştirmeler**
- ⭐ **En yüksek skor dosyada saklanır** — her zorluk seviyesi için ayrı rekor
  (`%LOCALAPPDATA%\YMH219\BeeEscape\highscores.txt`).
- ⭐ **Seviye ilerledikçe hız artar** — her 5 puanda bir seviye atlanır, hız zorluğa göre artar.
- ⭐ **Zorluk seviyeleri** — Kolay / Normal / Zor (hız ve boşluk yüksekliği değişir).
- ⭐ **Ses efektleri** — kanat çırpma, puan ve çarpma sesleri.
- ⭐ Ek olarak: duraklatma, pencere odağı kaybedilince otomatik duraklama, demo modu, parallax arka plan.

## Proje Yapısı ve Sınıf Tasarımı

```
YMH219-FlappyBird/
├── YMH219-FlappyBird.sln
├── BeeEscape/
│   ├── Program.cs                  # Giriş noktası
│   ├── MainForm.cs / .Designer.cs  # Ana pencere: olaylar, Timer, HUD
│   ├── Controls/
│   │   └── GameCanvas.cs           # Titreşimsiz çizim yüzeyi (double buffering)
│   ├── Game/
│   │   ├── GameObject.cs           # Soyut taban sınıf (konum, boyut, Update, Draw)
│   │   ├── Bee.cs                  # Oyuncu (GameObject'ten türer)
│   │   ├── PillarPair.cs           # Engel çifti (GameObject'ten türer)
│   │   ├── Background.cs           # Gökyüzü, tepeler, kayan zemin
│   │   ├── GameEngine.cs           # Oyun kuralları, skor, seviye, çarpışma
│   │   ├── GameRenderer.cs         # Çizim ve bilgi panelleri
│   │   ├── GameState.cs            # Ready / Running / Paused / GameOver
│   │   ├── Difficulty.cs           # Zorluk seviyeleri ve ayarları (record)
│   │   └── AutoPilot.cs            # Demo modu yapay zekâsı
│   └── Services/
│       ├── HighScoreRepository.cs  # Rekorların dosyaya okunması/yazılması
│       └── SoundEffects.cs         # Ses efektleri
└── docs/screenshots/               # README ekran görüntüleri
```

```mermaid
classDiagram
    class GameObject {
        <<abstract>>
        +float X
        +float Y
        +RectangleF Bounds
        +Update(dt)*
        +Draw(g)*
    }
    GameObject <|-- Bee
    GameObject <|-- PillarPair
    GameEngine o-- Bee
    GameEngine o-- PillarPair
    GameEngine o-- Background
    MainForm --> GameEngine
    MainForm --> GameRenderer
    MainForm --> HighScoreRepository
    MainForm --> SoundEffects
    MainForm --> AutoPilot
```

**Kullanılan OOP kavramları:** kalıtım (`Bee`, `PillarPair` → `GameObject`), soyut sınıf ve soyut metotlar,
kapsülleme (`private set` özellikler), olaylar (`event EventHandler`), `enum`, `record`, `IDisposable`.

**Oyun döngüsü:** `Timer` (15 ms) her tetiklendiğinde `Stopwatch` ile geçen süre (`deltaTime`) hesaplanır,
`GameEngine.Update(deltaTime)` çağrılır ve `GameCanvas.Invalidate()` ile ekran yeniden çizilir. Hareketler
saniye bazlı hesaplandığı için oyun hızı bilgisayarın hızından bağımsızdır.

**Çarpışma kontrolü:** Arının biraz küçültülmüş `HitBox` dikdörtgeni, her engelin üst ve alt dikdörtgeniyle
`RectangleF.IntersectsWith` kullanılarak karşılaştırılır.

## Bilinen Sınırlamalar / Geliştirme Notları

- Çarpışma kontrolü dikdörtgen tabanlıdır; arının oval kenarları için piksel hassasiyetinde değildir
  (oyunu daha affedici yapmak için hitbox bilinçli olarak küçük tutuldu).
- `SoundPlayer` aynı anda tek ses çalabildiği için art arda gelen sesler birbirini kesebilir.
- Pencere boyutu sabittir (480×640 oyun alanı).
- Yalnızca Windows'ta çalışır (Windows Forms).

## Öğrenci Bilgileri

| | |
|---|---|
| **Ad Soyad** | Eren Bilge Kocak |
| **Öğrenci No** | 250541044 |
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
