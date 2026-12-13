
import { apiRequest } from './client';

export function register(email, password) {
  return apiRequest('/auth/register', {
    method: 'POST',
    body: JSON.stringify({ email, password }),
  });
}

export function login(email, password) {
  return apiRequest('/auth/login', {
    method: 'POST',
    body: JSON.stringify({ email, password }),
  });
}

export function getCurrentUser() {
  return apiRequest('/auth/me');
}

export function logout() {
  return apiRequest('/auth/logout', {
    method: 'POST',
  });
}
