# Proje 1: Playwright + MCP / SauceDemo · TC-WEB-01 Sepet ve sipariş tamamlama

**Hedef:** https://www.saucedemo.com/ (üçüncü tarafın herkese açık demo uygulaması)

## Kurulum

Gerekenler: Node.js (LTS; geliştirme v24.20 ile yapıldı), npm, Git.

```bash
cd playwright
npm ci                                # package-lock.json'daki sürümleri birebir kurar
npx playwright install chromium       # test tarayıcısı
```

## Çalıştırma

```bash
npm test                 # = npx playwright test tests/cart.spec.ts --project=chromium
npm run test:headed      # tarayıcıyı ekranda izleyerek
npm run report           # = npx playwright show-report
```

> Komutlar `playwright/` klasöründe çalıştırılmalı. Dışarıda çalıştırılırsa config bulunamaz ve
> "Project chromium not found" hatası alınır.

Demo hesabı varsayılan olarak SauceDemo giriş ekranında herkese açık yazan `standard_user` hesabıdır.
İsterseniz `SAUCE_USERNAME` ve `SAUCE_PASSWORD` ortam değişkenleriyle değiştirebilirsiniz.

## Yapı

```
playwright/
├── tests/cart.spec.ts        senaryo: 5 test.step + iş kuralı assertion'ları
├── pages/                    Page Object'ler: locator ve etkileşimler burada
│   ├── LoginPage.ts          goto(), login()
│   ├── ProductsPage.ts       product(name), addToCart(name)
│   ├── CartPage.ts           itemNames, product(name), remove(name), checkout()
│   └── CheckoutPage.ts       fillInformation(), getSummary(), finish()
├── components/               birden fazla sayfada kullanılan parçalar
│   ├── CartBadge.ts          sepet ikonu + rozet (ürünler, sepet, checkout)
│   └── ProductItem.ts        ürün kartı/satırı (ürünler ve sepet), getPrice()
├── test-data/testData.ts     kullanıcı, ürün adları, hayali müşteri bilgisi
├── utils/price.ts            "$29.99" → 2999 kuruş
├── evidence/mcp/             MCP keşif kaydı + 7 ekran görüntüsü
├── reports/                  teslim edilen koşu raporları
└── playwright.config.ts      baseURL, testIdAttribute=data-test, trace/screenshot on failure
```

**Tasarım kararları:**
- **Locator önceliği:** `getByRole` (Username, Login, Checkout, Continue, Finish, "Thank you" başlığı). Rolü
  olmayan elementlerde `getByTestId`, çünkü SauceDemo `data-test` kullanıyor. Sıra numarası, XPath ve CSS sınıfı yok.
- **Aynı isimli butonlar:** Her ürün kartında "Add to cart" ve "Remove" var. `ProductItem` önce ürün adı
  **tam eşleşen** kartı buluyor, butonu o kartın içinde arıyor.
- **Fiyatlar koda gömülü değil:** Liste fiyatı ekrandan okunuyor. Sepet ve özetteki tutarlar onunla
  karşılaştırılıyor. Hesap kuruş (tam sayı) ile yapıldığı için ondalık hatası yok.
- **Bekleme:** `sleep` yok. Tüm kontroller Playwright'ın otomatik bekleyen `expect(...)` assertion'ları.
- **Bağımsızlık:** Her test Playwright'ın verdiği yeni, temiz browser context ile başlıyor.
  Önceki koşudan çerez veya sepet kalmıyor.

## Test adımları ve sonuç

| Adım | İşlem | Beklenen | Assertion | Sonuç |
|---|---|---|---|---|
| 1 | standard_user ile giriş | Products açılır | URL `inventory.html`, başlık "Products" | PASS |
| 2 | Backpack ve Bike Light sepete eklenir, liste fiyatları okunur | Rozet 2 | rozet `toHaveText('2')` | PASS |
| 3 | Sepette ürünler ve fiyatlar kontrol edilir, Bike Light kaldırılır | Yalnız Backpack, rozet 1 | ürün listesi, fiyatlar = liste fiyatı, rozet 1 | PASS |
| 4 | Test / User / 34000 ile checkout | Özette tek ürün | URL `checkout-step-two`, başlık, ürün listesi | PASS |
| 5 | Tutarlar karşılaştırılır, Finish | Tutarlar tutarlı, onay mesajı | Item total = Backpack fiyatı, Total = Item total + Tax, "Thank you for your order!", rozet yok | PASS |

Keşif günündeki değerler: Backpack $29.99, Bike Light $9.99, Tax $2.40, Total $32.39.

## Koşular ve kanıtlar ([reports/](reports/))

| Klasör | Ne | Sonuç | Süre |
|---|---|---|---|
| `run-1-pass` | 1. koşu | 1 passed | 1.7 sn |
| `run-2-pass` | art arda 2. koşu (bağımsızlık) | 1 passed | 1.7 sn |
| `run-3-intentional-fail` | Adım 2'de rozet beklentisi geçici olarak `'3'` yapıldı | **1 failed**: `Expected "3", Received "2"` + ekran görüntüsü + trace | 6.4 sn |
| `run-4-pass-after-fix` | beklenti `'2'`ye geri alındıktan sonra | 1 passed | 1.8 sn |

Her klasörde `console-output.txt` ve `html-report/` var (`npx playwright show-report reports/run-3-intentional-fail/html-report`).
Fail raporundaki dosya yolu (`...\test_otomasyon\...`) proje klasörünün eski adıdır. Klasör sonradan
`automation-challenge` olarak yeniden adlandırıldı.

## MCP kullanımı

Playwright MCP (`@playwright/mcp`), Claude Code içinden kullanıldı. Yapılandırma kök klasördeki
[../.mcp.json](../.mcp.json) dosyasında:

```json
{ "mcpServers": { "playwright": { "command": "cmd",
  "args": ["/c", "npx", "-y", "@playwright/mcp@latest", "--isolated", "--test-id-attribute=data-test"] } } }
```

VS Code + GitHub Copilot kullanılacaksa aynı sunucu `.vscode/mcp.json` içinde `servers.playwright` olarak tanımlanır.

Keşif kaydı, kullanılan araçlar, locator kararları ve karşılaşılan sorun
([evidence/mcp/MCP-KESIF.md](evidence/mcp/MCP-KESIF.md)): Varsayılan kalıcı profille tıklamalar etkisizdi.
`--isolated` ile temiz profil kullanılınca sorun çözüldü.
