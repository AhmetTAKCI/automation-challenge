import { type Locator, type Page } from '@playwright/test';

/**
 * Üst bardaki sepet ikonu ve üzerindeki sayı (rozet).
 * Ürünler, sepet ve checkout sayfalarının hepsinde aynı → bir kez yazıp her yerde kullanırız.
 */
export class CartBadge {
  readonly link: Locator;
  /** Sepet boşken bu element sayfada HİÇ yoktur (MCP keşfinde gördük). */
  readonly count: Locator;

  constructor(page: Page) {
    this.link = page.getByTestId('shopping-cart-link');
    this.count = page.getByTestId('shopping-cart-badge');
  }

  async open() {
    await this.link.click();
  }
}
