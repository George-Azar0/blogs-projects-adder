import { useEffect, useState } from "react";
import { Link, useNavigate, useParams } from "react-router";
import { getProject, updateProject } from "../api/projects";
import ProjectForm from "../Componenten/ProjectForm";

function EditProjectPage() {
  const { id } = useParams();
  const navigate = useNavigate();

  const [project, setProject] = useState(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    const controller = new AbortController();

    async function loadProject() {
      try {
        setLoading(true);
        setError("");

        const data = await getProject(id, {
          signal: controller.signal,
        });

        setProject(data);
      } catch (err) {
        if (err.name !== "AbortError") {
          setError(
            err.status === 404
              ? "Dit project bestaat niet."
              : err.message || "Project ophalen is mislukt.",
          );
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

  async function handleUpdate(updatedProject) {
    setSaving(true);

    try {
      await updateProject(id, updatedProject);
      navigate(`/projects/${id}`);
    } finally {
      setSaving(false);
    }
  }

  if (loading) {
    return <p role="status">Project laden...</p>;
  }

  if (error) {
    return (
      <main>
        <p role="alert">{error}</p>
        <Link to="/projects">Terug naar projecten</Link>
      </main>
    );
  }

  if (!project) {
    return <p>Project niet gevonden.</p>;
  }

  return (
    <main>
      <h1>Project bewerken</h1>

      <ProjectForm
        key={project.id}
        initialValues={{
          title: project.title,
          description: project.description,
          langTypeID: project.langTypeID,
          image: project.image,
          gitHubUrl: project.gitHubUrl,
          date: project.date,
        }}
        onSubmit={handleUpdate}
        submitLabel="Wijzigingen opslaan"
        loading={saving}
      />

      <p>
        <Link to={`/projects/${id}`}>Annuleren</Link>
      </p>
    </main>
  );
}

export default EditProjectPage;
