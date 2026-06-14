// Thin typed API client. The API base URL is injected at build time via VITE_API_URL
// (defaults to the dockerised API on localhost:8080).

const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:8080';

export interface AuthResult {
  accessToken: string;
  expiresAtUtc: string;
  email: string;
  fullName: string;
  role: string;
}

export interface Customer {
  id: string;
  fullName: string;
  email: string;
  phone: string;
  agentId: string;
  agentName: string;
}

export interface Quote {
  id: string;
  quoteNumber: string;
  customerId: string;
  customerName: string;
  productType: string;
  coverageAmount: number;
  durationMonths: number;
  riskFactor: number;
  premium: number;
  status: string;
  expiresAtUtc: string;
}

export interface Policy {
  id: string;
  policyNumber: string;
  customerName: string;
  productType: string;
  coverageAmount: number;
  premium: number;
  status: string;
  startDateUtc: string;
  endDateUtc: string;
}

export interface Payment {
  id: string;
  policyId: string;
  amount: number;
  status: string;
  method: string;
  gatewayReference?: string;
}

export interface CreateQuotePayload {
  customerId: string;
  productType: string;
  coverageAmount: number;
  durationMonths: number;
  riskFactor: number;
}

let token: string | null = null;
export function setToken(value: string | null): void {
  token = value;
}

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const headers: Record<string, string> = {
    'Content-Type': 'application/json',
    ...(options.headers as Record<string, string> | undefined),
  };
  if (token) headers.Authorization = `Bearer ${token}`;

  const response = await fetch(`${API_URL}${path}`, { ...options, headers });

  if (!response.ok) {
    let message = `Request failed (${response.status})`;
    try {
      const body = await response.json();
      message = body.detail ?? body.title ?? message;
    } catch {
      /* response had no JSON body */
    }
    throw new Error(message);
  }

  if (response.status === 204) return undefined as T;
  return (await response.json()) as T;
}

export const api = {
  login: (email: string, password: string) =>
    request<AuthResult>('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    }),
  getCustomers: () => request<Customer[]>('/api/customers'),
  getQuotes: () => request<Quote[]>('/api/quotes'),
  createQuote: (payload: CreateQuotePayload) =>
    request<Quote>('/api/quotes', { method: 'POST', body: JSON.stringify(payload) }),
  getPolicies: () => request<Policy[]>('/api/policies'),
  issuePolicy: (quoteId: string) =>
    request<Policy>('/api/policies', { method: 'POST', body: JSON.stringify({ quoteId }) }),
  payPolicy: (policyId: string, method = 'credit_card') =>
    request<Payment>(`/api/policies/${policyId}/payments`, {
      method: 'POST',
      body: JSON.stringify({ method }),
    }),
};
