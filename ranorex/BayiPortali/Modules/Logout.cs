/*
 * Adım 6b (Teardown) — Kullanıcı menüsünden çıkış yapar ve giriş ekranına dönüldüğünü doğrular.
 * "Çıkış Yap" butonu menü açılana kadar DOM'da gizli durur → görünür olması beklenir.
 */
using Ranorex;
using Ranorex.Core;
using Ranorex.Core.Testing;
using BayiPortali.Shared;

namespace BayiPortali.Modules
{
    [TestModule("67572EC3-5766-4533-8DB7-71F6360048DF", ModuleType.UserCode, 1)]
    public class Logout : ITestModule
    {
        public Logout()
        {
        }

        void ITestModule.Run()
        {
            PortalUi.ApplyModuleDefaults();
            BayiPortaliRepository repo = BayiPortaliRepository.Instance;

            if (!TestRunState.BrowserOpenedByThisRun)
            {
                Report.Info("Çıkış", "Bu koşu tarayıcı açmadı; çıkış adımı atlandı.");
                return;
            }

            if (repo.Portal.Login.LoginFormInfo.Exists(Duration.FromMilliseconds(0)))
            {
                Report.Info("Çıkış", "Zaten giriş ekranında; oturum açık değil.");
                return;
            }

            PerformLogout();
            Validate.IsTrue(repo.Portal.Self.PageUrl.EndsWith("/login"), "Çıkış yapıldı; giriş ekranı açık");
        }

        /// <summary>Kullanıcı menüsü → Çıkış Yap → giriş formu. Login modülü de (açık oturum kaldıysa) kullanır.</summary>
        public static void PerformLogout()
        {
            BayiPortaliRepository repo = BayiPortaliRepository.Instance;
            PortalUi.ClickAndWaitVisible(repo.Portal.Navigation.UserMenuInfo, repo.Portal.Navigation.LogoutButtonInfo,
                "Çıkış Yap butonu");
            repo.Portal.Navigation.LogoutButton.Click();
            // WaitUntil: zaman aşımında sayfanın ekran görüntüsü rapora eklenir (örn. üstte bir tarayıcı balonu varsa görünür).
            PortalUi.WaitUntil(() => repo.Portal.Login.LoginFormInfo.Exists(Duration.FromMilliseconds(0)),
                "Çıkış sonrası giriş formu görünmeli", () => repo.Portal.Self.PageUrl);
        }
    }
}
