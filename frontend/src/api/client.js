const API_URL = '/api';

let csrfToken = null;
let csrfTokenPromise = null;

// Get a CSRF token from the backend.
async function getCsrfToken() {
  if (csrfToken) {
    return csrfToken;
  }

  if (!csrfTokenPromise) {
    csrfTokenPromise = (async () => {
      const response = await fetch(`${API_URL}/auth/csrf`, {
        method: 'GET',
        credentials: 'include',
      });

      if (!response.ok) {
        throw new Error('CSRF-token ophalen is mislukt.');
      }

      const data = await response.json();

      csrfToken = data.token;

      return csrfToken;
    })();
  }

  try {
    return await csrfTokenPromise;
  } finally {
    csrfTokenPromise = null;
  }
}

export async function apiRequest(endpoint, options = {}) {
  const method = (options.method || 'GET').toUpperCase();

  const headers = {
    ...(options.body ? { 'Content-Type': 'application/json' } : {}),
    ...options.headers,
  };

  const unsafeMethods = ['POST', 'PUT', 'PATCH', 'DELETE'];

  if (unsafeMethods.includes(method)) {
    headers['X-CSRF-TOKEN'] = await getCsrfToken();
  }

  const response = await fetch(`${API_URL}${endpoint}`, {
    ...options,
    method,
    credentials: 'include',
    headers,
  });

  if (response.status === 204) {
    return null;
  }

  const contentType = response.headers.get('content-type');

  const data = contentType?.includes('application/json')
    ? await response.json()
    : await response.text();

  if (!response.ok) {
    const error = new Error(
      typeof data === 'object' && data !== null
        ? data.message || data.title || 'Er is iets misgegaan.'
        : data || 'Er is iets misgegaan.'
    );

    error.status = response.status;
    error.data = data;

    throw error;
  }

  return data;
}