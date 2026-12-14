import { useState } from "react";
import { Link, useNavigate } from "react-router";
import { createBlog } from "../api/blogs";
import BlogForm from "../Componenten/BlogForm";

function CreateBlogPage() {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);

  async function handleCreate(blog) {
    setLoading(true);

    try {
      await createBlog(blog);

      // Na succesvol aanmaken terug naar het blogoverzicht.
      navigate("/blogs");
    } finally {
      setLoading(false);
    }
  }

  return (
    <main>
      <h1>Nieuw blog aanmaken</h1>

      <p>Vul hieronder de gegevens van je nieuwe blog in.</p>

      <BlogForm
        onSubmit={handleCreate}
        submitLabel="Blog aanmaken"
        loading={loading}
      />

      <p>
        <Link to="/blogs">Terug naar blogs</Link>
      </p>
    </main>
  );
}

export default CreateBlogPage;
