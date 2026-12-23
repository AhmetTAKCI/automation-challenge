import { type Locator, type Page } from '@playwright/test';
import { CartBadge } from '../components/CartBadge';
import { toCents } from '../utils/price';

/**
 * Checkout akışının üç ekranı:
 *   1. Bilgiler   /checkout-step-one.html
 *   2. Özet       /checkout-step-two.html
 *   3. Tamamlandı /checkout-complete.html
 */
export class CheckoutPage {
  readonly title: Locator;
  readonly cart: CartBadge;

  // 1. Bilgiler
  readonly firstNameInput: Locator;
  readonly lastNameInput: Locator;
  readonly postalCodeInput: Locator;
  readonly continueButton: Locator;

  // 2. Özet
  readonly itemNames: Locator;
  readonly itemTotalLabel: Locator;
  readonly taxLabel: Locator;
  readonly totalLabel: Locator;
  readonly finishButton: Locator;

  // 3. Tamamlandı
  readonly completeHeader: Locator;

  constructor(page: Page) {
    this.title = page.getByTestId('title');
    this.cart = new CartBadge(page);

    this.firstNameInput = page.getByRole('textbox', { name: 'First Name' });
    this.lastNameInput = page.getByRole('textbox', { name: 'Last Name' });
    this.postalCodeInput = page.getByRole('textbox', { name: 'Zip/Postal Code' });
    this.continueButton = page.getByRole('button', { name: 'Continue' });

    this.itemNames = page.getByTestId('inventory-item-name');
    this.itemTotalLabel = page.getByTestId('subtotal-label');
    this.taxLabel = page.getByTestId('tax-label');
    this.totalLabel = page.getByTestId('total-label');
    this.finishButton = page.getByRole('button', { name: 'Finish' });

    // Gerçek bir başlık (heading level 2) → rol ile buluyoruz
    this.completeHeader = page.getByRole('heading', { name: 'Thank you for your order!' });
  }

  async fillInformation(info: { firstName: string; lastName: string; postalCode: string }) {
    await this.firstNameInput.fill(info.firstName);
    await this.lastNameInput.fill(info.lastName);
    await this.postalCodeInput.fill(info.postalCode);
    await this.continueButton.click();
  }

  /** Özet ekranındaki tutarları kuruş olarak okur. */
  async getSummary() {
    return {
      itemTotal: toCents(await this.itemTotalLabel.textContent()),
      tax: toCents(await this.taxLabel.textContent()),
      total: toCents(await this.totalLabel.textContent()),
    };
  }

  async finish() {
    await this.finishButton.click();
  }
}
