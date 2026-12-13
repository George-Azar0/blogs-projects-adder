import { useState } from 'react';
import { useNavigate } from 'react-router';
import { useAuth } from '../Context/AuthContext';

function LogoutButton() {
  const { logout } = useAuth();
  const navigate = useNavigate();
  const [error, setError] = useState('');

  async function handleLogout() {
    try {
      setError('');

      await logout();

      navigate('/');
    } catch (err) {
      setError(err.message || 'Uitloggen is mislukt.');
    }
  }

  return (
    <>
      <button onClick={handleLogout}>
        Uitloggen
      </button>

      {error && <p role="alert">{error}</p>}
    </>
  );
}

export default LogoutButton;