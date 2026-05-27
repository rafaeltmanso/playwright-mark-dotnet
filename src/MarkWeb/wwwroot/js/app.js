const API_BASE = 'http://localhost:5001';

const inputTaskName = document.querySelector('.InputNewTask');
const buttonNewTask = document.querySelector('.ButtonNewTask');
const taskList = document.querySelector('.task-list');

async function loadTasks() {
    const response = await fetch(`${API_BASE}/tasks`);
    const tasks = await response.json();
    renderTasks(tasks);
}

function renderTasks(tasks) {
    taskList.innerHTML = '';
    tasks.forEach(task => {
        const item = document.createElement('div');
        item.className = 'listItem_';
        item.dataset.taskId = task.id;

        const toggle = document.createElement('button');
        toggle.className = 'listItemToggle';
        toggle.textContent = task.isDone ? '✓' : '';
        toggle.addEventListener('click', () => toggleTask(task.id));

        const name = document.createElement('p');
        name.textContent = task.name;

        if (task.isDone) {
            name.style.textDecorationLine = 'line-through';
            name.style.color = '#999';
        }

        const del = document.createElement('button');
        del.className = 'DeleteButton';
        del.textContent = '✕';
        del.addEventListener('click', () => deleteTask(task.id, task.name));

        item.appendChild(toggle);
        item.appendChild(name);
        item.appendChild(del);
        taskList.appendChild(item);
    });
}

async function createTask() {
    const name = inputTaskName.value.trim();
    if (!name) {
        inputTaskName.reportValidity();
        return;
    }

    buttonNewTask.disabled = true;

    try {
        const response = await fetch(`${API_BASE}/tasks`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ name })
        });

        if (!response.ok) {
            const data = await response.json();
            await Swal.fire({
                icon: 'error',
                title: 'Oops...',
                text: data.error || 'Erro ao criar tarefa'
            });
            return;
        }

        inputTaskName.value = '';
        await loadTasks();
    } catch {
        await Swal.fire({
            icon: 'error',
            title: 'Oops...',
            text: 'Erro ao conectar com o servidor'
        });
    } finally {
        buttonNewTask.disabled = false;
    }
}

async function toggleTask(id) {
    try {
        const response = await fetch(`${API_BASE}/tasks/${id}/done`, {
            method: 'PUT'
        });

        if (response.ok) {
            await loadTasks();
        }
    } catch {
        console.error('Error toggling task');
    }
}

async function deleteTask(id, name) {
    try {
        const response = await fetch(`${API_BASE}/tasks/${id}`, {
            method: 'DELETE'
        });

        if (response.ok) {
            await loadTasks();
        }
    } catch {
        console.error('Error deleting task');
    }
}

buttonNewTask.addEventListener('click', createTask);
inputTaskName.addEventListener('keypress', (e) => {
    if (e.key === 'Enter') createTask();
});

document.addEventListener('DOMContentLoaded', loadTasks);
