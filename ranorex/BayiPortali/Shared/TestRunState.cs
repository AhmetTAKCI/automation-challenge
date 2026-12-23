/*
 * Bir test koşusu içinde modüller arası paylaşılan durum.
 *
 * Neden var? Demo hesabı paylaşımlı. Teardown'daki temizlik (RemoveTestProduct) SADECE bu koşunun
 * sepete eklediği ürünü silmeli. Koşu, sepet dolu olduğu için daha başta durduysa
 * (VerifyCartIsEmpty) başka bir kullanıcının ürününe dokunulmamalı.
 */
namespace BayiPortali.Shared
{
    public static class TestRunState
    {
        /// <summary>AddToCart başarıyla ürün eklediğinde true olur; RemoveTestProduct temizledikten sonra false.</summary>
        public static bool ProductAddedByThisRun { get; set; }

        /// <summary>
        /// Portal sekmesini bu koşu mu açtı? Teardown (çıkış, sekme kapatma) yalnızca o zaman çalışır;
        /// kullanıcının kendi açtığı bir portal sekmesine dokunulmaz.
        /// </summary>
        public static bool BrowserOpenedByThisRun { get; set; }
    }
}
