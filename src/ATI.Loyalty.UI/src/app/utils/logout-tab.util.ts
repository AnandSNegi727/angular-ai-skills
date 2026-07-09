export function closeCurrentTab(delayMs = 0): void {
  window.setTimeout(() => {
    try {
      window.close();
    } catch {
      // Browser policy can block closing tabs that were not opened by script.
    }
  }, delayMs);
}

export function redirectOwningBrowserContext(url: string): boolean {
  if (!url) {
    return false;
  }

  try {
    if (window.opener && !window.opener.closed) {
      window.opener.location.href = url;
      return true;
    }
  } catch {
    return false;
  }

  return false;
}
