import { useState } from 'react';
import { createTask } from '../api/taskApi';

export default function CreateTaskForm({ taskTypes, users, onCreated }) {
  const [taskType, setTaskType] = useState('');
  const [title, setTitle] = useState('');
  const [assignedUserId, setAssignedUserId] = useState('');
  const [error, setError] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    try {
      await createTask({ taskType, title, assignedUserId });
      setTitle('');
      setTaskType('');
      setAssignedUserId('');
      onCreated();
    } catch (err) {
      setError(err.message);
    }
  };

  return (
    <form onSubmit={handleSubmit} className="card form-card">
      <h3>Create Task</h3>
      {error && <div className="error">{error}</div>}

      <div className="form-group">
        <label>Task Type</label>
        <select value={taskType} onChange={(e) => setTaskType(e.target.value)} required>
          <option value="">-- Select --</option>
          {taskTypes.map((t) => (
            <option key={t.typeName} value={t.typeName}>
              {t.typeName}
            </option>
          ))}
        </select>
      </div>

      <div className="form-group">
        <label>Title</label>
        <input
          type="text"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          placeholder="Enter task title..."
          required
        />
      </div>

      <div className="form-group">
        <label>Assigned User</label>
        <select
          value={assignedUserId}
          onChange={(e) => setAssignedUserId(e.target.value)}
          required
        >
          <option value="">-- Select --</option>
          {users.map((u) => (
            <option key={u.id} value={u.id}>
              {u.name}
            </option>
          ))}
        </select>
      </div>

      <div className="form-actions">
        <button type="submit" className="btn btn-primary">
          Create Task
        </button>
      </div>
    </form>
  );
}
