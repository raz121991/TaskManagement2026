import { useState } from 'react';
import { closeTask } from '../api/taskApi';
import StatusChangeForm from './StatusChangeForm';

export default function TaskCard({ task, taskTypes, users, onUpdated, onBack }) {
  const typeMeta = taskTypes.find((t) => t.typeName === task.taskType);
  const finalStatus = typeMeta?.finalStatus || 1;
  const statusName =
    typeMeta?.statusNames[task.currentStatus] || `Status ${task.currentStatus}`;

  const [action, setAction] = useState(null);
  const [error, setError] = useState('');

  const canAdvance = !task.isClosed && task.currentStatus < finalStatus;
  const canClose = !task.isClosed && task.currentStatus === finalStatus;
  const canReverse = !task.isClosed && task.currentStatus > 1;

  const handleClose = async () => {
    setError('');
    try {
      await closeTask(task.id);
      onUpdated();
    } catch (err) {
      setError(err.message);
    }
  };

  // Build status steps for the progress bar
  const statusSteps = [];
  if (typeMeta) {
    for (let i = 1; i <= finalStatus; i++) {
      statusSteps.push({
        number: i,
        name: typeMeta.statusNames[i] || `Status ${i}`,
        completed: i < task.currentStatus,
        active: i === task.currentStatus,
      });
    }
  }

  return (
    <div className="card task-detail">
      <button className="btn btn-back" onClick={onBack}>
        &larr; Back to List
      </button>

      <h3>{task.title}</h3>

      {/* Status progress bar */}
      {statusSteps.length > 0 && (
        <>
          <div className="status-labels">
            {statusSteps.map((step) => (
              <span
                key={step.number}
                className={`status-label ${step.active ? 'active' : ''}`}
              >
                {step.name}
              </span>
            ))}
          </div>
          <div className="status-bar">
            {statusSteps.map((step, i) => (
              <div className="status-step" key={step.number}>
                <span
                  className={`status-dot ${step.active ? 'active' : ''} ${step.completed ? 'completed' : ''}`}
                >
                  {step.completed ? '✓' : step.number}
                </span>
                {i < statusSteps.length - 1 && (
                  <span
                    className={`status-line ${step.completed ? 'completed' : ''}`}
                  />
                )}
              </div>
            ))}
          </div>
        </>
      )}

      <dl className="task-meta">
        <dt>Type</dt>
        <dd>{task.taskType}</dd>
        <dt>Status</dt>
        <dd>
          {statusName} ({task.currentStatus}/{finalStatus})
        </dd>
        <dt>State</dt>
        <dd>
          <span className={`badge ${task.isClosed ? 'badge-closed' : 'badge-open'}`}>
            {task.isClosed ? 'Closed' : 'Open'}
          </span>
        </dd>
        <dt>Assigned to</dt>
        <dd>{task.assignedUserName}</dd>
      </dl>

      {Object.keys(task.customFields).length > 0 && (
        <div className="custom-fields">
          <h4>Custom Fields</h4>
          <ul>
            {Object.entries(task.customFields).map(([key, val]) => (
              <li key={key}>
                {key}: {val}
              </li>
            ))}
          </ul>
        </div>
      )}

      {error && <div className="error">{error}</div>}

      {!task.isClosed && (
        <div className="task-actions">
          {canAdvance && (
            <button
              className="btn btn-primary"
              onClick={() =>
                setAction({ type: 'advance', targetStatus: task.currentStatus + 1 })
              }
            >
              Advance to{' '}
              {typeMeta?.statusNames[task.currentStatus + 1] ||
                `Status ${task.currentStatus + 1}`}
            </button>
          )}

          {canReverse && (
            <select
              className="btn"
              defaultValue=""
              onChange={(e) => {
                const target = parseInt(e.target.value);
                if (target) setAction({ type: 'reverse', targetStatus: target });
              }}
            >
              <option value="" disabled>
                Move back to...
              </option>
              {Array.from({ length: task.currentStatus - 1 }, (_, i) => i + 1).map(
                (s) => (
                  <option key={s} value={s}>
                    {typeMeta?.statusNames[s] || `Status ${s}`}
                  </option>
                )
              )}
            </select>
          )}

          {canClose && (
            <button className="btn btn-danger" onClick={handleClose}>
              Close Task
            </button>
          )}
        </div>
      )}

      {action && (
        <StatusChangeForm
          key={action.targetStatus}
          task={task}
          targetStatus={action.targetStatus}
          taskTypes={taskTypes}
          users={users}
          onCompleted={() => {
            setAction(null);
            onUpdated();
          }}
          onCancel={() => setAction(null)}
        />
      )}
    </div>
  );
}
