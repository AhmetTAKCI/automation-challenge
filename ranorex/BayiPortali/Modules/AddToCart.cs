/*
 * Adım 2b — Aranan ürünü sepete ekler; sepet rozetinin ve kart üzerindeki "Sepette: 1 kasa" etiketinin
 * güncellendiğini bekler/doğrular.
 */
using Ranorex;
using Ranorex.Core;
using Ranorex.Core.Testing;
using BayiPortali.Shared;

namespace BayiPortali.Modules
{
    [TestModule("FAA2EC77-32B7-4060-8B45-4E4EF34048B5", ModuleType.UserCode, 1)]
    public class AddToCart : ITestModule
    {
        public AddToCart()
        {
        }

        string _productSku = "FRH-KOLA-330K";
        [TestVariable("ADC5941F-4147-4415-BADC-66E6642A76F1")]
        public string ProductSku
        {
            get { return _productSku; }
            set { _productSku = value; }
        }

        void ITestModule.Run()
        {
            PortalUi.ApplyModuleDefaults();
            BayiPortaliRepository repo = BayiPortaliRepository.Instance;
            repo.ProductSku = ProductSku;

            repo.Portal.Catalog.ProductCard.AddToCartButton.Click();

            // Tıklamadan HEMEN sonra işaretlenir: aşağıdaki bekleme zaman aşımına düşse bile ürün eklenmiş
            // olabilir; temizlik modülü satır gerçekten varsa siler, yoksa dokunmaz.
            TestRunState.ProductAddedByThisRun = true;

            PortalUi.WaitUntil(
                () => PortalUi.TextOrNull(repo.Portal.Navigation.CartBadgeInfo) == "1"
                      && PortalUi.TextOrNull(repo.Portal.Catalog.ProductCard.InCartLabelInfo) == "Sepette: 1 kasa",
                "Ürün sepete eklenmeli (rozet 1, 'Sepette: 1 kasa')",
                () => "rozet=" + PortalUi.TextOrNull(repo.Portal.Navigation.CartBadgeInfo)
                      + ", etiket=" + PortalUi.TextOrNull(repo.Portal.Catalog.ProductCard.InCartLabelInfo));

            Validate.AreEqual(PortalUi.Text(repo.Portal.Navigation.CartBadgeInfo), "1", "Sepet rozeti 1 gösterir");
            Validate.AreEqual(PortalUi.Text(repo.Portal.Catalog.ProductCard.InCartLabelInfo), "Sepette: 1 kasa",
                "Ürün kartında sepet adedi");
        }
    }
}
