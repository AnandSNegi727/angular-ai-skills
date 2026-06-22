import { environment } from 'src/environments/environment';

export function normalizeUrl(value: string | undefined | null): string {
  return (value || '').trim().replace(/\/+$/, '');
}

export function getWebAppBaseUrl(): string {
  return normalizeUrl(environment.urls?.webAppBaseUrl);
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

export function getWebAppContinueIdsLogoutUrl(): string {
  return buildWebAppUrl(environment.urls?.webAppContinueIdsLogoutPath);
}

export function getWebAppSpaLogoutUrl(): string {
  return buildWebAppUrl(environment.urls?.webAppSpaLogoutPath);
}

export function getWebAppLoginUrl(): string {
  return buildWebAppUrl(environment.urls?.webAppLoginPath);
}

export function getWebAppHeartbeatUrl(): string {
  return buildWebAppUrl(environment.urls?.webAppHeartbeatPath);
}
