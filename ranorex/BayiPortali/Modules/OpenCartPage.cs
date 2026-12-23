/*
 * Sepet sayfasını (/cart) açar.
 *
 * MCP keşfi: Üst bardaki "Sepet" linki önce bir yan panel (cart-drawer) açar; adet "Güncelle" butonu
 * yalnızca sepet SAYFASINDA var. Bu yüzden panelden "Sepete Git" ile sayfaya geçilir.
 * Temizlik modülü de bu modülü kullanır (test hangi sayfada kalmış olursa olsun sepete dönebilmek için).
 */
using Ranorex;
using Ranorex.Core;
using Ranorex.Core.Testing;
using BayiPortali.Shared;

namespace BayiPortali.Modules
{
    [TestModule("3ECEACC3-234C-4924-AF7E-DB0E7C4ACA09", ModuleType.UserCode, 1)]
    public class OpenCartPage : ITestModule
    {
        public OpenCartPage()
        {
        }

        void ITestModule.Run()
        {
            PortalUi.ApplyModuleDefaults();
            Open();
            Validate.IsTrue(BayiPortaliRepository.Instance.Portal.Self.PageUrl.EndsWith("/cart"), "Sepet sayfası açıldı");
        }

        /// <summary>Başka modüllerden de çağrılabilen asıl işlem.</summary>
        public static void Open()
        {
            BayiPortaliRepository repo = BayiPortaliRepository.Instance;
            if (repo.Portal.Self.PageUrl.EndsWith("/cart")) return;

            PortalUi.ClickAndWaitVisible(repo.Portal.Navigation.CartLinkInfo,
                repo.Portal.Navigation.CartDrawerViewCartLinkInfo, "Sepet panelindeki 'Sepete Git' linki");
            repo.Portal.Navigation.CartDrawerViewCartLink.Click();

            PortalUi.WaitUntil(() => repo.Portal.Self.PageUrl.EndsWith("/cart")
                                     && repo.Portal.Navigation.PageTitleInfo.Exists(Duration.FromMilliseconds(0))
                                     && PortalUi.Text(repo.Portal.Navigation.PageTitleInfo) == "Sepetim",
                "Sepet sayfası (/cart, başlık 'Sepetim') açılmalı",
                () => repo.Portal.Self.PageUrl);
        }
    }
}
