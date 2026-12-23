# Antrek Labs · Test Automation Challenge

Birbirinden bağımsız iki web test otomasyonu projesi. İkisi de tamamlandı:

| | Proje 1 | Proje 2 |
|---|---|---|
| Uygulama | SauceDemo (Swag Labs) | Antrek Labs Demo Bayi Portalı |
| Test case | TC-WEB-01 · Sepet ve sipariş tamamlama | TC-HES-003 · Kademeli indirim: 49 / 50 kasa |
| Araç | Playwright Test (TypeScript) + Playwright MCP | Ranorex Studio 13.1 (C# code modülleri) + keşif için Playwright MCP |
| Koşular | 2 başarılı, 1 bilerek bozulmuş, 1 düzeltme sonrası | 2 başarılı, 1 bilerek bozulmuş, 1 düzeltme sonrası |
| Sonuç | ✅ PASS (fail koşusu beklendiği gibi FAIL) | ✅ PASS (fail koşusu beklendiği gibi FAIL) |
| Ayrıntılı doküman | [playwright/README.md](playwright/README.md) | [ranorex/README.md](ranorex/README.md) |

## İçindekiler

1. [Klasör yapısı](#klasör-yapısı)
2. [Kullanılan sürümler](#kullanılan-sürümler)
3. [Proje 1: Playwright, TC-WEB-01](#proje-1-playwright--tc-web-01)
4. [Proje 2: Ranorex, TC-HES-003](#proje-2-ranorex--tc-hes-003)
5. [Takılınan konular ve çözümler](#takılınan-konular-ve-çözümler)
6. [Benim yaptıklarım](#benim-yaptıklarım)
7. [AI kullanımı](#ai-kullanımı)
8. [Gizlilik](#gizlilik)

## Klasör yapısı

```
automation-challenge/
├── .mcp.json                     Playwright MCP sunucu yapılandırması (Claude Code)
├── playwright/                   Proje 1
│   ├── tests/cart.spec.ts        senaryo (5 test.step)
│   ├── pages/  components/       Page Object'ler ve ortak bileşenler
│   ├── test-data/  utils/        test verisi, fiyat yardımcı fonksiyonu
│   ├── playwright.config.ts
│   ├── package.json + package-lock.json
│   ├── evidence/mcp/             MCP keşif kaydı + ekran görüntüleri
│   └── reports/                  run-1-pass, run-2-pass, run-3-intentional-fail, run-4-pass-after-fix
├── ranorex/                      Proje 2
│   ├── BayiPortali.rxsln         Ranorex solution (Studio'da bunu açın)
│   ├── BayiPortali/
│   │   ├── BayiPortali.rxtst     test suite (parametreler, veri kaynağı, bağlamalar)
│   │   ├── BayiPortaliRepository.rxrep   repository
│   │   ├── Modules/              11 code modülü
│   │   ├── Shared/               para biçimi, bağımsız hesaplama, bekleme yardımcıları
│   │   └── TC_HES_003_quantities.csv    veri kaynağı (49 / 50 / 49)
│   ├── repository/REPOSITORY.md  repository tablosu ve locator kararları
│   ├── evidence/mcp/             portal keşfi + 8 ekran görüntüsü
│   └── reports/                  run-1-pass, run-2-pass, run-3-intentional-fail, run-4-pass-after-fix
└── README.md
```

## Kullanılan sürümler

| Araç | Sürüm |
|---|---|
| Windows | 11 Pro (tr-TR) |
| Node.js / npm | 24.20.0 / 11.19.0 |
| @playwright/test | 1.66.1 (Chromium) |
| @playwright/mcp | 0.0.88 |
| Google Chrome | 159.0.8154.110 (Ranorex Automation eklentisi 1.5.4) |
| Ranorex Studio | 13.1.0 (deneme sürümü), proje .NET Framework 4.8, x86 |
| .NET SDK | 8.0.204 (Ranorex'ten bağımsız C# hesaplama sınıfının testi için) |
| Visual Studio 2022 MSBuild | Ranorex projesinin komut satırından derlenmesi için |

---

## Proje 1: Playwright · TC-WEB-01

**Hedef:** https://www.saucedemo.com/ · **Hesap:** `standard_user` (giriş ekranında herkese açık yazan
demo hesabı; `SAUCE_USERNAME` / `SAUCE_PASSWORD` ile değiştirilebilir)

### Çalıştırma

```bash
cd playwright
npm ci
npx playwright install chromium
npm test                 # = npx playwright test tests/cart.spec.ts --project=chromium
npm run report           # HTML raporu açar
```

### Test adımları ve sonuç

| Adım | İşlem | Beklenen | Gerçekleşen | Sonuç |
|---|---|---|---|---|
| 1 | `standard_user` ile giriş | Products sayfası açılır | URL `inventory.html`, başlık "Products" | ✅ PASS |
| 2 | Sauce Labs Backpack ve Bike Light sepete eklenir | Sepet rozeti 2 | Rozet "2". Liste fiyatları $29.99 ve $9.99 | ✅ PASS |
| 3 | Sepette ürünler ve fiyatlar kontrol edilir, Bike Light kaldırılır | Yalnız Backpack kalır, rozet 1 | Sepet fiyatları liste fiyatıyla aynı. Kaldırma sonrası tek ürün, rozet "1" | ✅ PASS |
| 4 | Hayali müşteri bilgisi (Test / User / 34000) ile checkout | Özette yalnız Backpack | URL `checkout-step-two`, özette tek ürün | ✅ PASS |
| 5 | Tutarlar karşılaştırılır, Finish | Item total = ürün fiyatı, Total = Item total + Tax, onay mesajı | Item total $29.99, Tax $2.40, Total $32.39. "Thank you for your order!", rozet yok | ✅ PASS |

Fiyatlar koda gömülü değil. Liste fiyatı ekrandan okunuyor, sepet ve özetteki tutarlar onunla
karşılaştırılıyor. Hesap kuruş (tam sayı) ile yapılıyor.

### Koşular ([playwright/reports/](playwright/reports/))

| Koşu | Ne yapıldı | Sonuç | Süre |
|---|---|---|---|
| run-1-pass | 1. koşu | ✅ 1 passed | 1.7 sn |
| run-2-pass | Art arda 2. koşu (bağımsızlık) | ✅ 1 passed | 1.7 sn |
| run-3-intentional-fail | Adım 2'de rozet beklentisi geçici olarak `'3'` yapıldı | ❌ 1 failed: `Expected "3", Received "2"`. Ekran görüntüsü ve trace var | 6.4 sn |
| run-4-pass-after-fix | Beklenti `'2'`ye geri alındı | ✅ 1 passed | 1.8 sn |

**Tasarım:**
- Page Object + component (`ProductItem` ürün adı tam eşleşen kartı bulup butonu onun içinde arar).
- Locator önceliği `getByRole`, sonra `getByTestId` (`data-test`). XPath, sıra numarası ya da CSS sınıfı yok.
- `sleep` yok. Yalnızca Playwright'ın kendisi bekleyen `expect` assertion'ları.
- Her test yeni ve temiz bir browser context ile başlıyor.

**MCP keşfi:** [playwright/evidence/mcp/MCP-KESIF.md](playwright/evidence/mcp/MCP-KESIF.md)

---

## Proje 2: Ranorex · TC-HES-003

### Ortam ve hedef

| | |
|---|---|
| Hedef adres | https://51.20.162.251/login (portal geçerli bir Let's Encrypt IP sertifikası sunuyordu, güvenlik uyarısı çıkmadı) |
| Hesap | Rehberde verilen paylaşımlı demo hesabı. Kullanıcı adı ve şifre **ortam değişkenlerinden** okunur, depoda ve raporlarda yok |
| Ürün | FRH-KOLA-330K · Ferahla Kola 330 ml Kutu · kasa fiyatı 432,00 ₺ |
| Kural | Toplam ≥ 50 kasa → %5 kademeli indirim. KDV %20, indirim sonrası net tutar üzerinden |

### Hesaplamalar

```
Ara toplam   = adet × 432,00
İndirim      = Ara toplam × %5      (adet ≥ 50 ise, yoksa 0)
Net          = Ara toplam − İndirim
KDV          = Net × %20
Genel toplam = Net + KDV
```

| | 49 kasa | 50 kasa |
|---|---|---|
| Ara toplam | 49 × 432 = 21.168,00 ₺ | 50 × 432 = 21.600,00 ₺ |
| Kademeli indirim | 0,00 ₺ | 21.600 × 0,05 = −1.080,00 ₺ |
| Net tutar | 21.168,00 ₺ | 20.520,00 ₺ |
| KDV (%20) | 4.233,60 ₺ | 4.104,00 ₺ |
| Genel toplam | 25.401,60 ₺ | 24.624,00 ₺ |

Beklenen değerler iki ayrı kaynaktan geliyor, ikisi de ekranla karşılaştırılıyor:
- CSV veri tablosu.
- Birim fiyattan bağımsız hesaplayan C# sınıfı (`OrderSummaryCalculator`).

Tablo ile hesap tutmazsa hata test verisinde, tablo ile ekran tutmazsa uygulamadadır.

### Çalıştırma

1. Kullanıcı ortam değişkenlerini tanımlayın (Windows → "Hesabınız için ortam değişkenlerini düzenleyin"):
   `BAYI_PORTAL_USERNAME`, `BAYI_PORTAL_PASSWORD`.
2. Chrome'da Ranorex eklentisini etkinleştirin (*Instrumentation Wizard*). Portalda bir kez elle giriş
   yapıp Chrome'un "Şifre kaydedilsin mi?" sorusuna **"Hiçbir zaman"** deyin. Bu balon sağ üstteki
   menülerin üstünü kapatıyor.
3. Ranorex Studio → `ranorex\BayiPortali.rxsln` → **BUILD** → **RUN**. Ya da komut satırından:

   ```powershell
   cd ranorex\BayiPortali\bin\Debug
   .\BayiPortali.exe /rc:TestRun /rf:<klasör>\TC_HES_003.rxlog /zr /ju
   ```

Ön koşul: Sepet boş olmalı ve tarayıcıda başka portal sekmesi açık olmamalı. Değilse test kendini
durdurur, paylaşılan sepete dokunmaz.

### Test suite yapısı

```
BayiPortali (kök test case: global parametreler)
└── TC_HES_003_TierDiscount
    ├── [Setup]    OpenBrowser → Login → VerifyCartIsEmpty
    ├── CatalogSearch → AddToCart → OpenCartPage
    ├── QuantitySteps_49_50_49   (smart folder, CSV veri kaynağı: 49 / 50 / 49)
    │   ├── UpdateCartQuantity
    │   └── ValidateOrderSummary   (her tutar ayrı Validate + ipucu + panel ekran görüntüsü)
    └── [Teardown] RemoveTestProduct → Logout → CloseBrowser
```

Repository, `id` ve `data-sku` öznitelikleri üzerine kurulu. Mutlak yol ya da sıra numarası kullanılmıyor.
Tablo: [ranorex/repository/REPOSITORY.md](ranorex/repository/REPOSITORY.md)

### Test adımları ve sonuç (run-1, run-2, run-4)

| Adım | İşlem | Beklenen | Gerçekleşen (ekranda) | Sonuç |
|---|---|---|---|---|
| 1 | Giriş | Dashboard, Ürünler menüsü görünür | URL `/dashboard`, Ürünler menüsü görünür | ✅ PASS |
| ön koşul | Sepet kontrolü | Sepet boş | Rozet 0 | ✅ PASS |
| 2 | FRH-KOLA-330K ara, sepete ekle | Doğru ürün, 432,00 ₺, rozet 1 | "1 ürün", SKU doğru, 432,00 ₺, rozet 1, "Sepette: 1 kasa" | ✅ PASS |
| 3 | Adet 49 | İndirim 0,00. Genel toplam 25.401,60. "1 kasa daha…" ipucu | Satır 21.168,00 · Ara toplam 21.168,00 · İndirim 0,00 · Net 21.168,00 · KDV 4.233,60 · Genel 25.401,60 · "1 kasa daha ekleyin, %5 kademeli indirim kazanın." | ✅ PASS |
| 4 | Adet 50 | İndirim −1.080,00. Net 20.520,00. KDV 4.104,00. Genel 24.624,00. %5 ipucu kalkar | Satır 21.600,00 · Ara toplam 21.600,00 · İndirim −1.080,00 · Net 20.520,00 · KDV 4.104,00 · Genel 24.624,00 · ipucu artık "%8" kademesini gösteriyor | ✅ PASS |
| 5 | Adet tekrar 49 | İndirim kalkar, ipucu geri gelir | Adım 3 ile aynı değerler | ✅ PASS |
| 6 | Temizlik | Yalnız test ürünü silinir, çıkış, sipariş yok | Satır silindi, rozet 0, `/login` | ✅ PASS |

Her koşuda 57 doğrulama var. Her adımda kasa adedi, kasa fiyatı, satır tutarı, ara toplam, indirim,
net, KDV, genel toplam ve ipucu ayrı ayrı kontrol ediliyor. Ayrıca CSV değerleri bağımsız hesapla karşılaştırılıyor.

### Koşular ([ranorex/reports/](ranorex/reports/))

| Koşu | Ne yapıldı | Sonuç | Süre |
|---|---|---|---|
| run-1-pass | 1. koşu | ✅ Success, 57/57 | 82 sn |
| run-2-pass | 2. koşu | ✅ Success, 57/57 | 83 sn |
| run-3-intentional-fail | CSV'de Adım 4'ün beklenen genel toplamı geçici olarak 24.625,00 yapıldı | ❌ Failed: 40 PASS, 2 FAIL (aşağıda) | 78 sn |
| run-4-pass-after-fix | Değer 24.624,00'a geri alındı | ✅ Success, 57/57 | 82 sn |

run-3'te iki doğrulama kaldı, ikisi de doğru yerde:
- `Veri: genel toplam - tabloda 24.625,00 ₺, bağımsız hesapta 24.624,00 ₺` → **FAIL**. Test verisindeki hatayı yakaladı.
- `Genel toplam - beklenen 24.625,00 ₺, ekranda 24.624,00 ₺` → **FAIL**

Adım 4'ün diğer alanları geçti. Teardown yine çalıştı: ürün silindi, çıkış yapıldı.

Süreler JUnit raporundaki test case süresidir. Raporun kendi toplam süresi, deneme lisansı penceresinde
beklenen zamanı da içerdiği için daha uzun.

---

## Takılınan konular ve çözümler

| Konu | Ne oldu | Çözüm |
|---|---|---|
| MCP'de tıklamalar etkisiz (P1) | Varsayılan kalıcı tarayıcı profiliyle "Login" ve "Add to cart" sessizce çalışmadı | `--isolated` ile temiz profil kullanıldı |
| `data-test` (P1) | SauceDemo `data-testid` değil `data-test` kullanıyor | Config'de `testIdAttribute: 'data-test'`, MCP'de `--test-id-attribute=data-test` |
| Yanlış klasörden çalıştırma (P1) | "Project chromium not found" | Komutlar `playwright/` içinde çalıştırılıyor |
| HTTPS uyarısı (P2) | Rehber IP'de sertifika uyumsuzluğu bildiriyordu | Portal geçerli bir Let's Encrypt IP sertifikası sunuyordu, uyarı yoktu. Uyarı atlanmadı |
| Sepet paneli (P2) | "Sepet" linki sayfaya değil yan panele gidiyor | `OpenCartPage`: panel → "Sepete Git" |
| İpucu metni (P2) | 50 kasada ipucu kaybolmuyor, "%8" kademesini gösteriyor | "%5 ipucunun kalkması" olarak doğrulandı |
| Paylaşılan hesap (P2) | Başkasının sepetini bozma riski | Sepet doluysa test durur. Temizlik yalnız kendi ürününü satır bazında siler. "Sepeti Boşalt" ve "Siparişi Tamamla" kullanılmaz |
| Chrome eklentisi (P2) | Instrumentation Wizard yalnızca "Chromium"u etkin gösterdi | Eklentinin Chrome'da açık olduğu `chrome://extensions` ve Spy ile doğrulandı |
| Solution sürümü (P2) | Studio "newer file version" uyarısıyla açmadı | `.rxsln` sürümü Studio'nun biçimine (13.0.0) çekildi |
| Suite yapısı (P2) | "Only nodes of type TestCaseNode… are supported" | Parametreleri tutan bir kök test case eklendi |
| Chrome şifre balonu (P2) | Balon Sepet ve kullanıcı menüsünü kapattı, temizlik başarısız oldu, ürün sepette kaldı | Ürün elle kaldırıldı. Site için "Hiçbir zaman" seçildi. Kod Esc + tekrar tıklama yapıyor |
| İki portal sekmesi (P2) | Ranorex açık kalan bir sekmeyle testin sekmesini karıştırdı | Portal açıksa test duruyor. Test yeni pencerede açılıyor, kapanış yalnız o pencereye dokunuyor |
| Veri bağlama (P2) | `Parameter 'Quantity' does not exist` | CSV bağlamaları veri kaynağının id'sine bağlandı |
| Boş metin (P2) | "Sepette: 1 kasa" ekranda vardı ama boş okundu | Ranorex `InnerText` alt elementlerdeki metni vermiyor. Boşsa iç HTML'den okunuyor |
| Rapor gizliliği (P2) | Tam ekran görüntülerinde kişisel sekmeler ve e-posta göründü | Yalnız panel ya da sayfa görüntüsü alınıyor. O raporlar teslime konmadı |
| Kullanıcı adı = şifre (P2) | Demo şifresi kullanıcı adıyla aynı, kullanıcı adı raporlarda yazıyordu | Kullanıcı adı da ortam değişkenine alındı, 4 koşu yeniden yapıldı |
| Deneme lisansı (P2) | Exe her açılışta "Welcome to Ranorex Studio evaluation" penceresinde bekliyor | Her koşuda elle *Continue* ile geçildi |

Ranorex tarafının ayrıntıları: [ranorex/README.md](ranorex/README.md) §8.

## Benim yaptıklarım

Rehberdeki adımları ve beklentileri aşağıdaki şekilde karşıladım. AI desteğini nerede ve nasıl
kullandığım bir sonraki bölümde ([AI kullanımı](#ai-kullanımı)) ayrıca açıklanıyor.

### Genel tasarım kuralları

| Rehberdeki beklenti | Nasıl yaptım |
|---|---|
| Yeniden kullanılabilir bileşenler | Proje 1'de Page Object'ler ve 2 component (`CartBadge`, `ProductItem`). Proje 2'de 11 Ranorex code modülü ve ortak yardımcı sınıflar. 49 ve 50 kasa adımlarında aynı iki modül tekrar kullanılıyor |
| Senaryo ile teknik detayın ayrılması | Test dosyası ve test suite yalnızca akışı ve beklenen sonucu anlatıyor. Locator'lar Page Object'lerde ve Ranorex repository'sinde |
| Kararlı locator | `getByRole`, `getByTestId` (`data-test`), Ranorex'te `id` ve `data-sku`. Mutlak XPath, sıra numarası ya da koordinat yok |
| Test verisi ve yapılandırma | Proje 1'de `test-data/` ve config. Proje 2'de global parametreler ve CSV veri kaynağı. Hesap bilgileri ortam değişkenlerinde, depoda yok |
| Bağımsız ve temiz koşu | Proje 1'de her test yeni bir browser context ile başlıyor. Proje 2'de setup sepetin boş olduğunu kontrol ediyor, teardown kendi ürününü silip çıkış yapıyor |
| Sabit bekleme yerine koşula bağlı bekleme | Proje 1'de kendisi bekleyen `expect` assertion'ları. Proje 2'de hedef element ya da değer oluşana kadar bekleyen `WaitUntil`. Sabit `sleep` yok |
| Hataların ekran ve değerle raporlanması | Başarısız doğrulamalar beklenen ve ekrandaki değeri birlikte yazıyor. Raporda ekran görüntüsü var |
| Tekrarlanabilirlik | Kurulum ve çalıştırma komutları README'de. `package-lock.json` ile sürümler sabit. Kaynak kod, rapor ve yapılandırma ayrı klasörlerde |

### Proje 1: Playwright + MCP

| Rehberdeki adım | Nasıl yaptım |
|---|---|
| 1. Kurulum | Node.js, npm, Git ve VS Code'u kurup sürümlerini doğruladım. Playwright projesini oluşturup Chromium'u kurdum, örnek testi koşturup HTML raporunu açtım |
| 2. Playwright MCP | MCP istemcisi olarak Claude Code'u kullandım (`.mcp.json`). Tarayıcının açıldığını ve MCP araç çağrılarının çalıştığını gördüm. Tıklamalar sessizce çalışmayınca sorunu `--isolated` ile çözdüm |
| 3. Test case | TC-WEB-01'in 5 adımını beklenen sonuçlarıyla birlikte otomatikleştirdim. Müşteri bilgisi hayali (Test / User / 34000) |
| 4. MCP ile keşif | Giriş, sepet ve checkout akışını MCP ile keşfettim. Locator önerilerini ve assertion gereken iş kurallarını not ettim ([MCP-KESIF.md](playwright/evidence/mcp/MCP-KESIF.md), 7 ekran görüntüsü) |
| 5. Test ve koşular | `tests/cart.spec.ts`: her adımda ekran, ürün adedi, tutarlar ve sipariş onayı kontrol ediliyor. Testi art arda 2 kez koşturdum. Rozet beklentisini bilerek `'3'` yaptım, raporda `Expected "3" / Received "2"` hatasını ve ekran görüntüsünü gördüm, sonra düzeltip tekrar koşturdum |
| Page Object yapısı | `LoginPage`, `ProductsPage`, `CartPage`, `CheckoutPage` + `CartBadge`, `ProductItem` components |

### Proje 2: Ranorex

| Rehberdeki adım | Nasıl yaptım |
|---|---|
| 1. Kurulum | Ranorex Studio 13.1'i (deneme) kurdum. Chrome eklentisini Instrumentation Wizard ile etkinleştirdim. Wizard yalnızca Chromium'u etkin gösterince eklentinin Chrome'da çalıştığını Spy ile doğruladım |
| 2. Web çözümü | `BayiPortali` solution'ını ve `TC_HES_003_TierDiscount` test case'ini oluşturdum. Adımları ayrı modüllere böldüm: OpenBrowser, Login, VerifyCartIsEmpty, CatalogSearch, AddToCart, OpenCartPage, UpdateCartQuantity, ValidateOrderSummary, RemoveTestProduct (cleanup), Logout, CloseBrowser |
| Repository | Giriş, Ürünler, arama, Sepete Ekle, sepet, adet, Güncelle ve sipariş özeti elementlerini inceledim ve tek bir repository'de Login / Catalog / Cart klasörlerinde topladım. Yollar `id` ve `data-sku` üzerine kurulu, sıra numarası yok |
| Hesabın parametrelenmesi | Kullanıcı adı ve şifre global parametre. Değerleri ortam değişkenlerinden geliyor. Kodda, raporda, ekran görüntüsünde ve Git'te yok. Demo şifresi kullanıcı adıyla aynı olduğu için kullanıcı adını da gizledim |
| 3. Test case ve paylaşılan hesap | Test başlarken sepetin boş olduğunu kontrol ediyor. Doluysa duruyor ve başkasının sepetine dokunmuyor. Sonda yalnızca kendi eklediği ürünü siliyor. Gerçek sipariş oluşturulmuyor ("Siparişi Tamamla" hiç kullanılmıyor) |
| 4. Doğrulamalar | 49, 50 ve tekrar 49 kasada indirim mesajını, kasa adedini, kasa fiyatını, satır tutarını, ara toplamı, indirimi, net tutarı, KDV'yi ve genel toplamı **ayrı ayrı** doğruladım. 49/50 verisini CSV veri kaynağı ve modül değişkenleriyle besledim |
| Türkçe para biçimi | "24.624,00 ₺" biçimini sayıya çeviren ve biçim bozuksa açık hata veren bir sınıf yazdım (`TurkishMoney`) |
| Bağımsız hesaplama (C# User Code) | Beklenen tutarları birim fiyattan bağımsız hesaplayan `OrderSummaryCalculator` sınıfını ekledim. Test hem CSV'yi hem bu hesabı ekranla karşılaştırıyor |
| Recorder | Tıklama dizisi kaydetmek yerine **code modülü** yazmayı tercih ettim. Böylece aynı modül 49 ve 50 kasa verileriyle parametreli olarak tekrar kullanılabiliyor, bekleme ve temizlik mantığı tek yerde duruyor. Elementleri Spy ile inceledim |
| 5. Koşular ve rapor | Test suite'i temiz koşullarda 2 kez başarıyla koşturdum (57/57 doğrulama). Adım 4'ün beklenen genel toplamını geçici olarak 24.625,00 yapıp fail raporu ürettim, sonra doğru değere döndürüp tekrar koşturdum |
| HTTPS erişim notu | Portal kendi IP'si için geçerli bir sertifika sunuyordu, güvenlik uyarısı çıkmadı. Uyarı olsaydı atlamak yerine onaylı adres isteyecektim |

### Süreçte karşılaştığım ve çözdüğüm durumlar

- Chrome'un şifre kaydetme balonu temizlik adımını engelledi ve test ürünü paylaşılan hesabın sepetinde
  kaldı. Ürünü elle, yalnızca o satırı silerek kaldırdım. Chrome'da balonu bu site için kapattım.
  Test de bu tür bir durumda kendini koruyacak şekilde güncellendi.
- İlk raporların tam ekran görüntülerinde kendi tarayıcı sekmelerim ve e-posta adresim göründü. O raporları
  teslime koymadım. Ekran görüntülerini yalnızca ilgili panelle sınırlattım.
- Demo şifresinin kullanıcı adıyla aynı olduğunu fark ettim. Kullanıcı adının da gizlenmesine ve 4 Ranorex
  koşusunun yeniden yapılmasına karar verdim.
- Ranorex'in deneme lisansı penceresini her koşuda elle geçtim. Koşular sırasında raporları inceleyip çıkan
  hataları AI ile birlikte düzelttim (ayrıntılar: [Takılınan konular](#takılınan-konular-ve-çözümler)).

## AI kullanımı

Bu çalışmada **Claude Code**'u (VS Code eklentisi) ve **Playwright MCP**'yi kullandım. AI'ı bir yardımcı
gibi kullandım: kodun ve dosyaların bir kısmını o yazdı. Ben neyin yapılacağına karar verdim, çıktıları
kontrol ettim, testleri kendi makinemde koşturdum ve hataları onunla birlikte çözdüm.

**AI'a yaptırdıklarım**
- İki uygulamayı Playwright MCP ile keşfettirdim: sayfa yapısı, id ve test-id'ler, ekran görüntüleri ve keşif notları.
- Proje 1'de Page Object, component ve test kodunun taslaklarını beraber yazdık, fiyat yardımcı fonksiyonunu ve config'i AI'a yazdırdım.
- Proje 2'de şunları ürettirdim:
  - C# code modülleri, ortak yardımcılar, hesaplama sınıfı ve CSV veri kaynağı.
  - Repository ve Ranorex solution dosyaları (`.rxsln`, `.csproj`, `.rxrep`, `.rxtst`). Ranorex'in kendi örnek projelerini baz aldı.


**Kontrol ettiklerim**
- Testin gerçekten bir şey yakaladığını görmek için iki projede de bir beklenen değeri bilerek bozdum:
  - Proje 1: Raporda `Expected "3" / Received "2"` hatası ve ekran görüntüsü çıktı.
  - Proje 2: "Genel toplam" ve "Veri: genel toplam" doğrulamaları FAIL verdi.

  Sonra değeri geri alıp tekrar koşturdum.
- Proje 2'nin beklenen değerlerini üç kaynakla karşılaştırdım: rehberdeki tablo, ayrı bir C# hesaplama sınıfı ve portalda ekranda görünen değerler. Üçü birebir aynı.

**AI'ın hataları ve düzelttiklerimiz**
- AI'ın yazdığı ilk Ranorex dosyaları derleniyordu ama gerçek koşuda çalışmadı. Raporlara ve ekran görüntülerine bakarak şunları bulup düzelttik:
  - Solution dosyasında Studio'nun açmadığı bir sürüm numarası vardı.
  - Veri bağlaması yanlış id'ye bağlanmıştı.
  - Ranorex, iç içe elementlerde metni boş okuyordu.
  - Chrome'un "Şifre kaydedilsin mi?" balonu tıklamaları engelliyordu.
  - Açık kalan bir portal sekmesiyle testin sekmesi karışıyordu.
- AI'ın ilk taslağında temizlik bayrağı, ürün sepete eklendikten *sonra* işaretleniyordu. Bekleme zaman aşımına düşerse ürün paylaşılan hesabın sepetinde kalabilirdi. Bayrak tıklamanın hemen arkasına alındı.
- Bu tür bir sorun gerçekten yaşandı: İlk denemede temizlik adımı çalışmadı ve test ürünü sepette kaldı. Ürünü elle, yalnızca o satırı silerek kaldırdım.
- İlk koşuların tam ekran görüntülerinde kendi tarayıcı sekmelerim ve e-posta adresim göründü. Ekran görüntülerini yalnızca ilgili panelle sınırladık, o raporları teslime koymadım.
- Demo hesabının şifresinin kullanıcı adıyla aynı olduğunu fark ettik. Kullanıcı adı raporlarda açık yazdığı için onu da ortam değişkenine aldırdım ve 4 Ranorex koşusunu yeniden yaptım.

## Gizlilik

- `node_modules/`, derleme çıktıları (`bin/`, `obj/`), test geçici dosyaları, MCP oturum logları ve kişisel notlarım `.gitignore` ile depo dışında.
- Bayi portalı hesap bilgileri hiçbir dosyada ve raporda yok. Teslimdeki raporlar (sıkıştırılmış `.rxzlog` dahil) bu değer için tarandı, eşleşme yok.
- Ranorex ekran görüntüleri yalnızca sipariş özeti panelini veya portal sayfasını içerir. Tam ekran görüntüsü alınmaz.
- Raporlara araçlar otomatik olarak Windows kullanıcı adı, bilgisayar adı ve yerel dosya yollarını yazıyor.
- Lisans anahtarı yok. Ranorex deneme sürümüyle çalışıldı.
- Gerçek sipariş oluşturulmadı. SauceDemo'daki "sipariş", sitenin demo akışıdır.
