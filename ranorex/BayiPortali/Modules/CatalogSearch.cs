/*
 * Adım 2a — Ürünler sayfasında ürün kodunu arar; doğru ürünün ve kasa fiyatının görüldüğünü doğrular.
 *
 * Repository'deki ProductCard klasörü $ProductSku değişkeniyle bulunur:
 *   .//article[@data-sku=$ProductSku]
 * Böylece farklı bir ürün için aynı modül yalnızca veri değiştirilerek kullanılabilir.
 */
using Ranorex;
using Ranorex.Core;
using Ranorex.Core.Testing;
using BayiPortali.Shared;

namespace BayiPortali.Modules
{
    [TestModule("771800B1-E229-40D2-9943-96AB138BADF6", ModuleType.UserCode, 1)]
    public class CatalogSearch : ITestModule
    {
        public CatalogSearch()
        {
        }

        string _productSku = "FRH-KOLA-330K";
        [TestVariable("D47188CF-8E61-444D-9883-DF771088E2F4")]
        public string ProductSku
        {
            get { return _productSku; }
            set { _productSku = value; }
        }

        /// <summary>Kültürden bağımsız sayı: "432.00"</summary>
        string _expectedCasePrice = "432.00";
        [TestVariable("2EFE826E-BD8A-4E90-B324-69917CA98C34")]
        public string ExpectedCasePrice
        {
            get { return _expectedCasePrice; }
            set { _expectedCasePrice = value; }
        }

        void ITestModule.Run()
        {
            PortalUi.ApplyModuleDefaults();
            BayiPortaliRepository repo = BayiPortaliRepository.Instance;
            repo.ProductSku = ProductSku;

            repo.Portal.Navigation.ProductsMenu.Click();
            repo.Portal.Catalog.SearchInputInfo.WaitForExists(PortalUi.DefaultTimeoutMs);

            repo.Portal.Catalog.SearchInput.Click();
            repo.Portal.Catalog.SearchInput.PressKeys("{LControlKey down}{Akey}{LControlKey up}" + ProductSku + "{Return}");

            // Arama öncesi ilk sayfada da aynı ürün kartı görünebilir; bu yüzden sonuç sayısının
            // "1 ürün" olmasını da bekliyoruz (filtre gerçekten uygulandı).
            PortalUi.WaitUntil(
                () => PortalUi.TextOrNull(repo.Portal.Catalog.ResultCountInfo) == "1 ürün"
                      && repo.Portal.Catalog.ProductCard.SelfInfo.Exists(Duration.FromMilliseconds(0)),
                "Arama sonucu yalnızca " + ProductSku + " olmalı",
                () => PortalUi.TextOrNull(repo.Portal.Catalog.ResultCountInfo));

            Validate.AreEqual(PortalUi.Text(repo.Portal.Catalog.ProductCard.SkuInfo), ProductSku,
                "Doğru ürün görünür: SKU " + ProductSku);

            string priceText = PortalUi.Text(repo.Portal.Catalog.ProductCard.CasePriceInfo);
            decimal expected = TurkishMoney.ParseInvariant(ExpectedCasePrice);
            Validate.AreEqual(TurkishMoney.Parse(priceText), expected,
                "Kasa fiyatı - beklenen " + TurkishMoney.Format(expected) + ", ekranda " + priceText);

            Report.Info("Ürün", PortalUi.Text(repo.Portal.Catalog.ProductCard.NameInfo) + " | " + priceText);
        }
    }
}
