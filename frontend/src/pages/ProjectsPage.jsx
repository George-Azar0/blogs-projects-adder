import { useEffect, useState } from 'react';
import { Link } from 'react-router';
import { getProjects } from '../api/projects';
import { useAuth } from '../Context/AuthContext';

function ProjectsPage() {
  const [projects, setProjects] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
    const { canEdit } = useAuth();

  useEffect(() => {
    const controller = new AbortController();
    
    async function loadProjects() {
      try {
        setLoading(true);
        setError('');

        const data = await getProjects({
          signal: controller.signal,
        });

        setProjects(data);
      } catch (err) {
        if (err.name !== 'AbortError') {
          setError(err.message || 'Projecten ophalen is mislukt.');
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    loadProjects();

    return () => {
      controller.abort();
    };
  }, []);

  if (loading) {
    return <p role="status">Projecten laden...</p>;
  }

  if (error) {
    return <p role="alert">Fout: {error}</p>;
  }

  if (projects.length === 0) {
    return <p>Er zijn nog geen projecten beschikbaar.</p>;
  }

  return (
    <main>
      <h1>Projecten</h1>
  {canEdit && (
        <p>
          <Link to="/projects/create">Nieuw project aanmaken</Link>
        </p>
      )}
      <ul>
        {projects.map((project) => (
          <li key={project.id}>
            <h2>
              <Link to={`/projects/${project.id}`}>
                {project.title}
              </Link>
            </h2>

            <p>{project.description}</p>
            <p>Programmeertaal: {project.langType}</p>
            <p>Datum: {project.date}</p>
          
          </li>
        ))}
      </ul>
    </main>
  );
}

export default ProjectsPage;
