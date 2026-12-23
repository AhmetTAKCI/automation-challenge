/**
 * Sayfadaki fiyat metnini kuruşa (cent) çevirir.
 *   "$29.99"             → 2999
 *   "Item total: $29.99" → 2999
 *   "Tax: $2.40"         → 240
 *
 * Neden kuruş? Bilgisayarda ondalıklı sayılar tam tutulamaz:
 *   0.1 + 0.2 = 0.30000000000000004
 * Tam sayılarla (2999 + 240 = 3239) toplarsak bu hata olmaz.
 */
export function toCents(text: string | null): number {
  const match = text?.match(/\$(\d+\.\d{2})/);
  if (!match) {
    throw new Error(`Fiyat okunamadı: "${text}"`);
  }
  return Math.round(Number(match[1]) * 100);
}
