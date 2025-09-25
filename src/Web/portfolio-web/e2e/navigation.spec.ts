import { test, expect } from '@playwright/test';

test('navegación y filtros de proyectos', async ({ page }) => {
  await page.goto('/');
  await expect(page.getByRole('heading', { name: 'Backend .NET Architect + Mobile Lead' })).toBeVisible();
  await page.getByRole('link', { name: 'Proyectos' }).click();
  await expect(page).toHaveURL(/projects/);
  await page.getByRole('button', { name: 'Backend .NET' }).click();
  await expect(page.locator('app-project-card').first()).toBeVisible();
});

test('envío de contacto', async ({ page }) => {
  await page.goto('/contact');
  await page.getByLabel('Nombre').fill('QA');
  await page.getByLabel('Email').fill('qa@example.com');
  await page.getByLabel('Mensaje').fill('Hola');
  await page.getByRole('button', { name: 'Enviar mensaje' }).click();
});
