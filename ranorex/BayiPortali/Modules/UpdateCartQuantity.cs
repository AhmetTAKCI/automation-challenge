/*
 * Adım 3/4/5 — Sepet satırındaki kasa adedini Quantity parametresine günceller.
 *
 * Aynı modül 49 → 50 → 49 için tekrar kullanılır: Quantity değeri veri kaynağından
 * (TestData/TC_HES_003_quantities.csv) bağlanır. Adımları ayrı ayrı kaydetmek yerine tek modül.
 *
 * Bekleme: "Güncelle" formu sayfayı yeniden yükler. Sabit süre yerine sayfadaki
 * "1 ürün · 50 kasa" özetinin ve input değerinin yeni adede geçmesi beklenir.
 */
using Ranorex;
using Ranorex.Core;
using Ranorex.Core.Testing;
using BayiPortali.Shared;

namespace BayiPortali.Modules
{
    [TestModule("61D7451A-73C2-473E-8F5F-D12E86893037", ModuleType.UserCode, 1)]
    public class UpdateCartQuantity : ITestModule
    {
        public UpdateCartQuantity()
        {
        }

        string _productSku = "FRH-KOLA-330K";
        [TestVariable("6EBC574C-B150-4964-AE3A-3FBE210934C1")]
        public string ProductSku
        {
            get { return _productSku; }
            set { _productSku = value; }
        }

        string _quantity = "49";
        [TestVariable("C03EF522-6224-4EA4-8063-3162310B70EC")]
        public string Quantity
        {
            get { return _quantity; }
            set { _quantity = value; }
        }

        void ITestModule.Run()
        {
            PortalUi.ApplyModuleDefaults();
            BayiPortaliRepository repo = BayiPortaliRepository.Instance;
            repo.ProductSku = ProductSku;

            repo.Portal.Cart.CartRow.SelfInfo.WaitForExists(PortalUi.DefaultTimeoutMs);

            repo.Portal.Cart.CartRow.QuantityInput.Click();
            repo.Portal.Cart.CartRow.QuantityInput.PressKeys("{LControlKey down}{Akey}{LControlKey up}" + Quantity);
            repo.Portal.Cart.CartRow.UpdateButton.Click();

            string expectedCount = "· " + Quantity + " kasa";
            PortalUi.WaitUntil(
                () => (PortalUi.TextOrNull(repo.Portal.Cart.ItemCountInfo) ?? "").EndsWith(expectedCount)
                      && PortalUi.Value(repo.Portal.Cart.CartRow.QuantityInputInfo) == Quantity,
                "Sepet " + Quantity + " kasaya güncellenmeli",
                () => PortalUi.TextOrNull(repo.Portal.Cart.ItemCountInfo));

            Report.Info("Sepet", ProductSku + " adedi " + Quantity + " kasa olarak güncellendi.");
        }
    }
}
