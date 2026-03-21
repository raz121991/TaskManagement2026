import { useState } from 'react';
import { changeStatus } from '../api/taskApi';

export default function StatusChangeForm({
  task,
  targetStatus,
  taskTypes,
  users,
  onCompleted,
  onCancel,
}) {
  const typeMeta = taskTypes.find((t) => t.typeName === task.taskType);
  const requiredFields = typeMeta?.requiredFields[targetStatus] || [];
  const isForward = targetStatus > task.currentStatus;

  const [fields, setFields] = useState(() => {
    const init = {};
    requiredFields.forEach((f) => (init[f] = ''));
    return init;
  });
  const [assignedUserId, setAssignedUserId] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const statusName = typeMeta?.statusNames[targetStatus] || `Status ${targetStatus}`;

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      await changeStatus(task.id, {
        targetStatus,
        assignedUserId,
        customFields: isForward ? fields : {},
      });
      onCompleted();
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <form onSubmit={handleSubmit} className="status-form">
      <h4>
        {isForward ? 'Advance' : 'Move back'} to: {statusName}
      </h4>
      {error && <div className="error">{error}</div>}

      {isForward &&
        requiredFields.map((field) => (
          <div key={field} className="form-group">
            <label>{field}</label>
            <input
              type="text"
              value={fields[field]}
              onChange={(e) => setFields({ ...fields, [field]: e.target.value })}
              placeholder={`Enter ${field}...`}
              required
            />
          </div>
        ))}

      <div className="form-group">
        <label>Assign to User</label>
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
        <button type="submit" className="btn btn-primary" disabled={loading}>
          {loading ? 'Saving...' : isForward ? 'Advance' : 'Move Back'}
        </button>
        {onCancel && (
          <button type="button" className="btn" onClick={onCancel}>
            Cancel
          </button>
        )}
      </div>
    </form>
  );
}
