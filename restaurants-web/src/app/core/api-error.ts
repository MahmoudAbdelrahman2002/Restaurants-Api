import { HttpErrorResponse } from '@angular/common/http';

export function apiErrorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'Something went wrong.';
  }
  const body = error.error;
  if (typeof body === 'string' && body.trim()) {
    return body;
  }
  if (body?.errors && typeof body.errors === 'object') {
    return Object.values(body.errors)
      .flat()
      .join(' ');
  }
  if (body?.title) {
    return body.title;
  }
  if (error.status === 400) {
    return 'Please check the form values.';
  }
  if (error.status === 401) {
    return 'Please sign in.';
  }
  return error.message || 'Request failed.';
}
