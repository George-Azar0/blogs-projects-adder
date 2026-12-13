
import { apiRequest } from './client';

export function getProjects(options = {}) {
  return apiRequest('/projects/', options);
}

export function getProject(id, options = {}) {
  return apiRequest(`/projects/${id}`, options);
}

export function createProject(project) {
  return apiRequest('/projects/', {
    method: 'POST',
    body: JSON.stringify(project),
  });
}

export function updateProject(id, project) {
  return apiRequest(`/projects/${id}`, {
    method: 'PUT',
    body: JSON.stringify(project),
  });
}

export function deleteProject(id) {
  return apiRequest(`/projects/${id}`, {
    method: 'DELETE',
  });
}
