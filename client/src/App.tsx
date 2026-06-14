import { useEffect, useState, type FormEvent, type ReactNode } from 'react';
import {
  api,
  setToken,
  type AuthResult,
  type Customer,
  type Quote,
  type Policy,
} from './api';

const PRODUCT_TYPES = ['Motor', 'Health', 'Travel', 'Property'];

export default function App() {
  const [auth, setAuth] = useState<AuthResult | null>(null);
  const [error, setError] = useState<string | null>(null);

  if (!auth) {
    return <Login onAuthenticated={(a) => { setToken(a.accessToken); setAuth(a); }} error={error} setError={setError} />;
  }

  return <Dashboard auth={auth} onLogout={() => { setToken(null); setAuth(null); }} />;
}

function Login(props: {
  onAuthenticated: (a: AuthResult) => void;
  error: string | null;
  setError: (m: string | null) => void;
}) {
  const [email, setEmail] = useState('admin@demo.local');
  const [password, setPassword] = useState('Admin@123');
  const [busy, setBusy] = useState(false);

  async function submit(e: FormEvent) {
    e.preventDefault();
    setBusy(true);
    props.setError(null);
    try {
      const result = await api.login(email, password);
      props.onAuthenticated(result);
    } catch (err) {
      props.setError(err instanceof Error ? err.message : 'Login failed');
    } finally {
      setBusy(false);
    }
  }

  return (
    <div className="centered">
      <form className="card" onSubmit={submit}>
        <h1>Insurance Platform Demo</h1>
        <p className="muted">Sign in with a seeded account.</p>
        <label>Email<input value={email} onChange={(e) => setEmail(e.target.value)} /></label>
        <label>Password<input type="password" value={password} onChange={(e) => setPassword(e.target.value)} /></label>
        <button disabled={busy} type="submit">{busy ? 'Signing in…' : 'Sign in'}</button>
        {props.error && <p className="error">{props.error}</p>}
        <p className="muted small">admin@demo.local / Admin@123 · agent@demo.local / Agent@123</p>
      </form>
    </div>
  );
}

function Dashboard(props: { auth: AuthResult; onLogout: () => void }) {
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [quotes, setQuotes] = useState<Quote[]>([]);
  const [policies, setPolicies] = useState<Policy[]>([]);
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  // Quote form state
  const [customerId, setCustomerId] = useState('');
  const [productType, setProductType] = useState('Motor');
  const [coverageAmount, setCoverageAmount] = useState(500000);
  const [durationMonths, setDurationMonths] = useState(12);
  const [riskFactor, setRiskFactor] = useState(1.2);

  async function refresh() {
    try {
      const [c, q, p] = await Promise.all([api.getCustomers(), api.getQuotes(), api.getPolicies()]);
      setCustomers(c);
      setQuotes(q);
      setPolicies(p);
      if (c.length && !customerId) setCustomerId(c[0].id);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load data');
    }
  }

  useEffect(() => { void refresh(); /* eslint-disable-next-line */ }, []);

  async function run(action: () => Promise<string>) {
    setError(null);
    setMessage(null);
    try {
      setMessage(await action());
      await refresh();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Action failed');
    }
  }

  return (
    <div className="layout">
      <header>
        <div>
          <strong>Insurance Platform Demo</strong>
          <span className="muted"> · {props.auth.fullName} ({props.auth.role})</span>
        </div>
        <button className="ghost" onClick={props.onLogout}>Sign out</button>
      </header>

      {message && <p className="banner ok">{message}</p>}
      {error && <p className="banner error">{error}</p>}

      <section className="card">
        <h2>Create a quote</h2>
        <div className="grid">
          <label>Customer
            <select value={customerId} onChange={(e) => setCustomerId(e.target.value)}>
              {customers.map((c) => <option key={c.id} value={c.id}>{c.fullName}</option>)}
            </select>
          </label>
          <label>Product
            <select value={productType} onChange={(e) => setProductType(e.target.value)}>
              {PRODUCT_TYPES.map((t) => <option key={t} value={t}>{t}</option>)}
            </select>
          </label>
          <label>Coverage
            <input type="number" value={coverageAmount} onChange={(e) => setCoverageAmount(Number(e.target.value))} />
          </label>
          <label>Months
            <input type="number" value={durationMonths} onChange={(e) => setDurationMonths(Number(e.target.value))} />
          </label>
          <label>Risk factor
            <input type="number" step="0.1" value={riskFactor} onChange={(e) => setRiskFactor(Number(e.target.value))} />
          </label>
        </div>
        <button
          onClick={() => run(async () => {
            const quote = await api.createQuote({ customerId, productType, coverageAmount, durationMonths, riskFactor });
            return `Quote ${quote.quoteNumber} created — premium ${quote.premium.toLocaleString()}`;
          })}
          disabled={!customerId}
        >
          Get quote
        </button>
      </section>

      <section className="card">
        <h2>Quotes</h2>
        <Table
          headers={['Quote #', 'Customer', 'Product', 'Premium', 'Status', '']}
          rows={quotes.map((q) => [
            q.quoteNumber, q.customerName, q.productType, q.premium.toLocaleString(), q.status,
            q.status === 'Quoted'
              ? <button key="i" className="small" onClick={() => run(async () => {
                  const policy = await api.issuePolicy(q.id);
                  return `Policy ${policy.policyNumber} issued (pending payment)`;
                })}>Issue policy</button>
              : <span key="-" className="muted">—</span>,
          ])}
        />
      </section>

      <section className="card">
        <h2>Policies</h2>
        <Table
          headers={['Policy #', 'Customer', 'Product', 'Premium', 'Status', '']}
          rows={policies.map((p) => [
            p.policyNumber, p.customerName, p.productType, p.premium.toLocaleString(), p.status,
            p.status === 'PendingPayment'
              ? <button key="pay" className="small" onClick={() => run(async () => {
                  const payment = await api.payPolicy(p.id);
                  return `Payment ${payment.status} (ref ${payment.gatewayReference})`;
                })}>Pay premium</button>
              : <span key="-" className="muted">—</span>,
          ])}
        />
      </section>
    </div>
  );
}

function Table(props: { headers: string[]; rows: ReactNode[][] }) {
  if (props.rows.length === 0) return <p className="muted">No records yet.</p>;
  return (
    <table>
      <thead><tr>{props.headers.map((h, i) => <th key={i}>{h}</th>)}</tr></thead>
      <tbody>
        {props.rows.map((row, i) => (
          <tr key={i}>{row.map((cell, j) => <td key={j}>{cell}</td>)}</tr>
        ))}
      </tbody>
    </table>
  );
}
