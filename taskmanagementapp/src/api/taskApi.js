import { apiFetch } from './apiClient';

export const getTaskTypes = () => apiFetch('/tasks/types');
export const getUserTasks = (userId) => apiFetch(`/tasks/user/${userId}`);
export const getTask = (id) => apiFetch(`/tasks/${id}`);
export const createTask = (data) =>
  apiFetch('/tasks', { method: 'POST', body: JSON.stringify(data) });
export const changeStatus = (id, data) =>
  apiFetch(`/tasks/${id}/status`, { method: 'PUT', body: JSON.stringify(data) });
export const closeTask = (id) =>
  apiFetch(`/tasks/${id}/close`, { method: 'PUT' });
