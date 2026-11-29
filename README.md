# Not Defteri Uygulaması

**Nesne Tabanlı Programlama (YMH 219): Ek Uygulama Ödevi**

C# ve Windows Forms ile yazılmış bir not defteri. Her not bir başlık ve içerikten oluşur. Notlar eklenebilir, listelenebilir, düzenlenebilir ve silinebilir. Bütün notlar **JSON** biçiminde bir dosyaya kaydedilir ve uygulama açılırken bu dosyadan otomatik olarak geri yüklenir. Bir not tek başına `.txt` dosyası olarak dışa aktarılabilir.

| Öğrenci | Bilgi |
|---|---|
| Adı Soyadı | Berkay Tatar |
| Öğrenci No | 250541024 |

## Ekran Görüntüleri

**Ana ekran:** solda notların listesi (başlık, kategori, düzenleme tarihi ve içerikten kısa bir özet), sağda seçili notun düzenleyicisi. Notun oluşturma ve son düzenleme tarihleri ayrı ayrı gösterilir. İçerik kalın yazı, madde işareti ve renk ile biçimlendirilebilir. Sağ üstteki gösterge, değişikliklerin dosyaya kaydedilip kaydedilmediğini belirtir.

![Ana ekran](docs/screenshots/01-ana-ekran.png)

**Arama:** arama kutusuna yazılan metin başlıklarda ve içeriklerde aranır. Türkçe büyük/küçük harf farkı gözetilmez (`süt` aranınca "Süt, ekmek..." bulunur). Alt satırda kaç notun gösterildiği yazar ("1 / 3 not gösteriliyor"). Kategori kutusundan da süzme yapılabilir.

![Arama](docs/screenshots/02-arama.png)

**Hata yönetimi (bozuk dosya):** not dosyası elle bozulduğunda uygulama çökmez. Hatanın nedeni ve satır numarası gösterilir. Bozuk dosya silinmez, `notlar.bozuk-<tarih>.json` adıyla kenara alınır. Kullanıcı son yedekten (`.bak`) geri yüklemeyi, boş bir defterle başlamayı ya da dosyaya hiç dokunmamayı seçebilir.

![Bozuk dosya](docs/screenshots/03-bozuk-dosya.png)

## Kullanılan Teknolojiler

| Teknoloji | Kullanım yeri |
|---|---|
| C#, .NET 10 | Dil ve çalışma ortamı |
| Windows Forms | Kullanıcı arayüzü (`ListBox`, `RichTextBox`, `MenuStrip`, `ToolStrip`, `StatusStrip`) |
| System.Text.Json | Notların JSON olarak serileştirilmesi ve geri okunması |
| System.IO | Dosyaya yazma, yedekleme (`File.Replace`) ve `.txt` dışa aktarma |

Harici bir NuGet paketi kullanılmadı. Gereken her şey .NET'in kendi kütüphanelerinde var.

## Kurulum ve Çalıştırma

Gereksinimler: Windows 10/11 ve [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
git clone https://github.com/250541024/YMH219-NotepadApp.git
cd YMH219-NotepadApp
dotnet run --project NotepadApp
```

Visual Studio ile çalıştırmak için `NotepadApp.sln` dosyasını açıp **F5** tuşuna basmak yeterlidir.

Notlar şu dosyada saklanır:

```
%LOCALAPPDATA%\YMH219-NotepadApp\notlar.json
```

Dosya ilk kayıtta oluşturulur. **Dosya → Klasörü Aç** menüsü bu klasörü Dosya Gezgini'nde açar.

## Temel Özellikler

### Zorunlu isterler

- **Not ekleme, listeleme, düzenleme, silme:** *Yeni Not* (Ctrl+N) boş bir not açar. *Kaydet* (Ctrl+S) notu ekler ya da günceller. *Sil* (Ctrl+Del) onay sorduktan sonra notu siler. Liste en son düzenlenen not üstte olacak şekilde sıralanır.
- **`Not` sınıfı ve `List<Not>`:** her not `Id`, `Baslik`, `Icerik`, `IcerikRtf`, `Kategori`, `OlusturmaTarihi`, `DuzenlemeTarihi` alanlarına sahip bir `Not` nesnesidir. Notları `NotDefteri` sınıfı içindeki bir `List<Not>` tutar.
- **Oluşturma ve düzenleme tarihi:** oluşturma tarihi not ilk eklendiğinde bir kez atanır. Düzenleme tarihi yalnızca notta gerçekten bir değişiklik olduğunda güncellenir.
- **JSON serileştirme ve otomatik geri yükleme:** notlar `System.Text.Json` ile dosyaya yazılır. Uygulama açılırken dosya okunur ve notlar listeye yüklenir. Türkçe karakterler dosyada okunabilir hâlde durur (`ı` gibi kaçış dizileri yerine `ı`).
- **`.txt` olarak dışa aktarma:** seçili not, başlığı, kategorisi, tarihleri ve içeriğiyle birlikte UTF-8 bir metin dosyasına yazılır. Dosya adı başlıktan önerilir (`Not_Kitap önerileri.txt`).
- **Kaydet / Yükle ve hata yönetimi:**
  - Dosya hiç yoksa (ilk çalıştırma) uygulama boş bir defterle açılır ve bunu durum çubuğunda belirtir.
  - Dosya sonradan silinmişse uyarı verilir.
  - Dosya bozuksa (geçersiz JSON, boş dosya, `Notlar` listesi eksik, daha yeni bir sürüm) anlaşılır bir mesaj gösterilir. Bozuk dosya kenara alınır ve yedekten geri yükleme önerilir.
  - Okuma hatasından sonra uygulama "koruma moduna" geçer. Bozuk dosyanın üzerine kullanıcıya sormadan yazılmaz.
  - Yazma izni yoksa ya da dosya başka bir program tarafından kilitliyse hata mesajı gösterilir, uygulama çalışmaya devam eder.
  - Başlıksız ya da aynı `Id`'ye sahip kayıtlar yüklenirken atlanır ve kaç kaydın atlandığı bildirilir.

### İsteğe bağlı özellikler

- **Arama / filtreleme:** başlık ve içerikte Türkçe harf duyarsız arama, kategoriye göre süzme.
- **Otomatik kaydetme:** her ekleme, güncelleme ve silmeden sonra dosya kendiliğinden kaydedilir. *Dosya → Otomatik Kaydet* ile kapatılabilir. Kapalıyken Ctrl+S ile kaydedilir.
- **Kategori desteği:** her nota bir kategori verilebilir. Daha önce kullanılan kategoriler açılır listede önerilir.
- **RichTextBox ile biçimlendirme:** kalın (Ctrl+B), italik (Ctrl+I), altı çizili (Ctrl+U), üstü çizili, madde işareti, altı yazı rengi ve *Biçimi temizle*. Biçim notla birlikte RTF olarak saklanır.

### Ek olarak

- **Güvenli kaydetme:** dosya önce geçici bir dosyaya yazılır, sonra eskisinin yerine konur. Eski sürüm `notlar.json.bak` olarak saklanır. Kaydetme yarıda kesilse bile eski notlar kaybolmaz.
- **Kaydedilmemiş değişiklik uyarısı:** başka bir nota geçerken, yeni not açarken ya da uygulamayı kapatırken kaydedilmemiş değişiklik varsa *Kaydet / Kaydetme / Vazgeç* diye sorulur. Pencere başlığındaki `*` ve sağ üstteki renkli gösterge durumu sürekli gösterir.
- **İçe / dışa aktarma (JSON):** bütün notlar başka bir JSON dosyasına yedeklenebilir. Başka bir dosyadaki notlar mevcut notlara eklenebilir (aynı notlar iki kez eklenmez).
- **Diskten yeniden yükle (F5):** dosya dışarıdan değiştirildiyse notlar yeniden okunur.

## Proje Yapısı

```
NotepadApp/
├── Models/
│   ├── Not.cs                    # Tek bir not: başlık, içerik, kategori, tarihler, doğrulama, arama
│   └── NotDefteri.cs             # List<Not> üzerinde ekle/güncelle/sil/filtrele, Degisti olayı
├── Services/
│   ├── INotDeposu.cs             # Kalıcılık arayüzü (Yukle / Kaydet)
│   ├── JsonNotDeposu.cs          # JSON dosyasına okuma/yazma, yedekleme, bozuk dosyayı kenara alma
│   ├── NotDosyasiException.cs    # NotDosyasiBulunamadiException, NotDosyasiBozukException
│   └── TxtDisaAktarici.cs        # Notu .txt olarak dışa aktarma
├── MainForm.cs                   # Arayüz mantığı
├── MainForm.Designer.cs          # Form tasarımı
└── Program.cs
```

Arayüz, notları doğrudan değiştirmez. `NotDefteri`'nin metotlarını çağırır ve her değişiklikte tetiklenen `Degisti` olayını dinler. Liste bu olayla yenilenir, otomatik kaydetme de bu olayla çalışır. Dosya işlemleri `INotDeposu` arayüzünün arkasındadır. JSON yerine XML kullanmak isteyen biri yalnızca yeni bir depo sınıfı yazar.

### Dosya biçimi

```json
{
  "Surum": 1,
  "KayitTarihi": "2026-11-28T13:57:35.1234567+03:00",
  "Notlar": [
    {
      "Id": "6f0c8f0e-1b7a-4c1e-9d0e-2f3b8a1c5d7e",
      "Baslik": "Alışveriş listesi",
      "Icerik": "Süt, ekmek, peynir\nÇay ve şeker",
      "IcerikRtf": "{\\rtf1 ...}",
      "Kategori": "Ev",
      "OlusturmaTarihi": "2026-11-28T13:50:27+03:00",
      "DuzenlemeTarihi": "2026-11-28T13:50:53+03:00"
    }
  ]
}
```

`Icerik` düz metni, `IcerikRtf` biçimli hâlini tutar. Arama ve `.txt` dışa aktarma düz metni kullanır. `Surum` alanı ileride dosya biçimi değişirse eski dosyaların tanınması için var.

## Bilinen Sınırlamalar / Geliştirme Notları

- Uygulama yalnızca Windows'ta çalışır (Windows Forms).
- Notlar tek bir dosyada tutulur ve her kayıtta dosyanın tamamı yeniden yazılır. Birkaç bin nota kadar sorun olmaz, çok büyük not sayılarında bir veritabanı daha uygun olur.
- Aynı not dosyasını aynı anda iki uygulama penceresi açarsa son kaydeden kazanır. Eşzamanlı düzenleme desteklenmez.
- Biçimlendirme `.txt` dışa aktarmada kaybolur, çünkü düz metin biçim taşımaz.
- Notlara resim veya dosya eklenemez.
- Yedek (`.bak`) yalnızca bir önceki kaydı tutar. Daha eski sürümlere dönülemez.
- Not dosyası şifrelenmez. Bilgisayara erişimi olan biri notları okuyabilir.
