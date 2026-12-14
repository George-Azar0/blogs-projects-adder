import { useState } from 'react';

function BlogForm({
  initialValues = {
    title: '',
    description: '',
    date: '',
  },
  onSubmit,
  submitLabel = 'Opslaan',
  loading = false,
}) {
  const [title, setTitle] = useState(initialValues.title);
  const [description, setDescription] = useState(initialValues.description);
  const [date, setDate] = useState(initialValues.date);
  const [error, setError] = useState('');

  async function handleSubmit(event) {
    event.preventDefault();
    setError('');

    try {
      await onSubmit({
        title,
        description,
        date,
      });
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
          maxLength={200}
          required
        />
      </div>

      <div>
        <label htmlFor="description">Beschrijving</label>
        <textarea
          id="description"
          value={description}
          onChange={(event) => setDescription(event.target.value)}
          minLength={2}
          maxLength={200}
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

export default BlogForm;
