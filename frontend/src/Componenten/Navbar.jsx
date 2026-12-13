
import { Link } from 'react-router';
import { useAuth } from '../Context/AuthContext';
import LogoutButton from './LogoutButton';

function Navbar() {
  const { user, loading } = useAuth();

  return (
    <nav>
      <Link to="/">Home</Link>{' | '}
      <Link to="/projects">Projects</Link>{' | '}
      <Link to="/blogs">Blogs</Link>

      {' | '}

      {loading ? (
        <span>Account laden...</span>
      ) : user ? (
        <>
          <span>
            Ingelogd als {user.email} ({user.roles.join(', ')})
          </span>
          {' | '}
          <LogoutButton />
        </>
      ) : (
        <>
          <Link to="/login">Inloggen</Link>
          {' | '}
          
        </>
      )}
    </nav>
  );
}

export default Navbar;
