import { TestBed } from '@angular/core/testing';
import { TokenStorage } from './token-storage';

describe('TokenStorage', () => {
  let storage: TokenStorage;

  beforeEach(() => {
    localStorage.clear();
    storage = TestBed.inject(TokenStorage);
  });

  it('returns the stored token while it is valid', () => {
    storage.write('jwt', '2999-01-01T00:00:00Z');

    expect(storage.read()).toBe('jwt');
  });

  it('discards an expired token', () => {
    storage.write('jwt', '2000-01-01T00:00:00Z');

    expect(storage.read()).toBeNull();
    expect(localStorage.getItem('cityreport.token')).toBeNull();
  });
});
