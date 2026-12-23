# Proje 2: Ranorex / Bayi Portalı · TC-HES-003 Kademeli indirim (49 ve 50 kasa)

> **Durum (2026-12-23):** Tamamlandı. Ranorex Studio 13.1 ile 4 koşu yapıldı:
> - 2 başarılı koşu.
> - 1 bilerek bozulmuş koşu: beklendiği gibi FAIL verdi.
> - 1 düzeltme sonrası koşu: başarılı.
>
> Raporlar [reports/](reports/) altında.
>
> | Koşu | Sonuç | Test süresi | Rapor |
> |---|---|---|---|
> | run-1-pass | ✅ Success (57/57 doğrulama) | 82 sn | [reports/run-1-pass](reports/run-1-pass/) |
> | run-2-pass | ✅ Success (57/57 doğrulama) | 83 sn | [reports/run-2-pass](reports/run-2-pass/) |
> | run-3-intentional-fail | ❌ Failed (beklenen): 40 PASS, 2 FAIL, ikisi de Adım 4 genel toplam | 78 sn | [reports/run-3-intentional-fail](reports/run-3-intentional-fail/) |
> | run-4-pass-after-fix | ✅ Success (57/57 doğrulama) | 82 sn | [reports/run-4-pass-after-fix](reports/run-4-pass-after-fix/) |
>
> Test süresi JUnit raporundaki test case süresidir. Rapordaki toplam süre daha uzun, çünkü deneme
> lisansı penceresinde beklenen zamanı da içeriyor.

## 1. Ortam

| | |
|---|---|
| İşletim sistemi | Windows 11 Pro (tr-TR) |
| Tarayıcı | Google Chrome 159.0.8154.110 (Ranorex Automation eklentisi 1.5.4) |
| Ranorex | Studio 13.1.0 (deneme sürümü). Solution dosya biçimi 13.0.0. Proje .NET Framework 4.8, x86 |
| Hedef | https://51.20.162.251/login (dashboard: `/dashboard`) |
| Hesap | Kullanıcı adı ve şifre ortam değişkenlerinden okunur. **İkisi de depoda ve raporlarda yok** (bkz. §5) |
| HTTPS | Portal geçerli bir Let's Encrypt IP sertifikası sunuyordu, uyarı çıkmadı. Sertifika kısa ömürlü. Uyarı çıkarsa **geçmeyin**, onaylı adres isteyin |

## 2. İş kuralı ve hesaplama

- Su kategorisi hariç, sepetteki toplam kasa **≥ 50 → %5** kademeli indirim (dashboard'a göre ≥ 100 → %8).
- **KDV %20, indirim sonrası net tutar** üzerinden hesaplanır. Tutarlar kuruşa yuvarlanır.
- FRH-KOLA-330K kasa fiyatı **432,00 ₺**.

```
Ara toplam  = adet × 432,00
İndirim     = Ara toplam × %5   (adet ≥ 50 ise, yoksa 0)
Net         = Ara toplam − İndirim
KDV         = Net × %20
Genel toplam = Net + KDV
```

| Kontrol | 49 kasa | 50 kasa |
|---|---|---|
| Ara toplam | 49 × 432 = **21.168,00 ₺** | 50 × 432 = **21.600,00 ₺** |
| Kademeli indirim | **0,00 ₺** | 21.600 × 0,05 = **-1.080,00 ₺** |
| Net tutar | **21.168,00 ₺** | **20.520,00 ₺** |
| KDV (%20) | 21.168 × 0,20 = **4.233,60 ₺** | 20.520 × 0,20 = **4.104,00 ₺** |
| Genel toplam | **25.401,60 ₺** | **24.624,00 ₺** |
| İpucu | "1 kasa daha ekleyin, %5 kademeli indirim kazanın." | %5 ipucu yok (yerine "%8" için ipucu) |

Beklenen değerler testte iki ayrı kaynaktan geliyor ve ikisi de UI ile karşılaştırılıyor:
1. **Veri tablosu:** [TC_HES_003_quantities.csv](BayiPortali/TC_HES_003_quantities.csv) (`;` ile ayrılmış).
2. **Bağımsız hesap:** [OrderSummaryCalculator.cs](BayiPortali/Shared/OrderSummaryCalculator.cs). Değerleri birim fiyat ve kurallardan hesaplar.

Tablo ile hesap tutmazsa sorun test verisindedir. Tablo ile UI tutmazsa sorun uygulamadadır. Böylece
iki hata türü birbirine karışmaz. Bilerek bozulmuş koşu (run-3) bu ayrımı gösteriyor (§6).

## 3. Test akışı → modüller

| Adım | İşlem | Modül | Doğrulananlar |
|---|---|---|---|
| Setup | Tarayıcıyı aç | [OpenBrowser](BayiPortali/Modules/OpenBrowser.cs) | Portal **yeni pencerede**, büyütülmüş açılır. Portal başka bir sekmede zaten açıksa test durur (yanlış sekmede çalışmamak için). Çerezler silinmez, diğer pencereler kapatılmaz |
| 1 | Giriş | [Login](BayiPortali/Modules/Login.cs) | URL `/dashboard`, Ürünler menüsü görünür. Önceki oturum açık kaldıysa önce çıkış yapar (uyarı olarak raporlanır) |
| ön koşul | Sepet boş mu? | [VerifyCartIsEmpty](BayiPortali/Modules/VerifyCartIsEmpty.cs) | Rozet 0. **Değilse test durur, sepete dokunulmaz** |
| 2 | Ürün ara | [CatalogSearch](BayiPortali/Modules/CatalogSearch.cs) | Sonuç "1 ürün", SKU, kasa fiyatı 432,00 ₺ |
| 2 | Sepete ekle | [AddToCart](BayiPortali/Modules/AddToCart.cs) | Rozet 1, kartta "Sepette: 1 kasa" |
| | Sepet sayfası | [OpenCartPage](BayiPortali/Modules/OpenCartPage.cs) | Sepet paneli → "Sepete Git" → `/cart`, başlık "Sepetim" |
| 3, 4, 5 | Adet 49 → 50 → 49 | [UpdateCartQuantity](BayiPortali/Modules/UpdateCartQuantity.cs) | Sayfa yeni adede geçene kadar bekler |
| 3, 4, 5 | Özeti doğrula | [ValidateOrderSummary](BayiPortali/Modules/ValidateOrderSummary.cs) | Kasa adedi, kasa fiyatı, satır tutarı, ara toplam, indirim, net, KDV, genel toplam (**her biri ayrı Validate**) + ipucu. Sipariş özeti panelinin ekran görüntüsü |
| 6 (teardown) | Test ürününü çıkar | [RemoveTestProduct](BayiPortali/Modules/RemoveTestProduct.cs) | Satır yok, rozet 0. Yalnızca bu koşunun eklediği ürün satır bazında silinir. "Sepeti Boşalt" kullanılmaz |
| 6 (teardown) | Çıkış | [Logout](BayiPortali/Modules/Logout.cs) | `/login`. Yalnızca bu koşunun açtığı pencerede çalışır |
| Teardown | Tarayıcıyı kapat | [CloseBrowser](BayiPortali/Modules/CloseBrowser.cs) | Yalnızca bu koşunun açtığı portal penceresi kapanır |

3 ile 5 arasındaki adımlar **aynı iki modülün** veri kaynağının 3 satırıyla (49, 50, 49) tekrar çalışmasıdır. Kopya kayıt yok.

Ortak parçalar ([BayiPortali/Shared/](BayiPortali/Shared/)):

| Dosya | Sorumluluk |
|---|---|
| `TurkishMoney.cs` | "24.624,00 ₺" ↔ decimal dönüşümü. Biçim bozuksa açık mesajlı hata verir |
| `OrderSummaryCalculator.cs` | Bağımsız beklenen değer hesabı ve ipucu metni |
| `PortalUi.cs` | Metin ve değer okuma, koşula bağlı bekleme (`WaitUntil`, `WaitUntilVisible`), tıkla-ve-doğrula (`ClickAndWaitVisible`), yalnızca sayfa alanının ekran görüntüsü |
| `TestRunState.cs` | "Bu koşu ürün ekledi mi / tarayıcı açtı mı?" bayrakları (güvenli temizlik için) |

## 4. Solution'ı Ranorex Studio'da açma

1. **Eklenti:** *Instrumentation Wizard → Web browser* ile Chrome eklentisini etkinleştirin.
   Wizard eklentiyi yalnızca "Chromium" için etkin gösterse bile Chrome'da `chrome://extensions` altında
   *Ranorex Automation* açık olabilir. En kesin kontrol: Spy ile portalda bir elemana bakmak. Web
   öğeleri (`dom`, `#'id'`) görünüyorsa eklenti çalışıyor.
2. **Aç:** Ranorex Studio → *File → Open → Solution* → `ranorex\BayiPortali.rxsln`.
3. **Derle:** *BUILD*. "Build finished successfully" görünmeli.
4. **Test suite** (`BayiPortali.rxtst`):

   ```
   BayiPortali.rxtst
   └── BayiPortali                            (kök test case, global parametreler burada)
       └── TC_HES_003_TierDiscount            (test case)
           ├── [Setup]    OpenBrowser, Login, VerifyCartIsEmpty
           ├── CatalogSearch
           ├── AddToCart
           ├── OpenCartPage
           ├── QuantitySteps_49_50_49         (smart folder, data source: TC_HES_003_quantities)
           │   ├── UpdateCartQuantity
           │   └── ValidateOrderSummary
           └── [Teardown] RemoveTestProduct, Logout, CloseBrowser
   ```

   Ranorex, test suite'in ilk düğümünün altına doğrudan modül konmasına izin vermiyor. Bu yüzden
   parametreleri tutan bir kök test case (`BayiPortali`) var.

5. **Parametreler** (kök test case `BayiPortali`):

   | Parametre | Değer | Bağlanan modül değişkenleri |
   |---|---|---|
   | `BaseUrl` | `https://51.20.162.251/login` | OpenBrowser.BaseUrl |
   | `Browser` | `chrome` | OpenBrowser.Browser |
   | `Username` | *(boş, maskeli)* | Login.Username → boşsa ortam değişkeni |
   | `Password` | *(boş, maskeli)* | Login.Password → boşsa ortam değişkeni |
   | `ProductSku` | `FRH-KOLA-330K` | CatalogSearch, AddToCart, UpdateCartQuantity, ValidateOrderSummary, RemoveTestProduct |
   | `CasePrice` | `432.00` | CatalogSearch.ExpectedCasePrice, ValidateOrderSummary.UnitPrice |
   | `CampaignTiers` | `50:5;100:8` | ValidateOrderSummary.CampaignTiers |
   | `VatPercent` | `20` | ValidateOrderSummary.VatPercent |

6. **Veri bağlama** (smart folder → *Data binding*): `Quantity` sütunu UpdateCartQuantity.Quantity ve
   ValidateOrderSummary.Quantity değişkenlerine bağlı. `Step` ve `Expected*` sütunları
   ValidateOrderSummary'deki aynı adlı değişkenlere bağlı. Studio, "Include file" seçili olduğu için CSV'yi
   proje klasörüne alır: [BayiPortali/TC_HES_003_quantities.csv](BayiPortali/TC_HES_003_quantities.csv).

## 5. Şifre ve tarayıcı hazırlığı

Hesap bilgileri kodda, `.rxtst` dosyasında, raporda ve Git'te **yer almaz**. Demo hesabında şifre
kullanıcı adıyla aynı. Bu yüzden kullanıcı adı da şifre gibi gizli tutuluyor. Login modülü ikisini
`Username` / `Password` parametrelerinden, bunlar boşsa kullanıcı ortam değişkenlerinden okur:

| Ortam değişkeni | Değer |
|---|---|
| `BAYI_PORTAL_USERNAME` | Rehberde verilen demo kullanıcı adı |
| `BAYI_PORTAL_PASSWORD` | Rehberde verilen demo şifresi |

- **Önerilen:** Windows → "Hesabınız için ortam değişkenlerini düzenleyin" → Yeni. Bu yol komut geçmişine
  iz bırakmaz. Sonra Ranorex Studio'yu yeniden başlatın.
- `setx ...` ya da `/param:Password=...` da çalışır, ancak değeri komut geçmişine yazar.

Login modülü alanları tuş basımıyla değil *Set value* ile doldurur. Bu yüzden raporda tuş dizisi
görünmez. Rapora yalnızca "Demo hesabıyla giriş yapılıyor" yazılır. Teslim edilen 4 raporda kullanıcı
adının hiç geçmediği taranarak doğrulandı.

**Chrome şifre kaydetme balonu:** Girişten sonra Chrome "Şifre kaydedilsin mi?" balonu açıyor. Bu balon
sağ üstteki Sepet linkinin ve kullanıcı menüsünün üstünü kapatıyor (bkz. §8). Test makinesinde bir kez elle
giriş yapıp balonda **"Hiçbir zaman"** seçilmeli. Bu ayar yalnızca bu site için geçerli. Kod ayrıca girişten sonra Esc'e basıyor ve
bir tıklama sonuç vermezse Esc + bir kez daha tıklıyor. Ancak balon Esc ile her zaman kapanmıyor.

## 6. Çalıştırma ve kanıt

Studio'da *RUN* düğmesi ya da derlenmiş exe ile. Koşular şu komutla yapıldı:

```powershell
cd ranorex\BayiPortali\bin\Debug
.\BayiPortali.exe /rc:TestRun /rf:<rapor klasörü>\TC_HES_003.rxlog /zr /ju
```

- `/zr`: tek dosyalık `.rxzlog` paket.
- `/ju`: JUnit XML.
- Deneme lisansında exe her açılışta "Welcome to Ranorex Studio evaluation" penceresini gösterir. Pencere elle *Continue* ile geçilir.
- Koşu sırasında Ranorex gerçek fare ve klavyeyi kullanır, bilgisayara dokunulmamalı.

Her rapor klasöründe şunlar var:
- `TC_HES_003.rxlog`: tarayıcıda açılır.
- `TC_HES_003.rxzlog`: Ranorex'te açılır.
- `TC_HES_003.rxlog.junit.xml`.
- Her adım için Sipariş özeti panelinin ekran görüntüsü (`images_*`).

**Bilerek bozulmuş koşu (run-3):** CSV'de Adım 4'ün `ExpectedTotal` değeri geçici olarak `24625.00`
yapıldı. Sonuç beklendiği gibi:

| Doğrulama | Sonuç |
|---|---|
| `Veri: genel toplam - tabloda 24.625,00 ₺, bağımsız hesapta 24.624,00 ₺` | ❌ FAIL → test verisindeki hatayı yakaladı |
| `Genel toplam - beklenen 24.625,00 ₺, ekranda 24.624,00 ₺` | ❌ FAIL |
| Adım 4'ün diğer UI alanları ve ipuçları, Adım 3'ün tamamı (toplam 40 doğrulama) | ✅ PASS |
| Adım 5 | Atlandı. Smart folder ilk hatada duruyor |
| Teardown: ürün silindi, rozet 0, çıkış | ✅ PASS → sepet temiz kaldı |

Değer `24624.00`'a geri alınıp run-4 koşuldu.

## 7. Sonuç tablosu

| Adım | Beklenen | Manuel/MCP (2026-12-22) | Ranorex run-1 | run-2 | run-3 (bozuk veri) | run-4 |
|---|---|---|---|---|---|---|
| 1 Giriş | Dashboard, Ürünler menüsü | PASS | PASS | PASS | PASS | PASS |
| ön koşul | Sepet boş | PASS | PASS | PASS | PASS | PASS |
| 2 Ara + ekle | Doğru ürün, 432,00 ₺, rozet 1, "Sepette: 1 kasa" | PASS | PASS | PASS | PASS | PASS |
| 3 49 kasa | İndirim 0,00. Net 21.168,00. KDV 4.233,60. Genel 25.401,60. "1 kasa daha…" | PASS | PASS | PASS | PASS | PASS |
| 4 50 kasa | -1.080,00. Net 20.520,00. KDV 4.104,00. Genel 24.624,00. %5 ipucu kalkar | PASS | PASS | PASS | **FAIL (beklenen)** | PASS |
| 5 Tekrar 49 | İndirim kalkar, ipucu geri gelir | PASS | PASS | PASS | atlandı | PASS |
| 6 Temizlik | Ürün sepette kalmaz, çıkış, sipariş yok | PASS | PASS | PASS | PASS | PASS |

## 8. Karşılaşılan sorunlar ve çözümler

Solution dosyaları (`.rxsln`, `.csproj`, `.rxrep`, `.rxtst`), Ranorex 13.1'in örnek projeleri
(`D:\Samples`) baz alınarak üretildi ve MSBuild ile derlendi. Studio'da açılıp koşulana kadar şu sorunlar
çıktı ve çözüldü:

| Sorun | Belirti | Çözüm |
|---|---|---|
| Suite yapısı | "Only nodes of type TestCaseNode… are supported" | Modüller doğrudan suite altındaydı. Parametreleri tutan bir kök test case eklendi |
| Dosya sürümü | Studio "newer file version (13.0.0)" uyarısıyla açmadı | `.rxsln` dosyasına `13.1.0` yazılmıştı. Studio'nun kendi biçimi `13.0.0`. Ayar dosyası da Studio'nun ürettiğiyle değiştirildi |
| Chrome şifre balonu | Temizlikte "Sepete Git" bulunamadı, çıkış yapılamadı | Balon sağ üstteki Sepet linki ve kullanıcı menüsünün üstünü kapatıyordu. "Hiçbir zaman" (§5), Esc ve tekrar tıklama |
| İki portal sekmesi | Ranorex, kullanıcının açık sekmesiyle testin sekmesini karıştırdı | OpenBrowser artık portal açıksa duruyor ve yeni pencere açıyor. Çıkış ve kapatma yalnızca testin açtığı pencerede çalışıyor |
| `InnerText` boş | "Sepette: 1 kasa" ekranda vardı ama boş okundu | Metin alt elementlerdeydi. Boş gelirse iç HTML'den okunuyor |
| Veri bağlama | `Parameter 'Quantity' does not exist` | CSV bağlamaları smart folder'ın id'sine bağlanmıştı. Ranorex örneklerindeki gibi veri kaynağının id'si yazıldı |
| Gizlilik | Tam ekran "tracing" görüntülerinde kişisel sekmeler, yer imleri ve e-posta göründü | Tracing ekran görüntüleri kapatıldı. Yalnızca sayfa ya da panel alanının görüntüsü alınıyor. Bu ilk denemelerin raporları teslime konmadı |
| Ranorex durum penceresi | "RUN STATUS" penceresi panel görüntüsünde ipucunun üstünü kapattı | Ekran görüntüsü alınırken pencere kısa süre gizleniyor. Teslimdeki tüm raporlar bu düzeltmeden sonra |

**Dürüst notlar**
- Demo şifresinin kullanıcı adıyla aynı olduğu sonradan fark edildi. İlk tamamlanan 4 raporda kullanıcı adı
  (yani pratikte şifre) yazıyordu. Bu raporlar teslime konmadı. Kullanıcı adı da ortam değişkenine alındı ve
  4 koşu (2 pass, fail, fix) yeniden yapıldı. Teslimdeki raporlar bu yeni koşulardan.
- Bu sorunlar çözülene kadar 4 deneme koşusu yapıldı, bunlar başarısız oldu. Raporları kişisel bilgi
  içerdiği ya da hata kodla ilgili olduğu için teslim klasörüne konmadı. Yukarıdaki tabloda anlatıldılar.
  İlk denemede temizlik adımı şifre balonu yüzünden çalışamadı ve test ürünü sepette kaldı. Ürün daha
  sonra elle, yalnızca o satır silinerek kaldırıldı. Sonraki koşuda ön koşul kontrolü sepeti dolu görüp
  testi durdurdu, sepete dokunmadı.
- Smart folder bir iterasyonda hata olunca kalan iterasyonları atlıyor (run-3'te Adım 5). Bu Ranorex'in
  varsayılan davranışı, teardown yine çalışıyor.
- Ranorex raporlarına otomatik olarak Windows kullanıcı adı, bilgisayar adı ve yerel dosya yolları yazılıyor.
- Demo hesabı paylaşımlı. Başka biri aynı anda test ederse sepet dolu olabilir. Bu durumda test bilinçli
  olarak ön koşulda durur.
