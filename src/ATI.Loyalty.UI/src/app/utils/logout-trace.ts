const LOGOUT_TRACE_STORAGE_KEY = 'logout-sync-trace';
const MAX_LOGOUT_TRACE_ENTRIES = 100;

export function writeLogoutTrace(prefix: string, stage: string, payload?: unknown): void {
  const entry = {
    timestamp: new Date().toISOString(),
    prefix,
    stage,
    payload
  };

  if (payload !== undefined) {
    console.log(`${prefix}[${stage}]`, payload);
  } else {
    console.log(`${prefix}[${stage}]`);
  }

  try {
    const existing = readLogoutTrace();
    existing.push(entry);
    const trimmed = existing.slice(-MAX_LOGOUT_TRACE_ENTRIES);
    sessionStorage.setItem(LOGOUT_TRACE_STORAGE_KEY, JSON.stringify(trimmed));
  } catch (error) {
    console.warn(`${prefix}[${stage}][TracePersistError]`, error);
  }
}

export function readLogoutTrace(): any[] {
  try {
    const raw = sessionStorage.getItem(LOGOUT_TRACE_STORAGE_KEY);
    if (!raw) {
      return [];
    }

    const parsed = JSON.parse(raw);
    return Array.isArray(parsed) ? parsed : [];
  } catch {
    return [];
  }
}
