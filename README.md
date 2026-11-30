# YMH219-KeyEventLogger

Nesne Tabanlı Programlama (YMH 219) dersi için hazırlanmış **eğitsel** bir klavye olay kaydedicisidir. Uygulama yalnızca **kendi penceresi aktifken** basılan tuşları ve zamanlarını gösterir; isteğe bağlı olarak yerel bir `.txt` dosyasına kaydeder.

> Bu proje gerçek bir sistem keylogger'ı değildir. Global klavye hook'u, gizli/arka plan çalışma, otomatik başlatma, parola yakalama veya ağ üzerinden veri gönderme **yoktur**.

## Kullanılan Teknolojiler
- C# / .NET 8
- Windows Forms
- Harici NuGet paketi kullanılmamıştır

## Kurulum ve Çalıştırma
1. Windows'ta Visual Studio 2022'yi (".NET desktop development" iş yüküyle) kurun.
2. Depoyu klonlayın:
   ```
   git clone https://github.com/sevvalduran0/YMH219-KeyEventLogger.git
   ```
3. `YMH219-KeyEventLogger.csproj` dosyasını Visual Studio ile açın ve **F5** ile çalıştırın.

## Temel Özellikler
- Pencere aktifken basılan tuşun adı ve zamanı (milisaniye hassasiyetli) listede gösterilir
- **Başlat / Durdur** ile kayıt kontrolü; üstte renkli **KAYIT: AÇIK / KAPALI** göstergesi
- **Temizle** ile ekrandaki kayıtları silme
- **Kaydet (.txt)** ile kayıtları UTF-8 metin dosyasına yazma
- Toplam kayıt sayısı gösterimi
- Dosya yazma hatalarında uygulama kapanmadan kullanıcıya bilgi verilir

## Sınıf Yapısı
| Sınıf | Görevi |
|-------|--------|
| `KeyLogEntry` | Tek bir tuş kaydı (tuş adı + zaman) |
| `KeyLogger` | Kayıt durumu, kayıt listesi, dosyaya yazma; arayüzden bağımsız |
| `MainForm` | Arayüz ve klavye olayı (`KeyDown`); `KeyLogger` olaylarına abone olur |

## Ekran Görüntüleri
<!-- Windows'ta alınan en az 2 görüntüyü screenshots/ klasörüne koyup aşağıya ekleyin -->
<img width="646" height="516" alt="keyeventlogger2" src="https://github.com/user-attachments/assets/1a1ed113-ff36-47d4-86fa-4076fb47e496" />
<img width="640" height="511" alt="keyeventlogger" src="https://github.com/user-attachments/assets/82af4c5c-b1c1-4414-9968-f15826cae673" />


## Bilinen Sınırlamalar
- Yalnızca pencere odaktayken çalışır (bilinçli tasarım).
- `Tab` gibi bazı gezinme tuşları Windows Forms tarafından işlendiği için listeye düşmeyebilir.
- Tuşa basılı tutulduğunda işletim sisteminin tekrar eden olayları da kaydedilir.

## Öğrenci Bilgileri
- Ad Soyad: **Şevval Duran**
- Öğrenci No: **240541088**
