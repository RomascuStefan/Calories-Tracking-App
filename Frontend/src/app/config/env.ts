const apiBaseUrl = import.meta.env.VITE_API_BASE_URL;

if (!apiBaseUrl) {
  throw new Error('Missing VITE_API_BASE_URL. Create Frontend/.env next to index.html.');
}

export const env = {
  apiBaseUrl,
};
