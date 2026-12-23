/*
 * Modüllerin ortak kullandığı küçük UI yardımcıları.
 * Locator burada YOK: tüm elementler Repository'den (BayiPortaliRepository) RepoItemInfo olarak gelir.
 */
using System;
using System.Diagnostics;
using System.Net;
using System.Text.RegularExpressions;
using Ranorex;
using Ranorex.Core;
using Ranorex.Core.Repository;

namespace BayiPortali.Shared
{
    public static class PortalUi
    {
        /// <summary>Sayfa yükleme / güncelleme sonrası beklemeler için varsayılan üst sınır.</summary>
        public const int DefaultTimeoutMs = 30000;

        /// <summary>Ranorex code modül şablonundaki varsayılan hız ayarları (her modülün başında çağrılır).</summary>
        public static void ApplyModuleDefaults()
        {
            Mouse.DefaultMoveTime = 300;
            Keyboard.DefaultKeyPressTime = 20;
            Delay.SpeedFactor = 1.0;
        }

        /// <summary>Element sayfada var VE görünür olana kadar bekler (örn. açılır menüdeki Çıkış Yap).</summary>
        public static void WaitUntilVisible(RepoItemInfo info, string description, int timeoutMs = DefaultTimeoutMs)
        {
            WaitUntil(() => IsVisible(info), description + " görünür olmalı", null, timeoutMs);
        }

        /// <summary>
        /// Tıklar ve sonucun (açılan panel/menü öğesi) görünmesini bekler. 5 sn içinde görünmezse üstte bir
        /// tarayıcı balonu olabileceği için Esc'e basıp bir kez daha tıklar; sonra normal süre kadar bekler.
        /// </summary>
        public static void ClickAndWaitVisible(RepoItemInfo target, RepoItemInfo expected, string description)
        {
            target.CreateAdapter<WebElement>(true).Click();
            try
            {
                WaitUntil(() => IsVisible(expected), description + " görünür olmalı", null, 5000, false);
                return;
            }
            catch (RanorexException)
            {
                Report.Warn("Tıklama", description + " 5 sn içinde görünmedi; Esc ile olası balon kapatılıp tekrar tıklanıyor.");
            }
            Keyboard.Press("{Escape}");
            target.CreateAdapter<WebElement>(true).Click();
            WaitUntilVisible(expected, description);
        }

        private static bool IsVisible(RepoItemInfo info)
        {
            return info.Exists(Duration.FromMilliseconds(0)) && info.CreateAdapter<WebElement>(true).Visible;
        }

        /// <summary>Elementin görünen metni (boşluklar sadeleştirilmiş). Element yoksa null.</summary>
        public static string TextOrNull(RepoItemInfo info)
        {
            if (!info.Exists(Duration.FromMilliseconds(0))) return null;
            return ReadText(info.CreateAdapter<WebElement>(true));
        }

        /// <summary>Elementin görünen metni; element yoksa açık mesajla hata verir.</summary>
        public static string Text(RepoItemInfo info)
        {
            return ReadText(info.CreateAdapter<WebElement>(true));
        }

        /// <summary>
        /// Ranorex'in InnerText'i, metni yalnızca alt elementlerde olan bir elementte boş dönebiliyor
        /// (örn. kart üzerindeki "Sepette: 1 kasa" etiketi). O durumda iç HTML'den etiketler atılarak okunur.
        /// </summary>
        private static string ReadText(WebElement element)
        {
            string text = element.InnerText;
            if (string.IsNullOrWhiteSpace(text))
            {
                string html = element.GetInnerHtml();
                if (!string.IsNullOrEmpty(html))
                {
                    text = WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]+>", " "));
                }
            }
            return TurkishMoney.Normalize(text);
        }

        /// <summary>
        /// Yalnızca portal sayfasının (web dokümanı) ekran görüntüsü. Tam ekran görüntüsü alınmaz:
        /// böylece raporlara tarayıcı sekmeleri, yer imleri veya hesap bilgileri girmez.
        /// </summary>
        public static void PageScreenshot(string message)
        {
            PageScreenshot(message, ReportLevel.Info);
        }

        public static void PageScreenshot(string message, ReportLevel level)
        {
            try
            {
                BayiPortaliRepository repo = BayiPortaliRepository.Instance;
                if (repo.Portal.SelfInfo.Exists(Duration.FromMilliseconds(0)))
                {
                    ScreenshotWithoutOverlay(level, "Ekran", message, repo.Portal.Self.Element);
                }
            }
            catch (Exception ex)
            {
                Report.Warn("Ekran", "Ekran görüntüsü alınamadı: " + ex.Message);
            }
        }

        /// <summary>Input'un güncel değeri (DOM value).</summary>
        public static string Value(RepoItemInfo info)
        {
            if (!info.Exists(Duration.FromMilliseconds(0))) return null;
            Element element = info.CreateAdapter<WebElement>(true).Element;
            return Convert.ToString(element.GetAttributeValue("Value"));
        }

        /// <summary>
        /// Ranorex'in "RUN STATUS" penceresi ekranın sağ altında durur ve görüntülenen elementin üstüne
        /// binebilir. Görüntü alınırken kısa süre gizlenir, sonra yeniden gösterilir.
        /// </summary>
        public static void ScreenshotWithoutOverlay(ReportLevel level, string category, string message, Element element)
        {
            Ranorex.Controls.ProgressForm.Hide();
            try
            {
                Delay.Milliseconds(300); // pencerenin ekrandan silinmesi için
                Report.Screenshot(level, category, message, element, false);
            }
            finally
            {
                Ranorex.Controls.ProgressForm.Show();
            }
        }

        /// <summary>
        /// Koşul sağlanana kadar bekler (sabit süre beklemek yerine). Süre dolarsa ne beklendiğini
        /// ve son görülen durumu içeren bir hata fırlatır; Ranorex bunu ekran görüntüsüyle raporlar.
        /// </summary>
        public static void WaitUntil(Func<bool> condition, string description, Func<string> lastState = null,
            int timeoutMs = DefaultTimeoutMs, bool screenshotOnTimeout = true)
        {
            Stopwatch watch = Stopwatch.StartNew();
            while (watch.ElapsedMilliseconds < timeoutMs)
            {
                try
                {
                    if (condition()) return;
                }
                catch (ElementNotFoundException)
                {
                    // sayfa yeniden yükleniyor olabilir: tekrar dene
                }
                Delay.Milliseconds(200); // yoklama aralığı, sabit bekleme değil
            }

            string state = lastState == null ? "" : " Son durum: " + SafeInvoke(lastState);
            if (screenshotOnTimeout)
            {
                PageScreenshot("Zaman aşımı anındaki sayfa: " + description, ReportLevel.Error);
            }
            throw new RanorexException("Zaman aşımı (" + timeoutMs + " ms): " + description + "." + state);
        }

        private static string SafeInvoke(Func<string> f)
        {
            try { return f(); }
            catch (Exception ex) { return "(okunamadı: " + ex.Message + ")"; }
        }
    }
}
