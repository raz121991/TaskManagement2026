import { useState, useEffect } from 'react';
import { getUsers } from './api/userApi';
import { getTaskTypes, getUserTasks, getTask } from './api/taskApi';
import TaskList from './components/TaskList';
import CreateTaskForm from './components/CreateTaskForm';
import TaskCard from './components/TaskCard';
import './App.css';

export default function App() {
  const [users, setUsers] = useState([]);
  const [taskTypes, setTaskTypes] = useState([]);
  const [selectedUserId, setSelectedUserId] = useState('');
  const [tasks, setTasks] = useState([]);
  const [selectedTask, setSelectedTask] = useState(null);
  const [view, setView] = useState('list');

  useEffect(() => {
    getUsers().then(setUsers).catch(console.error);
    getTaskTypes().then(setTaskTypes).catch(console.error);
  }, []);

  useEffect(() => {
    if (users.length > 0 && !selectedUserId) {
      setSelectedUserId(users[0].id);
    }
  }, [users, selectedUserId]);

  useEffect(() => {
    if (selectedUserId) {
      getUserTasks(selectedUserId).then(setTasks).catch(console.error);
    }
  }, [selectedUserId]);

  const refreshTasks = () => {
    if (selectedUserId) {
      getUserTasks(selectedUserId).then(setTasks).catch(console.error);
    }
  };

  const refreshAndShowDetail = async () => {
    refreshTasks();
    if (selectedTask) {
      try {
        const updated = await getTask(selectedTask.id);
        setSelectedTask(updated);
      } catch {
        setView('list');
        setSelectedTask(null);
      }
    }
  };

  return (
    <div className="app-container">
      <h1>Task Management</h1>

      <div className="toolbar">
        <label>
          User:
          <select
            value={selectedUserId}
            onChange={(e) => {
              setSelectedUserId(e.target.value);
              setView('list');
              setSelectedTask(null);
            }}
          >
            {users.map((u) => (
              <option key={u.id} value={u.id}>
                {u.name}
              </option>
            ))}
          </select>
        </label>

        <div className="toolbar-spacer" />

        <button
          className={`btn ${view === 'list' ? 'btn-primary' : ''}`}
          onClick={() => {
            setView('list');
            setSelectedTask(null);
            refreshTasks();
          }}
        >
          My Tasks
        </button>

        <button
          className={`btn ${view === 'create' ? 'btn-primary' : ''}`}
          onClick={() => {
            setView('create');
            setSelectedTask(null);
          }}
        >
          + Create Task
        </button>
      </div>

      {view === 'list' && (
        <TaskList
          tasks={tasks}
          taskTypes={taskTypes}
          onSelectTask={(task) => {
            setSelectedTask(task);
            setView('detail');
          }}
        />
      )}

      {view === 'create' && (
        <CreateTaskForm
          taskTypes={taskTypes}
          users={users}
          currentUserId={selectedUserId}
          onCreated={() => {
            refreshTasks();
            setView('list');
          }}
        />
      )}

      {view === 'detail' && selectedTask && (
        <TaskCard
          task={selectedTask}
          taskTypes={taskTypes}
          users={users}
          onUpdated={refreshAndShowDetail}
          onBack={() => {
            setView('list');
            setSelectedTask(null);
            refreshTasks();
          }}
        />
      )}
    </div>
  );
}
