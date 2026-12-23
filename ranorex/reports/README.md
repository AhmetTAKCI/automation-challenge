# Ranorex raporları: TC_HES_003_TierDiscount

| Klasör | Sonuç | Açıklama |
|---|---|---|
| `run-1-pass/` | ✅ Success, 57/57 doğrulama | 1. bağımsız başarılı koşu |
| `run-2-pass/` | ✅ Success, 57/57 doğrulama | 2. bağımsız başarılı koşu |
| `run-3-intentional-fail/` | ❌ Failed (beklenen) | CSV'de Adım 4'ün `ExpectedTotal` değeri 24625.00 yapıldı. "Veri: genel toplam" ve "Genel toplam" doğrulamaları FAIL (40 PASS / 2 FAIL), teardown sepeti temizledi |
| `run-4-pass-after-fix/` | ✅ Success, 57/57 doğrulama | Değer 24624.00'a geri alındıktan sonraki koşu |

Her klasörde şunlar var:
- `TC_HES_003.rxlog`: tarayıcıda açılır. Yanındaki `.rxlog.data`, `RanorexReport.*` ve `images_*` gerekli.
- `TC_HES_003.rxzlog`: tek dosyalık paket, Ranorex Studio ya da Report Viewer ile açılır.
- `TC_HES_003.rxlog.junit.xml`: JUnit çıktısı.

Ekran görüntüleri yalnızca sipariş özeti panelini (ya da hata anında portal sayfasını) içerir. Tam ekran
görüntüsü alınmaz. Ayrıntılar için bkz. [../README.md](../README.md) §6–§8.
