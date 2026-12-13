import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router';
import { getBlog } from '../api/blogs';

function BlogDetailPage() {
  const { id } = useParams();

  const [blog, setBlog] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [notFound, setNotFound] = useState(false);

  useEffect(() => {
    const controller = new AbortController();

    async function loadBlog() {
      try {
        setLoading(true);
        setError('');
        setNotFound(false);
        setBlog(null);

        const data = await getBlog(id, {
          signal: controller.signal,
        });

        setBlog(data);
      } catch (err) {
        if (err.name !== 'AbortError') {
          if (err.status === 404) {
            setNotFound(true);
          } else {
            setError(err.message || 'Blog ophalen is mislukt.');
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

  return (
    <main>
      <h1>{blog.title}</h1>
      <p>{blog.description}</p>
      <p>Datum: {blog.date}</p>

      <Link to="/blogs">Terug naar blogs</Link>
    </main>
  );
}

export default BlogDetailPage;
