import { Platform } from 'react-native';

export const API_HOST_URL = Platform.select({
  android: 'http://10.0.2.2:5020',
  ios: 'http://localhost:5020',
  default: 'http://localhost:5020',
});
const API_BASE_URL = `${API_HOST_URL}/api`;

let authToken: string | null = null;

export class ApiError extends Error {
  constructor(
    message: string,
    public readonly status: number,
  ) {
    super(message);
    this.name = 'ApiError';
  }
}

export function setAuthToken(token: string | null): void {
  authToken = token;
}

async function request<T>(endpoint: string, options?: RequestInit): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(authToken ? { Authorization: `Bearer ${authToken}` } : {}),
      ...(options?.headers ?? {}),
    },
  });

  if (!response.ok) {
    throw new ApiError(
      `Request failed with status ${response.status}`,
      response.status,
    );
  }
  if (response.status === 204) {
    return undefined as T;
  }

  return response.json() as Promise<T>;
}

export const apiService = {
  get: <T>(endpoint: string) => request<T>(endpoint),
  post: <TResponse, TBody>(endpoint: string, body: TBody) =>
    request<TResponse>(endpoint, {
      method: 'POST',
      body: JSON.stringify(body),
    }),
  patch: <TResponse, TBody = undefined>(endpoint: string, body?: TBody) =>
    request<TResponse>(endpoint, {
      method: 'PATCH',
      ...(body === undefined ? {} : { body: JSON.stringify(body) }),
    }),
  put: <TResponse, TBody>(endpoint: string, body: TBody) =>
    request<TResponse>(endpoint, {
      method: 'PUT',
      body: JSON.stringify(body),
    }),
  delete: <TResponse>(endpoint: string) =>
    request<TResponse>(endpoint, {
      method: 'DELETE',
    }),
};
