import { ApiError, apiService, setAuthToken } from '../src/services/apiService';

describe('apiService', () => {
  afterEach(() => {
    setAuthToken(null);
    jest.restoreAllMocks();
  });

  test('adds the bearer token to an authenticated request', async () => {
    const fetchMock = jest.spyOn(globalThis, 'fetch').mockResolvedValue({
      ok: true,
      status: 200,
      json: async () => [{ id: 1 }],
    } as Response);

    setAuthToken('test-token');

    await apiService.get('/specialists');

    expect(fetchMock).toHaveBeenCalledWith(
      expect.stringContaining('/api/specialists'),
      expect.objectContaining({
        headers: expect.objectContaining({
          Authorization: 'Bearer test-token',
        }),
      }),
    );
  });

  test('throws ApiError when the backend returns an error status', async () => {
    jest.spyOn(globalThis, 'fetch').mockResolvedValue({
      ok: false,
      status: 401,
    } as Response);

    await expect(apiService.get('/auth/me')).rejects.toEqual(
      new ApiError('Request failed with status 401', 401),
    );
  });
});
