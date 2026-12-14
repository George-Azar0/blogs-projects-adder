import { useEffect, useState } from "react";
import { Link, useNavigate, useParams } from "react-router";
import { getBlog, updateBlog } from "../api/blogs";
import BlogForm from "../Componenten/BlogForm";

function EditBlogPage() {
  // useParams haalt blog id uit de URL.
  const { id } = useParams();
  const navigate = useNavigate();

  const [blog, setBlog] = useState(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    const controller = new AbortController();

    async function loadBlog() {
      try {
        setLoading(true);
        setError("");

        const data = await getBlog(id, {
          signal: controller.signal,
        });

        setBlog(data);
      } catch (err) {
        if (err.name !== "AbortError") {
          setError(
            err.status === 404
              ? "Dit blog bestaat niet."
              : err.message || "Blog ophalen is mislukt.",
          );
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    loadBlog();

    return () => {
      controller.abort();
    };
  }, [id]);

  async function handleUpdate(updatedBlog) {
    setSaving(true);

    try {
      await updateBlog(id, updatedBlog);
      navigate(`/blogs/${id}`);
    } finally {
      setSaving(false);
    }
  }

  if (loading) {
    return <p role="status">Blog laden...</p>;
  }

  if (error) {
    return (
      <main>
        <p role="alert">{error}</p>
        <Link to="/blogs">Terug naar blogs</Link>
      </main>
    );
  }

  if (!blog) {
    return <p>Blog niet gevonden.</p>;
  }

  return (
    <main>
      <h1>Blog bewerken</h1>

      <BlogForm
        key={blog.id}
        initialValues={{
          title: blog.title,
          description: blog.description,
          date: blog.date,
        }}
        onSubmit={handleUpdate}
        submitLabel="Wijzigingen opslaan"
        loading={saving}
      />

      <p>
        <Link to={`/blogs/${id}`}>Annuleren</Link>
      </p>
    </main>
  );
}

export default EditBlogPage;
