/*
 * Adım 6a (Teardown) — YALNIZCA bu koşunun eklediği test ürününü sepetten çıkarır.
 *
 * - Test Case'in Teardown bölümünde durur → doğrulama başarısız olsa bile çalışır.
 * - "Sepeti Boşalt" KULLANILMAZ (paylaşılan hesapta başkasının ürünleri silinmesin diye).
 * - Koşu ürün eklemeden durduysa (örn. sepet başta doluydu) hiçbir şey yapmaz.
 * - Sipariş oluşturulmaz: "Siparişi Tamamla" butonuna hiçbir modül tıklamaz.
 */
using Ranorex;
using Ranorex.Core;
using Ranorex.Core.Testing;
using BayiPortali.Shared;

namespace BayiPortali.Modules
{
    [TestModule("C7A77B2C-E881-48BC-9C67-1272F4EA7A7A", ModuleType.UserCode, 1)]
    public class RemoveTestProduct : ITestModule
    {
        public RemoveTestProduct()
        {
        }

        string _productSku = "FRH-KOLA-330K";
        [TestVariable("44F587C1-C054-4EC9-8206-544321FA134E")]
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

            if (!TestRunState.ProductAddedByThisRun)
            {
                Report.Info("Temizlik", "Bu koşu sepete ürün eklemedi; sepete dokunulmadı.");
                return;
            }

            OpenCartPage.Open();

            if (!repo.Portal.Cart.CartRow.SelfInfo.Exists(Duration.FromMilliseconds(2000)))
            {
                Report.Warn("Temizlik", ProductSku + " sepette bulunamadı; silinecek bir şey yok.");
                TestRunState.ProductAddedByThisRun = false;
                return;
            }

            repo.Portal.Cart.CartRow.RemoveButton.Click();
            repo.Portal.Cart.CartRow.SelfInfo.WaitForNotExists(PortalUi.DefaultTimeoutMs);
            TestRunState.ProductAddedByThisRun = false;

            Validate.NotExists(repo.Portal.Cart.CartRow.SelfInfo, "Test ürünü sepette kalmadı: " + ProductSku);
            // Başlangıçta sepetin boş olduğu VerifyCartIsEmpty ile garanti edildiği için rozet 0'a dönmeli.
            PortalUi.WaitUntil(() => PortalUi.TextOrNull(repo.Portal.Navigation.CartBadgeInfo) == "0",
                "Sepet rozeti 0 olmalı", () => PortalUi.TextOrNull(repo.Portal.Navigation.CartBadgeInfo));
            Validate.AreEqual(PortalUi.Text(repo.Portal.Navigation.CartBadgeInfo), "0", "Sepet başlangıç durumuna (boş) döndü");
        }
    }
}
