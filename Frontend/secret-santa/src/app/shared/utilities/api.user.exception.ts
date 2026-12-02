import { HttpErrorResponse } from '@angular/common/http';

export function getApiUserExceptionMessage(error: unknown, fallback: string): string {
  if (!(error instanceof HttpErrorResponse)) {
    return fallback;
  }

  const userErrors = error.error?.errors?.userError;

  return Array.isArray(userErrors)
    ? userErrors.join(' ').trim() || fallback
    : fallback;
}