/*
 * Ön koşul kontrolü — Teste boş sepetle başlanmalı.
 *
 * Demo hesabı paylaşımlı. Sepette ürün varsa bu başka bir kullanıcıya ait olabilir: test burada
 * DURUR ve sepete hiç dokunmaz ("Sepeti Boşalt" kesinlikle kullanılmaz). Temizlik modülü de
 * TestRunState sayesinde hiçbir şey silmez.
 */
using Ranorex;
using Ranorex.Core;
using Ranorex.Core.Testing;
using BayiPortali.Shared;

namespace BayiPortali.Modules
{
    [TestModule("EBC35844-ED42-4167-B8A8-BDEDF9ECB69D", ModuleType.UserCode, 1)]
    public class VerifyCartIsEmpty : ITestModule
    {
        public VerifyCartIsEmpty()
        {
        }

        void ITestModule.Run()
        {
            PortalUi.ApplyModuleDefaults();
            BayiPortaliRepository repo = BayiPortaliRepository.Instance;
            TestRunState.ProductAddedByThisRun = false;

            repo.Portal.Navigation.CartBadgeInfo.WaitForExists(PortalUi.DefaultTimeoutMs);
            string count = PortalUi.Text(repo.Portal.Navigation.CartBadgeInfo);

            if (count != "0")
            {
                throw new ValidationException("Başlangıç sepeti boş değil (rozet: " + count + "). Paylaşılan hesapta başka "
                    + "bir kullanıcının sepeti olabilir; test durduruldu ve sepete dokunulmadı. Boş ve size ayrılmış "
                    + "bir test oturumu isteyin.");
            }

            Validate.AreEqual(count, "0", "Ön koşul: sepet boş (rozet 0)");
        }
    }
}
