import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class ToastService {
  message = signal('');
  type = signal<'success' | 'error'>('success');
  isVisible = signal(false);

  private timeoutId: ReturnType<typeof setTimeout> | undefined;

  show(message: string, type: 'success' | 'error' = 'success') {
    this.message.set(message);
    this.type.set(type);
    this.isVisible.set(true);

    // Clean previously timer if there is any
    if (this.timeoutId) {
      clearTimeout(this.timeoutId);
    }

    // The toast disappear after 3 seconds
    this.timeoutId = setTimeout(() => {
      this.hide();
    }, 3000);
  }

  hide() {
    this.isVisible.set(false);

    if (this.timeoutId) {
      clearTimeout(this.timeoutId);
      this.timeoutId = undefined;
    }
  }
}