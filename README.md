<div align="center">
  <img src="assets/letab-logo.png" alt="LeTab Logo" width="160" />
  <h1>LeTab</h1>
  <p><strong>Gitar tabı görselleri için sade, dikkat dağıtmayan Windows masaüstü görüntüleyici</strong></p>

  <p>
    <img src="https://img.shields.io/badge/Platform-Windows%2010%2F11%20(x64)-181B20?style=flat-square&labelColor=F5C518" alt="Windows" />
    <img src="https://img.shields.io/badge/.NET%20Framework-4.8-181B20?style=flat-square&labelColor=F5C518" alt=".NET Framework 4.8" />
    <img src="https://img.shields.io/badge/Format-.ltab-181B20?style=flat-square&labelColor=F5C518" alt=".ltab" />
    <img src="https://img.shields.io/badge/S%C3%BCr%C3%BCm-1.0.0-181B20?style=flat-square&labelColor=F5C518" alt="v1.0.0" />
  </p>
</div>

---

## Nedir?

**LeTab**, gitar tablarının fotoğraflarını veya görsel çıktılarını düzenleme karmaşası olmadan görüntülemek ve sayfalar arasında rahatça gezinmek için tasarlanmış bir Windows masaüstü uygulamasıdır.

Birden fazla tab sayfasını tek seferde içe aktarır, yan yana görüntüler, sağ panelden önizlemelerle yönetir ve tüm görselleri **`.ltab`** uzantılı tek bir proje dosyasına gömerek saklar.

> **Temel ilke:** LeTab yalnızca bir **tab görüntüleyicisidir**; nota/tab düzenleme, çizim veya ses çalma içermez.

---

## Ekran Görüntüleri

### Açılış Ekranı
![LeTab Açılış Ekranı](docs/screenshots/welcome.png)

### Görüntüleme Ekranı (3 Sayfa + Sağ Önizleme Paneli)
![LeTab Görüntüleme Ekranı](docs/screenshots/viewer.png)

### Son Sayfa Grubu (Boş Alan Bırakmadan Hizalama)
![LeTab Son Grup](docs/screenshots/viewer-end.png)

---

## Özellikler

- **Toplu görsel içe aktarma:** `JPG`, `PNG`, `WEBP`, `BMP`, `GIF` (ilk kare), `TIFF` desteği *(HEIC/HEIF/JXL sistem kodeği varsa açılır; PDF ilk sürümde kapsam dışıdır)*.
- **Sıra kontrolü:** Birden fazla görsel seçildiğinde sürükle-bırak ve oklarla sayfa sırasını doğrulama/düzenleme penceresi.
- **Akıllı görsel işleme:**
  - EXIF yön bilgisini piksellere uygular.
  - A4 / 300 DPI sınırını (`2480 × 3508` dikey / `3508 × 2480` yatay) aşan görselleri en-boy oranını koruyarak küçültür.
  - Küçük görselleri büyütmez, orijinal dosyaları değiştirmez.
- **Yan yana görüntüleme:** Aynı anda **1–4 sayfa** (varsayılan **3**).
- **Esnek gezinme:**
  - **En başa dön / Bir geri / Bir ileri / En sona git** kontrolleri.
  - Ayarlanabilir geçiş aralığı: **1**, **2 (Varsayılan)**, **3** ve **Varsayılana döndür**.
  - Son grupta boş alan bırakılmaz (ör. 10 sayfalık projede 3 sayfa görünürken son grup `8, 9, 10`).
  - Sağ panelden tıklanan sayfa ilk görünür sayfa olur.
- **Sağ "Tablar" önizleme paneli:**
  - Aktif sayfa grubu `#F5C518` sarı çerçeveyle vurgulanır.
  - Her önizlemenin sağ üstünde `⋮` menüsü (**Bir geri al**, **Bir ileri al**, onaylı **Sil**).
  - Üst çubuktaki **Paneli Gizle / Paneli Göster** düğmesiyle tek tıkla gizlenebilir.
- **Yakınlaştırma ve gezinme:** İmleç merkezli fare tekerleğiyle yakınlaştırma/uzaklaştırma, yakınlaştırılmışken sol tuşla sürükleme, çift tıklamayla alana sığdır.
- **Çoklu dil desteği (13 dil):** `English`, `Türkçe`, `Español`, `Deutsch`, `Français`, `Italiano`, `Português`, `Русский`, `日本語`, `한국어`, `中文 (简体)`, `Polski`, `Nederlands` *(çeviriler AI ile yapılmıştır)*. Uygulama içinden **Ayarlar → Dil** menüsüyle anlık değiştirilebilir.
- **Taşınabilir `.ltab` proje dosyası:** Görseller proje dosyasının içine ZIP tabanlı olarak gömülür; kaynak dosyalar silinse veya taşınsa bile açılır. Atomik kayıt ile yarıda kesilen kayıtlar mevcut dosyayı bozmaz.
- **Kaydedilmemiş değişiklik koruması:** Kapatma veya yeni proje açma öncesinde **Kaydet / Kaydetmeden devam et / Vazgeç** seçenekleri sunulur.
- **Kalıcı ayarlar:** Görünür sayfa sayısı ve geçiş aralığı `%APPDATA%\LeTab\settings.json` dosyasında saklanır.

---

## Kurulum (Windows)

### Seçenek 1 — Kurulum Sihirbazı (Önerilen)
1. [Releases](https://github.com/Hipatupon/LeTab/releases) sayfasından `LeTab-Setup.exe` dosyasını indirin.
2. Dosyayı çalıştırıp kurulum sihirbazını takip edin:
   - Varsayılan dil **English** olarak açılır; kurulum ekranındaki **Language** menüsünden 13 dilden biri seçilebilir *(translations made with AI / çeviriler AI ile yapılmıştır)*. Seçilen dil uygulamaya otomatik kaydedilir.
   - Varsayılan konum: `%LOCALAPPDATA%\Programs\LeTab` *(yönetici izni gerektirmez)*
   - İsteğe bağlı olarak masaüstü kısayolu, Başlat menüsü kısayolu ve `.ltab` dosya ilişkilendirmesi eklenir.
3. Kaldırmak için **Windows Ayarlar → Uygulamalar** veya Başlat menüsündeki **Uninstall LeTab** kısayolunu kullanabilirsiniz. *(Kaydettiğiniz `.ltab` dosyaları silinmez.)*

### Seçenek 2 — Taşınabilir (Portable)
`bin/Release/LeTab.exe` dosyasını doğrudan çalıştırabilirsiniz; harici DLL veya çalışma zamanı kurulumu gerektirmez. *(Windows 10/11 ile gelen .NET Framework 4.8 yeterlidir.)*

> `.ltab` dosya ilişkilendirmesini taşınabilir sürümde elle kurmak isterseniz `register-ltab.ps1` betiğini çalıştırabilirsiniz (`-Unregister` ile kaldırılır).

---

## Klavye Kısayolları

| Kısayol | İşlev |
| --- | --- |
| `Ctrl + N` | Yeni Tab (görsellerle yeni proje) |
| `Ctrl + I` | Tab Yükle (mevcut projeye görsel ekle) |
| `Ctrl + O` | Tab Aç (`.ltab` projesi aç) |
| `Ctrl + S` | Tab Kaydet |
| `Ctrl + Shift + S` | Farklı Kaydet |
| `←` / `→` | Bir geri / Bir ileri |
| `Home` / `End` | En başa dön / En sona git |

---

## `.ltab` Dosya Biçimi

`.ltab` dosyaları ZIP tabanlı kapsayıcılardır:

```text
ornek.ltab
├── manifest.json
└── images/
    ├── 0001.jpg
    ├── 0002.png
    └── 0003.jpg
```

```json
{
  "format": "LeTab",
  "format_version": 1,
  "project_name": "Akustik Parça",
  "pages": [
    {
      "id": "unique-page-id",
      "image": "images/0001.jpg",
      "width": 2339,
      "height": 3508,
      "original_name": "tab-1.png"
    }
  ],
  "session": {
    "first_visible_index": 0
  }
}
```

---

## Kaynaktan Derleme

Gereksinimler: Windows 10/11 (`.NET Framework 4.8` / `MSBuild.exe` yerleşik olarak gelir, ek SDK gerekmez).

```powershell
# 1. Uygulamayı derle (ikon otomatik güncellenir)
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Configuration Release

# 2. Otomatik testleri çalıştır
powershell -ExecutionPolicy Bypass -File .\tests\RunTests.ps1

# 3. GitHub Release için kurulum dosyasını üret (dist\LeTab-Setup.exe)
powershell -ExecutionPolicy Bypass -File .\installer\build-installer.ps1
```

Alternatif olarak Inno Setup yüklüyse `installer/LeTab.iss` betiği de kullanılabilir.

---

## Proje Yapısı

```text
LeTab/
├── assets/                 # Uygulama logosu (letab-logo.png) ve simgesi (letab.ico)
├── docs/screenshots/       # README ekran görüntüleri
├── installer/              # Bağımsız Windows kurulum sihirbazı + Inno Setup betiği
├── src/
│   ├── Models/             # Project, PageItem, AppSettings
│   ├── Services/           # ImageService, NavigationController, ProjectSerializer, ProjectManager, SettingsManager
│   └── UI/                 # DarkTheme, MainWindow, PageViewport, ImportOrderDialog
├── tests/                  # Otomatik birim ve görsel doğrulama testleri
├── build.ps1               # Tek komutla derleme
├── generate-icon.ps1       # Logodan çok boyutlu .ico üretici
├── register-ltab.ps1       # İsteğe bağlı .ltab dosya ilişkilendirme betiği
└── LeTab.csproj
```

---

## Bilinen Notlar

- `WEBP` / `HEIC` desteği Windows'ta kurulu WIC kodeklerine bağlıdır; kodek yüklü değilse uygulama çökmeden açıklayıcı Türkçe uyarı gösterir.
- PDF içe aktarma, ses çalma ve tab düzenleme ilk sürüm kapsamı dışındadır.

---

<div align="center">
  Made by <a href="https://github.com/Hipatupon">Hipatupon</a>
</div>
