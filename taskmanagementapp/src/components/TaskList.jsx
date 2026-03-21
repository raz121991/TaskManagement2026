export default function TaskList({ tasks, taskTypes, onSelectTask }) {
  const getStatusName = (task) => {
    const typeMeta = taskTypes.find((t) => t.typeName === task.taskType);
    if (!typeMeta) return `Status ${task.currentStatus}`;
    return typeMeta.statusNames[task.currentStatus] || `Status ${task.currentStatus}`;
  };

  if (tasks.length === 0) {
    return <p className="empty">No tasks assigned to this user yet.</p>;
  }

  return (
    <table className="task-table">
      <thead>
        <tr>
          <th>Title</th>
          <th>Type</th>
          <th>Status</th>
          <th>State</th>
        </tr>
      </thead>
      <tbody>
        {tasks.map((task) => (
          <tr key={task.id} onClick={() => onSelectTask(task)}>
            <td>{task.title}</td>
            <td>{task.taskType}</td>
            <td>{getStatusName(task)}</td>
            <td>
              <span className={`badge ${task.isClosed ? 'badge-closed' : 'badge-open'}`}>
                {task.isClosed ? 'Closed' : 'Open'}
              </span>
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
