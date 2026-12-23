import { type Locator, type Page } from '@playwright/test';
import { toCents } from '../utils/price';

/**
 * Tek bir ürün satırı/kartı. Ürünler sayfasında, sepette ve sipariş özetinde
 * aynı yapı (data-test="inventory-item") kullanılıyor → üç sayfa da bunu kullanır.
 *
 * Sorun: Her kartta aynı isimli "Add to cart" / "Remove" butonu var.
 * Çözüm: Önce ürünün KARTINI bul, butonu sadece o kartın İÇİNDE ara.
 */
export class ProductItem {
  readonly root: Locator;
  readonly name: Locator;
  readonly price: Locator;
  readonly addToCartButton: Locator;
  readonly removeButton: Locator;

  constructor(page: Page, productName: string) {
    // Adı TAM OLARAK productName olan kart.
    // (hasText kullansaydık parça eşleşme yapardı: "Backpack" yazınca da bulurdu.)
    this.root = page.getByTestId('inventory-item').filter({
      has: page.getByTestId('inventory-item-name').getByText(productName, { exact: true }),
    });

    this.name = this.root.getByTestId('inventory-item-name');
    this.price = this.root.getByTestId('inventory-item-price');
    this.addToCartButton = this.root.getByRole('button', { name: 'Add to cart' });
    this.removeButton = this.root.getByRole('button', { name: 'Remove' });
  }

  /** Fiyatı kuruş olarak döndürür: "$29.99" → 2999 */
  async getPrice(): Promise<number> {
    return toCents(await this.price.textContent());
  }
}
