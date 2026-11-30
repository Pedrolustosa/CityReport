import { Injectable } from '@angular/core';

const TOKEN_KEY = 'cityreport.token';
const EXPIRES_KEY = 'cityreport.expires';

@Injectable({ providedIn: 'root' })
export class TokenStorage {
  read(): string | null {
    try {
      const expires = localStorage.getItem(EXPIRES_KEY);
      if (expires && new Date(expires).getTime() <= Date.now()) {
        this.clear();
        return null;
      }

      return localStorage.getItem(TOKEN_KEY);
    } catch {
      return null;
    }
  }

  write(token: string, expiresAtUtc: string): void {
    try {
      localStorage.setItem(TOKEN_KEY, token);
      localStorage.setItem(EXPIRES_KEY, expiresAtUtc);
    } catch {
      return;
    }
  }

  clear(): void {
    try {
      localStorage.removeItem(TOKEN_KEY);
      localStorage.removeItem(EXPIRES_KEY);
    } catch {
      return;
    }
  }
}
