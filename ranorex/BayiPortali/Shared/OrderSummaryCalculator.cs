/*
 * Sipariş özetinin BAĞIMSIZ hesaplanması (UI'dan okunan değerle karşılaştırmak için).
 *
 * İş kuralı (TC-HES-003 + dashboard "Bol Kasa Kampanyası"):
 *   - Sepetteki toplam kasa adedi 50 ve üzeri ise %5, 100 ve üzeri ise %8 kademeli indirim.
 *   - KDV %20, indirim SONRASI net tutar üzerinden hesaplanır.
 *   - Tutarlar 2 haneye yuvarlanır (kuruş).
 *
 * Ranorex'e bağımlı değildir, C# 7.3 uyumludur.
 */
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BayiPortali.Shared
{
    /// <summary>Bir indirim kademesi: en az MinCases kasada RatePercent indirim.</summary>
    public sealed class DiscountTier
    {
        public DiscountTier(int minCases, decimal ratePercent)
        {
            MinCases = minCases;
            RatePercent = ratePercent;
        }

        public int MinCases { get; private set; }
        public decimal RatePercent { get; private set; }

        /// <summary>"50:5;100:8" -> [50 kasa %5, 100 kasa %8]</summary>
        public static IList<DiscountTier> ParseList(string text)
        {
            return text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Split(':'))
                .Select(p => new DiscountTier(
                    int.Parse(p[0].Trim(), CultureInfo.InvariantCulture),
                    decimal.Parse(p[1].Trim(), CultureInfo.InvariantCulture)))
                .OrderBy(t => t.MinCases)
                .ToList();
        }
    }

    public sealed class OrderSummary
    {
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }
        public decimal AppliedTierPercent { get; set; }
        /// <summary>Ekranda gösterildiği gibi işaretli: indirim varsa negatif (-1.080,00 ₺), yoksa 0.</summary>
        public decimal TierDiscount { get; set; }
        public decimal Net { get; set; }
        public decimal Vat { get; set; }
        public decimal Total { get; set; }
        /// <summary>Bir sonraki kademe için ipucu; son kademedeyse null.</summary>
        public string NextTierHint { get; set; }
    }

    public static class OrderSummaryCalculator
    {
        public static OrderSummary Calculate(int quantity, decimal unitPrice, IList<DiscountTier> tiers, decimal vatPercent)
        {
            if (quantity <= 0) throw new ArgumentOutOfRangeException("quantity", "Kasa adedi pozitif olmalı.");

            decimal subtotal = Round(quantity * unitPrice);

            DiscountTier applied = tiers.Where(t => quantity >= t.MinCases).OrderBy(t => t.MinCases).LastOrDefault();
            decimal rate = applied == null ? 0m : applied.RatePercent;
            decimal discount = Round(subtotal * rate / 100m);

            decimal net = subtotal - discount;
            decimal vat = Round(net * vatPercent / 100m);

            DiscountTier next = tiers.Where(t => t.MinCases > quantity).OrderBy(t => t.MinCases).FirstOrDefault();

            return new OrderSummary
            {
                Quantity = quantity,
                UnitPrice = unitPrice,
                Subtotal = subtotal,
                AppliedTierPercent = rate,
                TierDiscount = -discount,
                Net = net,
                Vat = vat,
                Total = net + vat,
                NextTierHint = next == null ? null : BuildHint(next.MinCases - quantity, next.RatePercent)
            };
        }

        /// <summary>Portaldaki metin: "1 kasa daha ekleyin, %5 kademeli indirim kazanın."</summary>
        public static string BuildHint(int missingCases, decimal ratePercent)
        {
            return string.Format(CultureInfo.InvariantCulture,
                "{0} kasa daha ekleyin, %{1:0.##} kademeli indirim kazanın.", missingCases, ratePercent);
        }

        private static decimal Round(decimal value)
        {
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }
    }
}
