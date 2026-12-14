import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router';
import { getProject } from '../api/projects';
import { useAuth } from "../Context/AuthContext";
import { useNavigate } from "react-router";
import { deleteProject } from "../api/projects";

function ProjectDetailPage() {
  const { id } = useParams();
  const { canEdit } = useAuth();
  const navigate = useNavigate();
  const [deleteError, setDeleteError] = useState('');
  const [deleting, setDeleting] = useState(false);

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

  async function handleDelete() {
    const confirmed = window.confirm(
      "Weet je zeker dat je dit project wilt verwijderen?",
    );

    if (!confirmed) {
      return;
    }

    try {
      setDeleting(true);
      setDeleteError("");

      await deleteProject(id);

      navigate("/projects");
    } catch (err) {
      if (err.status === 401) {
        setDeleteError("Je moet ingelogd zijn om dit project te verwijderen.");
      } else if (err.status === 403) {
        setDeleteError("Je hebt geen rechten om dit project te verwijderen.");
      } else {
        setDeleteError(err.message || "Project verwijderen is mislukt.");
      }
    } finally {
      setDeleting(false);
    }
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

      {canEdit && (
        <div>
          <Link to={`/projects/${project.id}/edit`}>Project bewerken</Link>
          <button type="button" onClick={handleDelete} disabled={deleting}>
            {deleting ? "Bezig met verwijderen..." : "Project verwijderen"}
          </button>
          {deleteError && <p role="alert">{deleteError}</p>}
        </div>
      )}
      <Link to="/projects">Terug naar projecten</Link>
    </main>
  );
}

export default ProjectDetailPage;
