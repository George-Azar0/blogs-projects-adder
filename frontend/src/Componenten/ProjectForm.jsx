import { useState } from 'react';
//
function ProjectForm({
  initialValues = {
    title: '',
    description: '',
    langTypeID: '',
    image: '',
    gitHubUrl: '',
    date: '',
  },
  onSubmit,
  submitLabel = 'Opslaan',
  loading = false,
}) {
  const [title, setTitle] = useState(initialValues.title);
  const [description, setDescription] = useState(initialValues.description);
  const [langTypeID, setLangTypeID] = useState(
    String(initialValues.langTypeID ?? '')
  );
  const [image, setImage] = useState(initialValues.image ?? '');
  const [gitHubUrl, setGitHubUrl] = useState(initialValues.gitHubUrl ?? '');
  const [date, setDate] = useState(initialValues.date);
  const [error, setError] = useState('');

  async function handleSubmit(event) {
    event.preventDefault();
    setError('');

    const project = {
      title,
      description,
      langTypeID: Number(langTypeID),
      image,
      gitHubUrl,
      date,
    };

    try {
      await onSubmit(project);
    } catch (err) {
      if (err.status === 401) {
        setError('Je moet ingelogd zijn om dit project op te slaan.');
      } else if (err.status === 403) {
        setError('Je hebt geen rechten om projecten te beheren.');
      } else {
        setError(err.message || 'Opslaan van het project is mislukt.');
      }
    }
  }

  return (
    <form onSubmit={handleSubmit}>
      <div>
        <label htmlFor="title">Titel</label>
        <input
          id="title"
          type="text"
          value={title}
          onChange={(event) => setTitle(event.target.value)}
          minLength={2}
          maxLength={100}
          required
        />
      </div>

      <div>
        <label htmlFor="description">Beschrijving</label>
        <textarea
          id="description"
          value={description}
          onChange={(event) => setDescription(event.target.value)}
          minLength={10}
          maxLength={300}
          required
        />
      </div>

      <div>
        <label htmlFor="langTypeID">Taaltype-ID</label>
        <input
          id="langTypeID"
          type="number"
          value={langTypeID}
          onChange={(event) => setLangTypeID(event.target.value)}
          min="1"
          step="1"
          required
        />
      </div>

      <div>
        <label htmlFor="image">Afbeelding (optioneel)</label>
        <input
          id="image"
          type="text"
          value={image}
          onChange={(event) => setImage(event.target.value)}
        />
      </div>

      <div>
        <label htmlFor="gitHubUrl">GitHub URL</label>
        <input
          id="gitHubUrl"
          type="url"
          value={gitHubUrl}
          onChange={(event) => setGitHubUrl(event.target.value)}
          maxLength={300}
          required
        />
      </div>

      <div>
        <label htmlFor="date">Datum</label>
        <input
          id="date"
          type="date"
          value={date}
          onChange={(event) => setDate(event.target.value)}
          required
        />
      </div>

      {error && <p role="alert">{error}</p>}

      <button type="submit" disabled={loading}>
        {loading ? 'Bezig met opslaan...' : submitLabel}
      </button>
    </form>
  );
}

export default ProjectForm;
