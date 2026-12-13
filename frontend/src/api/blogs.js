import { apiRequest } from './client';

export function getBlogs(options = {}) {
  return apiRequest('/blogs/', options);
}

export function getBlog(id, options = {}) {
  return apiRequest(`/blogs/${id}`, options);
}

export function createBlog(blog) {
  return apiRequest('/blogs/', {
    method: 'POST',
    body: JSON.stringify(blog),
  });
}

export function updateBlog(id, blog) {
  return apiRequest(`/blogs/${id}`, {
    method: 'PUT',
    body: JSON.stringify(blog),
  });
}

export function deleteBlog(id) {
  return apiRequest(`/blogs/${id}`, {
    method: 'DELETE',
  });
}
