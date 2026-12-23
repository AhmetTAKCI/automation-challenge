# Keşif kaydı: TC-HES-003 (Bayi Portalı)

**Tarih:** 2026-12-22 · **Araç:** Playwright MCP (`--isolated`), istemci Claude Code (VS Code)
**Hedef:** https://51.20.162.251 · **Viewport:** 1440×900

Amaç: Ranorex repository'sini kurmadan önce akışı gerçek tarayıcıda bir kez gezmek. Böylece kararlı
element özniteliklerini buluyor ve iş kuralının ekranda gerçekten rehberdeki gibi çalıştığını
görüyoruz. Bu kayıt bir **keşif ve manuel doğrulama**. Otomatik Ranorex koşusunun yerini tutmaz.

## Ön koşul ve temizlik (paylaşılan hesap kuralı)

- Girişte sepet rozeti **0** idi, yani sepet boştu. Başka bir kullanıcının ürünü yoktu.
- Yalnızca FRH-KOLA-330K eklendi ve sonunda **satır bazlı sil** butonuyla (`cart-remove-FRH-KOLA-330K`)
  kaldırıldı. "Sepeti Boşalt" kullanılmadı. Rozet tekrar 0'a döndü (08).
- "Siparişi Tamamla" butonuna **basılmadı**. Sipariş oluşturulmadı. Ardından çıkış yapıldı.

## Adım adım gözlem

| # | Ekran | Gözlenen | Rehberdeki beklenti | Sonuç |
|---|---|---|---|---|
| 01 | `/login` | `login-username`, `login-password`, `login-submit` | | |
| 02 | `/dashboard` | Başlık "Hoş geldiniz, …", menüde `nav-catalog` (Ürünler), sepet rozeti `nav-cart-count` = 0. Kampanya kartı: **50+ kasa %5, 100+ kasa %8** | Dashboard açılır; Ürünler menüsü görünür | PASS |
| 03 | `/products?q=FRH-KOLA-330K` | 1 ürün: Ferahla Kola 330 ml Kutu, `product-price-FRH-KOLA-330K` = **432,00 ₺** | Doğru ürün, 432,00 ₺ | PASS |
| 04 | Sepet paneli | Ekleme sonrası rozet 1, "Ürün sepete eklendi." bildirimi, kartta "Sepette: 1 kasa". Sepet linki bir **yan panel** açıyor; "Güncelle" butonu yalnızca `/cart` sayfasında var | Ürün sepete eklenir | PASS |
| 05 | `/cart` 49 kasa | Ara toplam 21.168,00 · İndirim 0,00 · Net 21.168,00 · KDV 4.233,60 · **Genel 25.401,60 ₺** · "1 kasa daha ekleyin, %5 kademeli indirim kazanın." | Tablo ile aynı | PASS |
| 06 | `/cart` 50 kasa | Ara toplam 21.600,00 · Kademeli indirim (%5) **-1.080,00** · Net 20.520,00 · KDV 4.104,00 · **Genel 24.624,00 ₺** · İpucu: "50 kasa daha ekleyin, %8 …" | Tablo ile aynı | PASS |
| 07 | `/cart` tekrar 49 | 05 ile birebir aynı değerler ve ipucu geri geldi | İndirim kalkar, ipucu geri gelir | PASS |
| 08 | `/cart` temizlik | "Ferahla Kola 330 ml Kutu sepetten çıkarıldı.", "Sepetiniz boş.", rozet 0 | Test ürünü sepette kalmaz | PASS |

## Test tasarımını etkileyen tespitler

1. **Sabit ve anlamlı `id`'ler:** Neredeyse her elementin sabit bir id'si var. Ürüne özgü olanlar SKU ile
   bitiyor (`product-price-FRH-KOLA-330K`, `cart-qty-FRH-KOLA-330K`). Kart ve satırda ayrıca
   `data-sku` özniteliği var. Repository bunlarla kuruldu: [../../repository/REPOSITORY.md](../../repository/REPOSITORY.md).
2. **Güncelle = form gönderimi (PATCH) ve sayfa yenilenmesi:** Güncelleme sonrası beklemek için
   "1 ürün · 50 kasa" metninin değişmesi kullanılıyor. Sabit bekleme yok.
3. **İpucu metni iki satır:** `summary-tier-hint` içinde ayrıca "Su kategorisindeki ürünler hesaba
   katılmaz." satırı var. Bu yüzden **tam eşitlik değil `Contains`** ile doğrulanıyor.
4. **50 kasada ipucu kaybolmuyor, değişiyor:** "%8" için bir sonraki kademeyi gösteriyor. Rehberdeki
   "ipucu kalkar" ifadesi, *%5 ipucunun* kalkması olarak yorumlandı ve test böyle yazıldı.
5. **Minimum sipariş:** 2.500,00 ₺ altında "Siparişi Tamamla" pasif. 49/50 kasada aktif hale geliyor.
   Testte bu butona hiçbir modül dokunmuyor.
6. **Dar ekranda menü kapanıyor:** 929 px genişlikte kenar menü gizli ("Menüyü aç/kapat"). Ranorex
   tarayıcıyı **maximized** açmalı. Aksi halde `ProductsMenu` görünmez olur.
7. **HTTPS:** Rehberde sertifika uyumsuzluğu notu vardı. Keşif günü portal, IP adresi için geçerli bir
   Let's Encrypt sertifikası sunuyordu (SAN: `IP Address:51.20.162.251`, geçerlilik 19–26 Aralık 2026).
   Tarayıcı ve `curl` uyarı vermedi, güvenlik uyarısı atlanmadı. Sertifika kısa ömürlü. Tekrar uyarı
   çıkarsa uyarıyı geçmek yerine firmadan onaylı adres istenmeli.

## Kullanılan MCP araçları

`browser_navigate`, `browser_snapshot`, `browser_evaluate` (DOM'dan id/name/data-* okuma),
`browser_fill_form`, `browser_type`, `browser_click`, `browser_resize`, `browser_take_screenshot`, `browser_close`.
