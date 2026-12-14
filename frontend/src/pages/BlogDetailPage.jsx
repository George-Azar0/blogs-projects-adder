import { useEffect, useState } from "react";
import { Link, useParams } from "react-router";
import { getBlog } from "../api/blogs";
import { useAuth } from "../Context/AuthContext";
import { useNavigate } from "react-router";
import { deleteBlog } from "../api/blogs";

function BlogDetailPage() {
  const { id } = useParams();
  const { canEdit } = useAuth();
  const navigate = useNavigate();
  const [deleteError, setDeleteError] = useState('');
  const [deleting, setDeleting] = useState(false);

  const [blog, setBlog] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [notFound, setNotFound] = useState(false);

  useEffect(() => {
    const controller = new AbortController();

    async function loadBlog() {
      try {
        setLoading(true);
        setError("");
        setNotFound(false);
        setBlog(null);

        const data = await getBlog(id, {
          signal: controller.signal,
        });

        setBlog(data);
      } catch (err) {
        if (err.name !== "AbortError") {
          if (err.status === 404) {
            setNotFound(true);
          } else {
            setError(err.message || "Blog ophalen is mislukt.");
          }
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

  if (loading) {
    return <p role="status">Blog laden...</p>;
  }

  if (notFound) {
    return <p>Dit blog bestaat niet.</p>;
  }

  if (error) {
    return <p role="alert">Fout: {error}</p>;
  }

  if (!blog) {
    return <p>Blog niet beschikbaar.</p>;
  }

  async function handleDelete() {
    const confirmed = window.confirm(
      "Weet je zeker dat je dit blog wilt verwijderen?",
    );

    if (!confirmed) {
      return;
    }

    try {
      setDeleting(true);
      setDeleteError("");

      await deleteBlog(id);

      navigate("/blogs");
    } catch (err) {
      if (err.status === 401) {
        setDeleteError("Je moet ingelogd zijn om dit blog te verwijderen.");
      } else if (err.status === 403) {
        setDeleteError("Je hebt geen rechten om dit blog te verwijderen.");
      } else {
        setDeleteError(err.message || "Blog verwijderen is mislukt.");
      }
    } finally {
      setDeleting(false);
    }
  }
  return (
    <main>
      <h1>{blog.title}</h1>
      <p>{blog.description}</p>
      <p>Datum: {blog.date}</p>
      {canEdit && (
        <p>
          <Link to={`/blogs/${id}/edit`}>Blog bewerken</Link>
        </p>
      )}
      {canEdit && (
        <div>
          <button type="button" onClick={handleDelete} disabled={deleting}>
            {deleting ? "Bezig met verwijderen..." : "Blog verwijderen"}
          </button>

          {deleteError && <p role="alert">{deleteError}</p>}
        </div>
      )}
      <Link to="/blogs">Terug naar blogs</Link>
    </main>
  );
}

export default BlogDetailPage;
