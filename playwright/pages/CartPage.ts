import { type Locator, type Page } from '@playwright/test';
import { CartBadge } from '../components/CartBadge';
import { ProductItem } from '../components/ProductItem';

/** Sepet: /cart.html */
export class CartPage {
  readonly title: Locator;
  /** Sepetteki tüm ürün adları (sırayla) */
  readonly itemNames: Locator;
  readonly checkoutButton: Locator;
  readonly cart: CartBadge;

  constructor(private readonly page: Page) {
    this.title = page.getByTestId('title');
    this.itemNames = page.getByTestId('inventory-item-name');
    this.checkoutButton = page.getByRole('button', { name: 'Checkout' });
    this.cart = new CartBadge(page);
  }

  product(name: string): ProductItem {
    return new ProductItem(this.page, name);
  }

  async remove(name: string) {
    await this.product(name).removeButton.click();
  }

  async checkout() {
    await this.checkoutButton.click();
  }
}
