function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null;
}

function pluckStringMessages(obj: Record<string, unknown>): string[] {
  const out: string[] = [];
  for (const v of Object.values(obj)) {
    if (typeof v === 'string') out.push(v);
    else if (Array.isArray(v)) out.push(...v.filter((m): m is string => typeof m === 'string'));
  }
  return out;
}

export function extractErrors(err: unknown): string[] {
  const maybeAxios = isRecord(err) && 'response' in err && isRecord((err as Record<string, unknown>).response)
    ? ((err as { response?: { data?: unknown } }).response?.data ?? err)
    : err;
  const data: unknown = maybeAxios;

  // ASP.NET Core ValidationProblemDetails: { errors: { field: [messages...] } }
  if (isRecord(data) && 'errors' in data && isRecord((data as Record<string, unknown>).errors as unknown)) {
    const errorsObj = (data as { errors: Record<string, unknown> }).errors;
    try {
      const msgs = pluckStringMessages(errorsObj);
      if (msgs.length) return msgs;
    } catch {
      // fall through
    }
  }

  const msgs: string[] = [];

  // Generic ErrorResponse: { code, message, details? }
  if (isRecord(data) && typeof (data as Record<string, unknown>).message === 'string') {
    msgs.push((data as Record<string, string>).message);
  }

  if (isRecord(data) && 'details' in data) {
    const details = (data as Record<string, unknown>).details;
    if (Array.isArray(details)) {
      msgs.push(...details.filter((m): m is string => typeof m === 'string'));
    } else if (typeof details === 'string') {
      msgs.push(details);
    } else if (isRecord(details)) {
      try {
        msgs.push(...pluckStringMessages(details));
      } catch {
        // ignore
      }
    }
  }

  if (msgs.length) return msgs;

  if (typeof data === 'string') return [data];

  return ['Erro inesperado.'];
}