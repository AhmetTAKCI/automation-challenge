# Repository: `BayiPortaliRepository`

Bu tablo [../BayiPortali/BayiPortaliRepository.rxrep](../BayiPortali/BayiPortaliRepository.rxrep) olarak
hazır geliyor. Yine de Ranorex Studio'da her öğeyi portal açıkken **Spy / Highlight** ile doğrulayın. Klasör ve item adları
code modüllerinde aynen kullanılıyor (örn. `repo.Portal.Cart.Summary.TotalInfo`). Bir adı değiştirirseniz
derleme hatası alırsınız. Bu bilinçli bir tercih: yanlış elementle sessizce çalışan bir test yerine derleme hatası daha iyi.

Locator'ların kaynağı: Playwright MCP ile 2026-12-22'de canlı portalda yapılan keşif
([../evidence/mcp/KESIF.md](../evidence/mcp/KESIF.md)). Portalın neredeyse her elementinin sabit,
anlamlı bir `id`'si var. Bu yüzden tüm yollar `id` / `name` / `data-sku` üzerine kurulu. Mutlak yol,
sıra numarası (`[2]`) veya CSS sınıfı yok.

## Repository değişkeni

| Değişken | Varsayılan | Açıklama |
|---|---|---|
| `ProductSku` | `FRH-KOLA-330K` | Ürün kartı ve sepet satırı bu değişkenle bulunur. Modüller kendi `ProductSku` değişkenini buna atar. |

## Yapı

`Portal` bir **application folder**, `ProductCard`, `CartRow` ve `Summary` ise **rooted folder** (kendi
yolları var, içindeki item'lar bu yola göre aranır). `Login`, `Navigation`, `Catalog` ve `Cart` ise
**simple folder** (yalnızca gruplama yapar).

| Klasör / Item | Tür | RanoreXPath |
|---|---|---|
| **Portal** | App folder | `/dom[@domain='51.20.162.251']` |
| ├ **Login** | Simple folder | |
| │ ├ `LoginForm` | form | `.//form[@id='login-form']` |
| │ ├ `UsernameInput` | input | `.//input[@id='login-username']` |
| │ ├ `PasswordInput` | input | `.//input[@id='login-password']` |
| │ └ `LoginButton` | button | `.//button[@id='login-submit']` |
| ├ **Navigation** | Simple folder | |
| │ ├ `ProductsMenu` | a | `.//a[@id='nav-catalog']` |
| │ ├ `CartLink` | a | `.//a[@id='nav-cart']` |
| │ ├ `CartBadge` | span | `.//span[@id='nav-cart-count']` |
| │ ├ `CartDrawerViewCartLink` | a | `.//a[@id='cart-drawer-view-cart']` |
| │ ├ `UserMenu` | button | `.//button[@id='nav-user-menu']` |
| │ ├ `LogoutButton` | button | `.//button[@id='nav-logout']` |
| │ └ `PageTitle` | h1 | `.//h1[@id='page-title']` |
| ├ **Catalog** | Simple folder | |
| │ ├ `SearchInput` | input | `.//input[@id='catalog-search']` |
| │ ├ `ResultCount` | span | `.//span[@id='catalog-result-count']` |
| │ └ **ProductCard** | Rooted folder | `.//article[@data-sku=$ProductSku]` |
| │   ├ `Name` | h2 | `.//h2[@id~'^product-name-']` |
| │   ├ `Sku` | span | `.//span[@id~'^product-sku-']` |
| │   ├ `CasePrice` | span | `.//span[@id~'^product-price-']` |
| │   ├ `InCartLabel` | span | `.//span[@id~'^product-in-cart-']` |
| │   └ `AddToCartButton` | button | `.//button[@id~'^add-to-cart-']` |
| └ **Cart** | Simple folder | |
|   ├ `ItemCount` | p | `.//p[@id='cart-item-count']` |
|   ├ **CartRow** | Rooted folder | `.//tr[@data-sku=$ProductSku]` |
|   │ ├ `UnitPrice` | td | `.//td[@id~'^cart-price-']` |
|   │ ├ `QuantityInput` | input | `.//input[@name='cases']` |
|   │ ├ `UpdateButton` | button | `.//button[@id~'^cart-update-']` |
|   │ ├ `LineTotal` | td | `.//td[@id~'^cart-line-total-']` |
|   │ └ `RemoveButton` | button | `.//button[@id~'^cart-remove-']` |
|   └ **Summary** | Rooted folder | `.//section[@id='cart-summary']` |
|     ├ `Subtotal` | dd | `.//dd[@id='summary-subtotal']` |
|     ├ `TierDiscount` | dd | `.//dd[@id='summary-tier-discount']` |
|     ├ `Net` | dd | `.//dd[@id='summary-net']` |
|     ├ `Vat` | dd | `.//dd[@id='summary-vat']` |
|     ├ `Total` | dd | `.//dd[@id='summary-total']` |
|     └ `TierHint` | div | `.//div[@id='summary-tier-hint']` |

## Tasarım notları

- **Neden `data-sku` + göreli yol?** Kart ve satır `$ProductSku` ile bir kez bulunuyor. İçindeki
  fiyat ve buton gibi elementler o kapsayıcının *içinde* aranıyor. Aynı repository başka bir ürün için de
  yalnızca veri değiştirilerek çalışır ve ekranda yan yana duran kartlar karışmaz.
- **`id~'^product-price-'` (regex):** id'nin sonundaki SKU zaten kapsayıcıdan geliyor. Burada SKU'yu
  tekrar yazmamak, RanoreXPath'te string birleştirme gerektirmiyor.
- **`data-sku` doğrulandı:** Ranorex 13.1, `data-*` özniteliklerini RanoreXPath'te kullanabiliyor. 4 koşunun
  hepsinde kart ve satır `@data-sku` ile bulundu. Gerekirse kullanılabilecek yedek yollar:
  - ProductCard → `.//article[.//span[@innertext=$ProductSku]]`
  - CartRow → `.//tr[.//div[@innertext~$ProductSku]]` (SKU, satırdaki açıklamada geçiyor)
- `/dom[@domain=...]` portalın adresi değişirse **tek yerden** (Portal klasörü) güncellenir.
- Item arama zaman aşımı: varsayılan değerler yeterli. Sayfa yenilemesinden sonraki beklemeler modüllerde
  koşula bağlı olarak yapılıyor (`PortalUi.WaitUntil`).
