/*
 * Setup — Tarayıcıyı portalın giriş adresinde, tam ekran açar.
 *
 * Bayraklar bilinçli seçildi:
 *   - killExisting = false : Kullanıcının açık tarayıcı pencereleri kapatılmaz.
 *   - maximized    = true  : Dar pencerede portalın kenar menüsü gizleniyor (MCP keşfi, 929 px).
 *   - clearCookies = false : Bu bayrak kişisel profildeki TÜM sitelerin çerezlerini siler. Temiz başlangıç
 *                            bunun yerine Login modülünde sağlanır (açık oturum varsa önce çıkış yapılır).
 *   - instrument   = true  : Ranorex web eklentisi tarayıcıda etkin olsun.
 */
using Ranorex;
using Ranorex.Core;
using Ranorex.Core.Testing;
using BayiPortali.Shared;

namespace BayiPortali.Modules
{
    [TestModule("092115DC-A29A-4BC5-99DF-A57F7C29142E", ModuleType.UserCode, 1)]
    public class OpenBrowser : ITestModule
    {
        public OpenBrowser()
        {
        }

        string _baseUrl = "https://51.20.162.251/login";
        [TestVariable("F146CFBA-5BA5-4CB0-9E77-BC71664ED779")]
        public string BaseUrl
        {
            get { return _baseUrl; }
            set { _baseUrl = value; }
        }

        string _browser = "chrome";
        /// <summary>"chrome", "edgechromium", "firefox" ...</summary>
        [TestVariable("F8B58C30-1D63-45F2-BEED-1891A870E19F")]
        public string Browser
        {
            get { return _browser; }
            set { _browser = value; }
        }

        void ITestModule.Run()
        {
            PortalUi.ApplyModuleDefaults();
            BayiPortaliRepository repo = BayiPortaliRepository.Instance;

            TestRunState.BrowserOpenedByThisRun = false;

            // Repository kökü portal alan adına göre bulunur. Başka bir sekmede portal zaten açıksa Ranorex iki
            // sekmeyi karıştırabilir; bu yüzden test durur. Açık sekmeye dokunulmaz, kapatılmaz.
            if (repo.Portal.SelfInfo.Exists(Duration.FromMilliseconds(1000)))
            {
                throw new RanorexException("Portal zaten açık bir tarayıcı sekmesinde. Yanlış sekmede çalışmamak için "
                    + "test durduruldu. Açık portal sekmelerini kapatıp tekrar çalıştırın.");
            }

            Report.Info("Tarayıcı", BaseUrl + " adresi " + Browser + " ile yeni pencerede açılıyor (maximized).");
            Host.Current.OpenBrowser(BaseUrl, Browser, "--new-window",
                false,  // killExisting
                true,   // maximized
                false,  // clearCache
                false,  // clearCodeCache
                false,  // clearServiceWorker
                false,  // incognitoMode
                false,  // clearCookies
                true);  // instrument
            TestRunState.BrowserOpenedByThisRun = true;

            repo.Portal.SelfInfo.WaitForExists(PortalUi.DefaultTimeoutMs);
            repo.Portal.Self.WaitForDocumentLoaded(Duration.FromMilliseconds(PortalUi.DefaultTimeoutMs));
        }
    }
}
