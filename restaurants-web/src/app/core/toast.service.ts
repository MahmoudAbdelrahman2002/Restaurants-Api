import { Injectable, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class ToastService {
  readonly message = signal<string | null>(null);
  readonly kind = signal<'ok' | 'error' | 'info'>('info');

  show(message: string, kind: 'ok' | 'error' | 'info' = 'info'): void {
    this.message.set(message);
    this.kind.set(kind);
    setTimeout(() => this.clear(), 4000);
  }

  clear(): void {
    this.message.set(null);
  }
}
