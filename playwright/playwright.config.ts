import { defineConfig, devices } from '@playwright/test';

/**
 * Playwright ayarları. Detay: https://playwright.dev/docs/test-configuration
 */
export default defineConfig({
  testDir: './tests',
  /* testler paralel koşar */
  fullyParallel: true,
  /* CI'da yanlışlıkla test.only bırakılırsa koşu başarısız olur */
  forbidOnly: !!process.env.CI,
  /* lokal de testi tekrar deneme (hatayı gizlemesin) */
  retries: process.env.CI ? 2 : 0,
  workers: process.env.CI ? 1 : undefined,

  /* list: terminalde canlı çıktı · html: teslim edilecek rapor */
  reporter: [['list'], ['html', { open: 'never' }]],

  use: {
    /* page.goto('/') yazınca bu adrese gider. Site değişirse tek yerden değiştiririz. */
    baseURL: 'https://www.saucedemo.com',

    /* SauceDemo test etiketi olarak data-testid değil data-test kullanıyor (MCP keşfinde bulduk) */
    testIdAttribute: 'data-test',

    /* Test başarısız olursa kanıt sakla: adım adım kayıt (trace) + ekran görüntüsü */
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure',
  },

  projects: [
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] },
    },
  ],
});
