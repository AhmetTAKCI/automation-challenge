/*
 * Adım 1 — Portala giriş yapar ve dashboard'un açıldığını doğrular.
 *
 * Hesap bilgisi güvenliği:
 *   - Kullanıcı adı ve şifre koda, test suite dosyasına, rapora veya Git'e YAZILMAZ.
 *     (Demo hesabında şifre kullanıcı adıyla aynı olduğu için kullanıcı adı da gizli tutulur.)
 *   - Username / Password değişkenleri boş bırakılırsa BAYI_PORTAL_USERNAME / BAYI_PORTAL_PASSWORD
 *     ortam değişkenlerinden okunur.
 *   - Alanlar tuş basımıyla değil "Set value" ile doldurulur → rapora tuş dizisi düşmez.
 */
using System;
using Ranorex;
using Ranorex.Core;
using Ranorex.Core.Testing;
using BayiPortali.Shared;

namespace BayiPortali.Modules
{
    [TestModule("B90B6243-725C-4917-979B-CE051D4E6CF0", ModuleType.UserCode, 1)]
    public class Login : ITestModule
    {
        public const string UsernameEnvVar = "BAYI_PORTAL_USERNAME";
        public const string PasswordEnvVar = "BAYI_PORTAL_PASSWORD";

        public Login()
        {
            // Ranorex parametresiz constructor ister.
        }

        string _username = "";
        [TestVariable("53752647-E06A-40AF-AF72-7B919B174960")]
        public string Username
        {
            get { return _username; }
            set { _username = value; }
        }

        string _password = "";
        [TestVariable("6073B880-5135-403B-8BC0-0F944E13079C")]
        public string Password
        {
            get { return _password; }
            set { _password = value; }
        }

        void ITestModule.Run()
        {
            PortalUi.ApplyModuleDefaults();
            BayiPortaliRepository repo = BayiPortaliRepository.Instance;

            string username = Resolve(Username, UsernameEnvVar, "Kullanıcı adı");
            string password = Resolve(Password, PasswordEnvVar, "Şifre");

            // Bilinen başlangıç durumu: önceki (yarıda kalmış) bir koşudan açık oturum kaldıysa giriş sayfası
            // yerine dashboard açılır. Bu durumda önce çıkış yapılır; çerezler silinmez.
            PortalUi.WaitUntil(
                () => repo.Portal.Login.LoginFormInfo.Exists(Duration.FromMilliseconds(0))
                      || repo.Portal.Navigation.UserMenuInfo.Exists(Duration.FromMilliseconds(0)),
                "Giriş formu veya açık oturum görünmeli");
            if (!repo.Portal.Login.LoginFormInfo.Exists(Duration.FromMilliseconds(0)))
            {
                Report.Warn("Giriş", "Önceki koşudan açık oturum bulundu; temiz başlangıç için önce çıkış yapılıyor.");
                Logout.PerformLogout();
            }

            repo.Portal.Login.UsernameInput.Element.SetAttributeValue("Value", username);
            repo.Portal.Login.PasswordInput.Element.SetAttributeValue("Value", password);
            Report.Info("Giriş", "Demo hesabıyla giriş yapılıyor (kullanıcı adı ve şifre rapora yazılmaz).");

            repo.Portal.Login.LoginButton.Click();

            // Beklenen: Dashboard açılır; Ürünler menüsü görünür.
            PortalUi.WaitUntilVisible(repo.Portal.Navigation.ProductsMenuInfo, "Ürünler menüsü");
            Validate.IsTrue(repo.Portal.Self.PageUrl.Contains("/dashboard"),
                "Giriş sonrası dashboard açılmalı. URL: " + repo.Portal.Self.PageUrl);
            Validate.IsTrue(repo.Portal.Navigation.ProductsMenu.Visible, "Dashboard'da Ürünler menüsü görünür olmalı.");

            // Chrome girişten sonra "Şifre kaydedilsin mi?" balonu açabilir; sağ üstteki Sepet ve kullanıcı
            // menüsünün üstünü kapatır. Esc ile kapatılır (şifre kaydedilmez). Balon yoksa Esc sayfada etkisizdir.
            Keyboard.Press("{Escape}");
        }

        /// <summary>Parametre doluysa onu, boşsa ortam değişkenini döndürür. İkisi de yoksa açık mesajla durur.</summary>
        private static string Resolve(string parameterValue, string envVar, string label)
        {
            string value = string.IsNullOrEmpty(parameterValue)
                ? Environment.GetEnvironmentVariable(envVar)
                : parameterValue;

            if (string.IsNullOrEmpty(value))
            {
                throw new RanorexException(label + " bulunamadı. " + envVar + " ortam değişkenini tanımlayın "
                    + "veya parametreyi çalıştırma anında verin (README §5).");
            }
            return value;
        }
    }
}
