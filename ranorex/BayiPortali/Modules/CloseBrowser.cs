/*
 * Teardown — Yalnızca testin açtığı portal sekmesini/penceresini kapatır.
 * (Host.CloseApplication tüm tarayıcı sürecini kapatabilirdi; kullanıcının diğer sekmeleri korunur.)
 */
using Ranorex;
using Ranorex.Core;
using Ranorex.Core.Testing;
using BayiPortali.Shared;

namespace BayiPortali.Modules
{
    [TestModule("51C3E7E4-C2F8-4582-98B0-3897715586DC", ModuleType.UserCode, 1)]
    public class CloseBrowser : ITestModule
    {
        public CloseBrowser()
        {
        }

        void ITestModule.Run()
        {
            PortalUi.ApplyModuleDefaults();
            BayiPortaliRepository repo = BayiPortaliRepository.Instance;

            if (!TestRunState.BrowserOpenedByThisRun)
            {
                Report.Info("Tarayıcı", "Bu koşu tarayıcı açmadı; hiçbir sekme kapatılmadı.");
                return;
            }

            if (!repo.Portal.SelfInfo.Exists(Duration.FromMilliseconds(2000)))
            {
                Report.Info("Tarayıcı", "Portal sekmesi zaten kapalı.");
                return;
            }

            repo.Portal.Self.Close();
            Report.Info("Tarayıcı", "Portal sekmesi kapatıldı.");
        }
    }
}
