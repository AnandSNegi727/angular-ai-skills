import { environment } from 'src/environments/environment';

export function normalizeUrl(value: string | undefined | null): string {
  return (value || '').trim().replace(/\/+$/, '');
}

export function getWebAppBaseUrl(): string {
  return normalizeUrl(
    environment.urls?.webAppBaseUrl ||
    environment.web_app_url
  );
}

export function getWebAppOrigin(): string {
  const webAppUrl = getWebAppBaseUrl();

  if (!webAppUrl) {
    return '';
  }

  try {
    return new URL(webAppUrl).origin;
  } catch {
    return '';
  }
}

export function buildWebAppUrl(pathOrUrl: string | undefined | null): string {
  const value = (pathOrUrl || '').trim();

  if (!value) {
    return '';
  }

  if (/^https?:\/\//i.test(value)) {
    return value;
  }

  const webAppUrl = getWebAppBaseUrl();

  if (!webAppUrl) {
    return '';
  }

  return `${webAppUrl}/${value.replace(/^\/+/, '')}`;
}