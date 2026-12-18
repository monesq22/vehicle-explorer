import { HttpErrorResponse } from '@angular/common/http';
import { Observable, catchError, map, of, startWith } from 'rxjs';

/** One value that tells the template whether to show a spinner, data or an error. */
export type AsyncState<T> =
  | { status: 'idle' }
  | { status: 'loading' }
  | { status: 'success'; data: T }
  | { status: 'error'; message: string };

export const IDLE: AsyncState<never> = { status: 'idle' };

export function toAsyncState<T>(source$: Observable<T>): Observable<AsyncState<T>> {
  return source$.pipe(
    map((data): AsyncState<T> => ({ status: 'success', data })),
    startWith<AsyncState<T>>({ status: 'loading' }),
    catchError((err) => of<AsyncState<T>>({ status: 'error', message: describeError(err) })),
  );
}

function describeError(err: unknown): string {
  if (err instanceof HttpErrorResponse) {
    if (err.status === 0) {
      return 'Cannot reach the server. Check your connection and try again.';
    }
    // ProblemDetails from the API carries a human readable title/detail.
    return err.error?.detail ?? err.error?.title ?? `Request failed (${err.status}).`;
  }
  return 'Something went wrong.';
}

export function dataOf<T>(state: AsyncState<T>): T | null {
  return state.status === 'success' ? state.data : null;
}
