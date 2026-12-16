import { Link, Routes, Route } from 'react-router';

import Navbar from './Componenten/Navbar';

import BlogsPage from './pages/BlogsPage';
import ProjectsPage from './pages/ProjectsPage';

import BlogDetailPage from './pages/BlogDetailPage';
import ProjectDetailPage from './pages/ProjectDetailPage';

import CreateBlogPage from './pages/CreateBlogPage';
import EditBlogPage from './pages/EditBlogPage';

import CreateProjectPage from './pages/CreateProjectPage';
import EditProjectPage from './pages/EditProjectPage';

import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';

function HomePage() {
  return (
    <main>
      <h1>Welkom bij mijn portfolio</h1>
      <p>Bekijk mijn projecten en blogs.</p>
    </main>
);}


function NotFoundPage() {
  return (
    <main>
      <h1>Pagina niet gevonden (404)</h1>
      <Link to="/">Terug naar home</Link>
    </main>
  );
}

function App() {
  return (
    <> <Navbar />

      <Routes>
        <Route path="/" element={<HomePage />} />

        <Route path="/projects" element={<ProjectsPage />} />
        <Route path="/projects/:id" element={<ProjectDetailPage />} />

        <Route path="/blogs" element={<BlogsPage />} />
        <Route path="/blogs/:id" element={<BlogDetailPage />} />

        <Route path="/blogs/create" element={<CreateBlogPage />} />
        <Route path="/blogs/:id/edit" element={<EditBlogPage />} />

        <Route path="/projects/create" element={<CreateProjectPage />} />
        <Route path="/projects/:id/edit" element={<EditProjectPage />} />

        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />

        <Route path="*" element={<NotFoundPage />} />
      </Routes>
      <footer>
        <p>TheCreator API - Online versie 2</p>
      </footer>
    </>
  );
}

export default App;
