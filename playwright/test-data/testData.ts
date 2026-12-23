/**
 * Test verileri tek yerde durur. Veri değişirse sadece bu dosya değişir, test kodu değişmez.
 */

/**
 * Giriş bilgileri ortam değişkeninden (environment variable) okunur.
 * Tanımlı değilse SauceDemo'nun giriş ekranında herkese açık yazan demo hesabı kullanılır.
 * Gerçek bir projede şifre için varsayılan değer olmaz; sadece ortam değişkeni / gizli kasa kullanılır.
 */
export const users = {
  standard: {
    username: process.env.SAUCE_USERNAME ?? 'standard_user',
    password: process.env.SAUCE_PASSWORD ?? 'secret_sauce',
  },
};

/** Ürün adları sitede göründüğü gibi. Fiyatlar burada YOK: test onları sayfadan okur. */
export const products = {
  backpack: 'Sauce Labs Backpack',
  bikeLight: 'Sauce Labs Bike Light',
};

/** Checkout formu için hayali müşteri bilgisi (gerçek kişisel bilgi kullanılmaz). */
export const customer = {
  firstName: 'Test',
  lastName: 'User',
  postalCode: '34000',
};
