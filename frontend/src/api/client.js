
const API_URL = '/api';

export async function apiRequest(endpoint, options = {}) {
  const response = await fetch(`${API_URL}${endpoint}`, {
    ...options,
    credentials: 'include',
    headers: {
      ...(options.body ? { 'Content-Type': 'application/json' } : {}),
      ...options.headers,
    },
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
