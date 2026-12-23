import { type Locator, type Page } from '@playwright/test';
import { CartBadge } from '../components/CartBadge';
import { ProductItem } from '../components/ProductItem';

/** Ürün listesi: /inventory.html */
export class ProductsPage {
  /** "Products" yazısı başlık (heading) değil, düz metin → test ID ile buluyoruz. */
  readonly title: Locator;
  readonly cart: CartBadge;

  constructor(private readonly page: Page) {
    this.title = page.getByTestId('title');
    this.cart = new CartBadge(page);
  }

  product(name: string): ProductItem {
    return new ProductItem(this.page, name);
  }

  async addToCart(name: string) {
    await this.product(name).addToCartButton.click();
  }
}
