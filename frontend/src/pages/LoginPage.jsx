import { useState } from 'react';
import { Link, useNavigate } from 'react-router';
import { useAuth } from '../Context/AuthContext';

function LoginPage() {
  const { login } = useAuth();
  const navigate = useNavigate();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  async function handleSubmit(event) {
    event.preventDefault();

    try {
      setError('');
      setLoading(true);

      await login(email, password);

      navigate('/');
    } catch (err) {
      if (err.status === 401) {
        setError('Onjuist e-mailadres of wachtwoord.');
      } else {
        setError(err.message || 'Inloggen is mislukt.');
      }
    } finally {
      setLoading(false);
    }
  }

  return (
    <main>
      <h1>Inloggen</h1>

      <form onSubmit={handleSubmit}>
        <div>
          <label htmlFor="email">E-mailadres</label>
          <input
            id="email"
            type="email"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            required
          />
        </div>

        <div>
          <label htmlFor="password">Wachtwoord</label>
          <input
            id="password"
            type="password"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            required
          />
        </div>

        {error && <p role="alert">{error}</p>}

        <button type="submit" disabled={loading}>
          {loading ? 'Bezig met inloggen...' : 'Inloggen'}
        </button>
      </form>

      <p>
        Nog geen account? <Link to="/register">Registreren</Link>
      </p>
    </main>
  );
}

export default LoginPage;
