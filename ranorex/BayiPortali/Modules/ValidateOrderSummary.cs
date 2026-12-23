/*
 * Adım 3/4/5 doğrulamaları — Sipariş özetini iş kuralına göre doğrular. 49 ve 50 kasa için aynı modül.
 *
 * Üç katmanlı karşılaştırma:
 *   1) Veri tablosu (CSV) ↔ bağımsız hesap (OrderSummaryCalculator)
 *      → Test verisi yanlış girilmişse bunu UI hatası sanmayalım.
 *   2) Ekran ↔ beklenen: kasa adedi, kasa fiyatı, satır tutarı, ara toplam, kademeli indirim,
 *      net tutar, KDV, genel toplam — HER BİRİ AYRI Validate satırı.
 *      Ekrandaki Türkçe metin ("24.624,00 ₺") decimal'e çevrilir; biçim bozuksa da hata verilir.
 *   3) İndirim ipucu: eşiğin altında "1 kasa daha ekleyin, %5 ..." görünmeli; indirim uygulanınca
 *      aynı kademe için ipucu KALKMALI.
 *
 * Bir alan hatalı olsa bile diğerleri de kontrol edilip raporlanır (exceptionOnFail = false);
 * modül sonunda en az bir hata varsa başarısız olur.
 */
using System.Globalization;
using Ranorex;
using Ranorex.Core;
using Ranorex.Core.Repository;
using Ranorex.Core.Testing;
using BayiPortali.Shared;

namespace BayiPortali.Modules
{
    [TestModule("6E73756B-DBFE-4D0D-8023-CBB1C5D23374", ModuleType.UserCode, 1)]
    public class ValidateOrderSummary : ITestModule
    {
        public ValidateOrderSummary()
        {
        }

        #region Değişkenler (veri kaynağı / global parametrelerden bağlanır)

        string _step = "";
        /// <summary>Rapor etiketi, örn. "Adım 4 - 50 kasa"</summary>
        [TestVariable("AC9E7211-0F6E-4083-B850-324DE7B092C3")]
        public string Step { get { return _step; } set { _step = value; } }

        string _quantity = "49";
        [TestVariable("E059BD09-A0C4-461A-A5BE-1127FB8A1C14")]
        public string Quantity { get { return _quantity; } set { _quantity = value; } }

        string _productSku = "FRH-KOLA-330K";
        [TestVariable("B1EE8CE6-7BFC-4FD0-AC89-D369B6451F07")]
        public string ProductSku { get { return _productSku; } set { _productSku = value; } }

        string _unitPrice = "432.00";
        [TestVariable("F6EDC43E-86A8-40D1-97D6-799E96E6D838")]
        public string UnitPrice { get { return _unitPrice; } set { _unitPrice = value; } }

        string _campaignTiers = "50:5;100:8";
        /// <summary>"minKasa:yüzde;..." — dashboard'daki Bol Kasa Kampanyası</summary>
        [TestVariable("5CBAE174-7882-4C48-BE2D-8E6869611E25")]
        public string CampaignTiers { get { return _campaignTiers; } set { _campaignTiers = value; } }

        string _vatPercent = "20";
        [TestVariable("CEE81801-011F-43E6-9352-3BB7019A3A7D")]
        public string VatPercent { get { return _vatPercent; } set { _vatPercent = value; } }

        string _expectedLineTotal = "";
        [TestVariable("A61AEC18-D46A-49BB-8BDC-D5E51190DD45")]
        public string ExpectedLineTotal { get { return _expectedLineTotal; } set { _expectedLineTotal = value; } }

        string _expectedSubtotal = "";
        [TestVariable("69AA4578-C993-4B20-87D7-B679E77B2590")]
        public string ExpectedSubtotal { get { return _expectedSubtotal; } set { _expectedSubtotal = value; } }

        string _expectedTierDiscount = "";
        /// <summary>Ekrandaki gibi işaretli: "-1080.00" veya "0.00"</summary>
        [TestVariable("EA13D51C-C27C-496B-861D-3D9938712A15")]
        public string ExpectedTierDiscount { get { return _expectedTierDiscount; } set { _expectedTierDiscount = value; } }

        string _expectedNet = "";
        [TestVariable("A8E26A43-F4D1-4B54-8E3E-C1FB823A10E5")]
        public string ExpectedNet { get { return _expectedNet; } set { _expectedNet = value; } }

        string _expectedVat = "";
        [TestVariable("3D13AB59-36B2-4123-92EF-1B65DA01576D")]
        public string ExpectedVat { get { return _expectedVat; } set { _expectedVat = value; } }

        string _expectedTotal = "";
        [TestVariable("7FE8B5B4-C783-4A59-B10F-62A63B36FBE6")]
        public string ExpectedTotal { get { return _expectedTotal; } set { _expectedTotal = value; } }

        #endregion

        void ITestModule.Run()
        {
            PortalUi.ApplyModuleDefaults();
            BayiPortaliRepository repo = BayiPortaliRepository.Instance;
            repo.ProductSku = ProductSku;

            int quantity = int.Parse(Quantity, CultureInfo.InvariantCulture);
            decimal unitPrice = TurkishMoney.ParseInvariant(UnitPrice);
            OrderSummary calc = OrderSummaryCalculator.Calculate(quantity, unitPrice,
                DiscountTier.ParseList(CampaignTiers), TurkishMoney.ParseInvariant(VatPercent));

            string tag = "[" + (string.IsNullOrEmpty(Step) ? quantity + " kasa" : Step) + "] ";
            bool allPassed = true;

            // 1) Veri tablosu bağımsız hesapla tutarlı mı?
            allPassed &= CheckData(tag + "Veri: satır tutarı", ExpectedLineTotal, calc.Subtotal);
            allPassed &= CheckData(tag + "Veri: ara toplam", ExpectedSubtotal, calc.Subtotal);
            allPassed &= CheckData(tag + "Veri: kademeli indirim", ExpectedTierDiscount, calc.TierDiscount);
            allPassed &= CheckData(tag + "Veri: net tutar", ExpectedNet, calc.Net);
            allPassed &= CheckData(tag + "Veri: KDV", ExpectedVat, calc.Vat);
            allPassed &= CheckData(tag + "Veri: genel toplam", ExpectedTotal, calc.Total);

            // 2) Ekran ↔ beklenen (her alan ayrı)
            allPassed &= Validate.AreEqual(PortalUi.Value(repo.Portal.Cart.CartRow.QuantityInputInfo), Quantity,
                tag + "Kasa adedi", false);
            allPassed &= CheckMoney(tag + "Kasa fiyatı", repo.Portal.Cart.CartRow.UnitPriceInfo, unitPrice);
            allPassed &= CheckMoney(tag + "Satır tutarı", repo.Portal.Cart.CartRow.LineTotalInfo, Expected(ExpectedLineTotal));
            allPassed &= CheckMoney(tag + "Ara toplam", repo.Portal.Cart.Summary.SubtotalInfo, Expected(ExpectedSubtotal));
            allPassed &= CheckMoney(tag + "Kademeli indirim", repo.Portal.Cart.Summary.TierDiscountInfo, Expected(ExpectedTierDiscount));
            allPassed &= CheckMoney(tag + "Net tutar", repo.Portal.Cart.Summary.NetInfo, Expected(ExpectedNet));
            allPassed &= CheckMoney(tag + "KDV (%" + VatPercent + ")", repo.Portal.Cart.Summary.VatInfo, Expected(ExpectedVat));
            allPassed &= CheckMoney(tag + "Genel toplam", repo.Portal.Cart.Summary.TotalInfo, Expected(ExpectedTotal));

            // 3) İndirim ipucu
            string hint = PortalUi.TextOrNull(repo.Portal.Cart.Summary.TierHintInfo) ?? "";
            if (calc.NextTierHint != null)
            {
                allPassed &= Validate.IsTrue(hint.Contains(calc.NextTierHint),
                    tag + "İpucu görünmeli: '" + calc.NextTierHint + "'. Ekranda: '" + hint + "'", false);
            }
            if (calc.AppliedTierPercent > 0)
            {
                string alreadyEarned = "%" + calc.AppliedTierPercent.ToString("0.##", CultureInfo.InvariantCulture)
                                       + " kademeli indirim kazanın";
                allPassed &= Validate.IsTrue(!hint.Contains(alreadyEarned),
                    tag + "Uygulanan kademe için ipucu kalkmalı ('" + alreadyEarned + "' görünmemeli). Ekranda: '" + hint + "'", false);
            }

            PortalUi.ScreenshotWithoutOverlay(ReportLevel.Info, "Sipariş özeti", tag + "Doğrulanan ekran", repo.Portal.Cart.Summary.Self.Element);

            if (!allPassed)
            {
                throw new ValidationException(tag + "Sipariş özeti doğrulamalarından en az biri başarısız (ayrıntılar yukarıda).");
            }
        }

        private static decimal Expected(string invariantNumber)
        {
            return TurkishMoney.ParseInvariant(invariantNumber);
        }

        private static bool CheckData(string label, string csvValue, decimal calculated)
        {
            decimal fromData = TurkishMoney.ParseInvariant(csvValue);
            return Validate.AreEqual(fromData, calculated,
                label + " - tabloda " + TurkishMoney.Format(fromData) + ", bağımsız hesapta " + TurkishMoney.Format(calculated), false);
        }

        private static bool CheckMoney(string label, RepoItemInfo info, decimal expected)
        {
            string text = PortalUi.Text(info);
            decimal actual;
            try
            {
                actual = TurkishMoney.Parse(text);
            }
            catch (System.FormatException ex)
            {
                Report.Failure("Doğrulama", label + ": " + ex.Message);
                return false;
            }

            return Validate.AreEqual(actual, expected,
                label + " - beklenen " + TurkishMoney.Format(expected) + ", ekranda " + text, false);
        }
    }
}
