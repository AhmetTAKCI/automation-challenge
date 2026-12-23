/*
 * Türkçe para metni <-> decimal dönüşümü.
 *
 * Ranorex'e bağımlı DEĞİLDİR: bu yüzden Ranorex olmadan da derlenip test edilebilir.
 * C# 7.3 ile uyumlu yazıldı (Ranorex Studio projeleri .NET Framework 4.x hedefler).
 *
 * Ekranda görülen biçimler (MCP keşfi, 2026-12-22):
 *   "432,00 ₺"   "21.168,00 ₺"   "-1.080,00 ₺"   "0,00 ₺"
 */
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace BayiPortali.Shared
{
    public static class TurkishMoney
    {
        // İsteğe bağlı eksi (ASCII '-' veya Unicode '−'), binlik ayırıcı '.', ondalık ',' ve tam 2 hane, sonda ₺
        private static readonly Regex Pattern = new Regex(
            @"^(?<sign>[-−])?\s*(?<int>\d{1,3}(\.\d{3})*),(?<dec>\d{2})\s*₺$",
            RegexOptions.Compiled);

        private static readonly CultureInfo Tr = new CultureInfo("tr-TR");

        /// <summary>"21.168,00 ₺" -> 21168.00m. Biçim beklenenden farklıysa açık bir mesajla hata verir.</summary>
        public static decimal Parse(string text)
        {
            string normalized = Normalize(text);
            Match m = Pattern.Match(normalized);
            if (!m.Success)
            {
                throw new FormatException("Türkçe para biçimi bekleniyordu (örn. 24.624,00 ₺), ekranda: \"" + text + "\"");
            }

            string digits = m.Groups["int"].Value.Replace(".", "") + "." + m.Groups["dec"].Value;
            decimal value = decimal.Parse(digits, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
            return m.Groups["sign"].Success ? -value : value;
        }

        /// <summary>21168.00m -> "21.168,00 ₺" (portalın gösterdiği biçim).</summary>
        public static string Format(decimal value)
        {
            string number = Math.Abs(value).ToString("#,##0.00", Tr);
            return (value < 0 ? "-" : "") + number + " ₺";
        }

        /// <summary>Test verisindeki (CSV) sayıları kültürden bağımsız okur: "21168.00" -> 21168.00m</summary>
        public static decimal ParseInvariant(string text)
        {
            return decimal.Parse(text.Trim(), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture);
        }

        /// <summary>Boşlukları sadeleştirir; HTML'den gelen bölünemez boşluk (NBSP) dahil.</summary>
        public static string Normalize(string text)
        {
            if (text == null) return string.Empty;
            return Regex.Replace(text.Replace(' ', ' ').Replace(' ', ' '), @"\s+", " ").Trim();
        }
    }
}
