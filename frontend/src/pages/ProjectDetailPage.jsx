import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router';
import { getProject } from '../api/projects';

function ProjectDetailPage() {
  const { id } = useParams();

  const [project, setProject] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [notFound, setNotFound] = useState(false);

  useEffect(() => {
    const controller = new AbortController();

    async function loadProject() {
      try {
        setLoading(true);
        setError('');
        setNotFound(false);
        setProject(null);

        const data = await getProject(id, {
          signal: controller.signal,
        });

        setProject(data);
      } catch (err) {
        if (err.name !== 'AbortError') {
          if (err.status === 404) {
            setNotFound(true);
          } else {
            setError(err.message || 'Project ophalen is mislukt.');
          }
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    loadProject();

    return () => {
      controller.abort();
    };
  }, [id]);

  if (loading) {
    return <p role="status">Project laden...</p>;
  }

  if (notFound) {
    return <p>Dit project bestaat niet.</p>;
  }

  if (error) {
    return <p role="alert">Fout: {error}</p>;
  }

  if (!project) {
    return <p>Project niet beschikbaar.</p>;
  }

  return (
    <main>
      <h1>{project.title}</h1>

      <p>{project.description}</p>
      <p>Programmeertaal ID: {project.langTypeID}</p>
      <p>Datum: {project.date}</p>

      {project.image && (
        <img src={project.image} alt={project.title} />
      )}

      <p>
        <a href={project.gitHubUrl} target="_blank" rel="noreferrer">
          Bekijk op GitHub
        </a>
      </p>

      <Link to="/projects">Terug naar projecten</Link>
    </main>
  );
}

export default ProjectDetailPage;
