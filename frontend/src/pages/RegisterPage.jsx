
import { useState } from 'react';
import { Link, useNavigate } from 'react-router';
import { useAuth } from '../Context/AuthContext';

function RegisterPage() {
  const { register } = useAuth();
  const navigate = useNavigate();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [loading, setLoading] = useState(false);

  async function handleSubmit(event) {
    event.preventDefault();

    setError('');
    setSuccess('');

    if (password !== confirmPassword) {
      setError('De wachtwoorden komen niet overeen.');
      return;
    }

    try {
      setLoading(true);

      await register(email, password);

      setSuccess('Account succesvol aangemaakt! Je kunt nu inloggen.');
      
      setTimeout(() => {
        navigate('/login');
      }, 1500);
    } catch (err) {
      setError(err.message || 'Registreren is mislukt.');
    } finally {
      setLoading(false);
    }
  }

  return (
    <main>
      <h1>Registreren</h1>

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

        <div>
          <label htmlFor="confirmPassword">Herhaal wachtwoord</label>
          <input
            id="confirmPassword"
            type="password"
            value={confirmPassword}
            onChange={(event) => setConfirmPassword(event.target.value)}
            required
          />
        </div>

        {error && <p role="alert">{error}</p>}
        {success && <p role="status">{success}</p>}

        <button type="submit" disabled={loading}>
          {loading ? 'Account aanmaken...' : 'Registreren'}
        </button>
      </form>

      <p>
        Heb je al een account? <Link to="/login">Inloggen</Link>
      </p>
    </main>
  );
}

export default RegisterPage;
