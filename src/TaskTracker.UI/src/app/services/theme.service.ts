import { Injectable } from '@angular/core';

export type AppTheme = 'System' | 'Light' | 'Dark';

const DARK_MODE_CLASS = 'app-dark';

@Injectable({
  providedIn: 'root'
})
export class ThemeService {
  private mediaQuery?: MediaQueryList;
  private mediaQueryListener?: (event: MediaQueryListEvent) => void;

  constructor() {
    this.applyTheme('System');
  }

  applyTheme(theme: string | undefined | null): void {
    const normalized = this.normalizeTheme(theme);
    this.clearSystemListener();

    if (normalized === 'Light') {
      this.setDarkMode(false);
      return;
    }

    if (normalized === 'Dark') {
      this.setDarkMode(true);
      return;
    }

    this.mediaQuery = window.matchMedia('(prefers-color-scheme: dark)');
    this.setDarkMode(this.mediaQuery.matches);
    this.mediaQueryListener = (event: MediaQueryListEvent) => this.setDarkMode(event.matches);
    this.mediaQuery.addEventListener('change', this.mediaQueryListener);
  }

  normalizeTheme(theme: string | undefined | null): AppTheme {
    if (theme === 'Light' || theme === 'Dark' || theme === 'System') {
      return theme;
    }
    return 'System';
  }

  private setDarkMode(enabled: boolean): void {
    document.documentElement.classList.toggle(DARK_MODE_CLASS, enabled);
  }

  private clearSystemListener(): void {
    if (this.mediaQuery && this.mediaQueryListener) {
      this.mediaQuery.removeEventListener('change', this.mediaQueryListener);
    }
    this.mediaQuery = undefined;
    this.mediaQueryListener = undefined;
  }
}
