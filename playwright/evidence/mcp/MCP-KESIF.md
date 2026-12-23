# MCP Keşif Kaydı — TC-WEB-01 (SauceDemo)

**Tarih:** 2026-12-22 · **Araç:** Playwright MCP 0.0.88 (`--isolated --test-id-attribute=data-test`) · **İstemci:** Claude Code (VS Code)

Amaç: Test kodunu yazmadan önce akışı gerçek tarayıcıda gezip kararlı locator'ları ve
doğrulanması gereken iş kurallarını belirlemek. Ekran görüntüleri bu klasördedir (01–07).

## Kullanılan MCP araçları

`browser_navigate`, `browser_snapshot` (erişilebilirlik ağacı), `browser_fill_form`,
`browser_click`, `browser_evaluate` (DOM'dan test ID ve değer okuma), `browser_take_screenshot`.

## Sayfa sayfa bulgular

| # | Sayfa / URL | Snapshot'ta görülen | Seçilen locator | Doğrulanacak kural |
|---|---|---|---|---|
| 01 | Giriş `/` | `textbox "Username"`, `textbox "Password"`, `button "Login"` | `getByRole('textbox', {name})`, `getByRole('button', {name:'Login'})` | — |
| 02 | Ürünler `/inventory.html` | Başlık "Products" (heading değil, `data-test="title"`); 6 kartta aynı isimli `button "Add to cart"` | `getByTestId('title')`; kart: `getByTestId('inventory-item').filter({hasText: ürün})` | URL + başlık "Products" |
| 03 | Ürünler (2 ürün eklendi) | Sepet linki `button "Cart, 2 items"`, rozet `"2"`; butonlar "Remove" | rozet: `getByTestId('shopping-cart-badge')` | Rozet = 2; liste fiyatları: Backpack **$29.99**, Bike Light **$9.99** |
| 04 | Sepet `/cart.html` | Satırlar ürün kartıyla aynı test ID (`inventory-item`), adet `item-quantity`, fiyat `inventory-item-price` | aynı kart locator'ı (ortak bileşen) | 2 ürün, fiyatlar listeyle aynı; Bike Light kaldırılınca 1 ürün, rozet = 1 |
| 05 | Bilgi `/checkout-step-one.html` | `textbox "First Name"`, `"Last Name"`, `"Zip/Postal Code"`, `button "Continue"` | `getByRole('textbox', {name})` | — |
| 06 | Özet `/checkout-step-two.html` | `subtotal-label` "Item total: $29.99", `tax-label` "Tax: $2.40", `total-label` "Total: $32.39" | `getByTestId('subtotal-label')` vb. | Tek ürün; Item total = ürün fiyatı; Total = Item total + Tax |
| 07 | Tamamlandı `/checkout-complete.html` | `heading "Thank you for your order!"` (level 2); rozet yok | `getByRole('heading', {name})` | Onay mesajı görünür; sepet boşalır |

## Önemli tespitler

1. **Aynı isimli butonlar:** "Add to cart" ve "Remove" her kartta aynı isimde. Rol+isim tek başına
   yetmez → önce ürün kartını bul, sonra içinde ara (kapsamlama).
2. **`data-test` özelliği:** Uygulama test ID olarak `data-testid` değil `data-test` kullanıyor →
   `playwright.config.ts` içinde `testIdAttribute: 'data-test'` gerekli.
3. **Rozet boşken DOM'da yok:** Sepet boşken `shopping-cart-badge` elementi hiç render edilmiyor →
   "rozet görünmez" kontrolü `toBeHidden()` / `toHaveCount(0)` ile yapılmalı.
4. **Konsol hataları:** `events.backtrace.io` 401 → üçüncü taraf izleme servisi, uygulama işlevini
   etkilemiyor; bug olarak raporlanmadı.

## Karşılaşılan sorun ve çözüm

İlk keşif oturumunda (MCP varsayılan ayarlar: yerel Chrome + diskte kalıcı profil) "Add to cart" ve
"Login" tıklamaları sessizce etkisiz kaldı. Aynı adımlar projenin Playwright'ıyla temiz context'te
sorunsuz çalıştı → sorun uygulamada değil, MCP tarayıcı oturumundaydı. `--isolated` (bellekte, temiz
profil) eklenip MCP yeniden başlatıldıktan sonra tüm akış sorunsuz tamamlandı.
