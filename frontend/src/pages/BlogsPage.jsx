import { useEffect, useState } from 'react';
import { Link } from 'react-router';
import { getBlogs } from '../api/blogs';
import { useAuth } from '../Context/AuthContext';

function BlogsPage() {
  const [blogs, setBlogs] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const { canEdit } = useAuth();

  useEffect(() => {
    const controller = new AbortController();

    async function loadBlogs() {
      try {
        setLoading(true);
        setError('');

        const data = await getBlogs({
          signal: controller.signal,
        });

        setBlogs(data);
      } catch (err) {
        if (err.name !== 'AbortError') {
          setError(err.message || 'Blogs ophalen is mislukt.');
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    loadBlogs();

    return () => {
      controller.abort();
    };
  }, []);

  if (loading) {
    return <p role="status">Blogs laden...</p>;
  }

  if (error) {
    return <p role="alert">Fout: {error}</p>;
  }

  if (blogs.length === 0) {
    return <p>Er zijn nog geen blogs beschikbaar.</p>;
  }

  return (
    <main>
      <h1>Blogs</h1>
    {canEdit && (
        <p>
          <Link to="/blogs/create">Nieuw blog aanmaken</Link>
        </p>
      )}
      <ul>
        {blogs.map((blog) => (
          <li key={blog.id}>
            <h2>
              <Link to={`/blogs/${blog.id}`}>
                {blog.title}
              </Link>
            </h2>

            <p>{blog.description}</p>
            <p>Datum: {blog.date}</p>
          </li>
        ))}
      </ul>
    </main>
  );
}

export default BlogsPage;
