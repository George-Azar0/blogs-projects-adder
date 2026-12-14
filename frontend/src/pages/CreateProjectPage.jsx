import { useState } from "react";
import { Link, useNavigate } from "react-router";
import { createProject } from "../api/projects";
import ProjectForm from "../Componenten/ProjectForm";

function CreateProjectPage() {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);

  async function handleCreate(project) {
    setLoading(true);

    try {
      await createProject(project);
      navigate("/projects");
    } finally {
      setLoading(false);
    }
  }

  return (
    <main>
      <h1>Nieuw project aanmaken</h1>

      <p>Vul hieronder de gegevens van je nieuwe project in.</p>

      <ProjectForm
        onSubmit={handleCreate}
        submitLabel="Project aanmaken"
        loading={loading}
      />

      <p>
        <Link to="/projects">Terug naar projecten</Link>
      </p>
    </main>
  );
}

export default CreateProjectPage;
