import { test, expect } from '@playwright/test';
import { LoginPage } from '../pages/LoginPage';
import { ProductsPage } from '../pages/ProductsPage';
import { CartPage } from '../pages/CartPage';
import { CheckoutPage } from '../pages/CheckoutPage';
import { users, products, customer } from '../test-data/testData';

/**
 * TC-WEB-01 — Sepet ve sipariş tamamlama
 * Kural: Standart kullanıcı ürün ekleyebilmeli, sepeti düzenleyebilmeli ve siparişi tamamlayabilmeli.
 * Her test Playwright'ın verdiği yeni ve temiz tarayıcı context'inde başlar.
 */
test('TC-WEB-01: ürün ekleme, sepeti düzenleme ve sipariş tamamlama', async ({ page }) => {
  const loginPage = new LoginPage(page);
  const productsPage = new ProductsPage(page);
  const cartPage = new CartPage(page);
  const checkoutPage = new CheckoutPage(page);

  // Liste fiyatları 2. adımda sayfadan okunur, sonraki adımlarda karşılaştırılır
  let backpackPrice = 0;
  let bikeLightPrice = 0;

  await test.step('1. Demo hesabıyla giriş yap → Products sayfası açılır', async () => {
    await loginPage.goto();
    await loginPage.login(users.standard.username, users.standard.password);

    await expect(page).toHaveURL(/inventory\.html/);
    await expect(productsPage.title).toHaveText('Products');
  });

  await test.step('2. Backpack ve Bike Light sepete eklenir → rozet 2 gösterir', async () => {
    backpackPrice = await productsPage.product(products.backpack).getPrice();
    bikeLightPrice = await productsPage.product(products.bikeLight).getPrice();

    await productsPage.addToCart(products.backpack);
    await productsPage.addToCart(products.bikeLight);

    await expect(productsPage.cart.count).toHaveText('2');
  });

  await test.step('3. Sepette iki ürün ve fiyatları doğrulanır; Bike Light kaldırılır → yalnız Backpack, rozet 1', async () => {
    await productsPage.cart.open();
    await expect(page).toHaveURL(/cart\.html/);

    await expect(cartPage.itemNames).toHaveText([products.backpack, products.bikeLight]);
    expect(await cartPage.product(products.backpack).getPrice(), 'Sepetteki Backpack fiyatı liste fiyatıyla aynı olmalı')
      .toBe(backpackPrice);
    expect(await cartPage.product(products.bikeLight).getPrice(), 'Sepetteki Bike Light fiyatı liste fiyatıyla aynı olmalı')
      .toBe(bikeLightPrice);

    await cartPage.remove(products.bikeLight);

    await expect(cartPage.itemNames).toHaveText([products.backpack]);
    await expect(cartPage.cart.count).toHaveText('1');
  });

  await test.step('4. Checkout bilgileri girilir → sipariş özetinde tek ürün görünür', async () => {
    await cartPage.checkout();
    await checkoutPage.fillInformation(customer);

    await expect(page).toHaveURL(/checkout-step-two\.html/);
    await expect(checkoutPage.title).toHaveText('Checkout: Overview');
    await expect(checkoutPage.itemNames).toHaveText([products.backpack]);
  });

  await test.step('5. Tutarlar tutarlı; Finish sonrası sipariş tamamlandı mesajı görünür', async () => {
    const summary = await checkoutPage.getSummary();

    expect(summary.itemTotal, 'Item total, Backpack liste fiyatına eşit olmalı').toBe(backpackPrice);
    expect(summary.total, 'Total = Item total + Tax olmalı').toBe(summary.itemTotal + summary.tax);

    await checkoutPage.finish();

    await expect(page).toHaveURL(/checkout-complete\.html/);
    await expect(checkoutPage.completeHeader).toBeVisible();
    await expect(checkoutPage.cart.count).toHaveCount(0); // sipariş sonrası sepet boş, rozet yok
  });
});
