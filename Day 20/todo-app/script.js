const form = document.querySelector('#todo-form');
const input = document.querySelector('#todo-input');
const ul = document.querySelector('#todo-list');

form.addEventListener('submit', function(event) {
    event.preventDefault(); // stop page reload

    const task = input.value;

    if (task) {
        const li = document.createElement('li');
        li.textContent = task;
        ul.appendChild(li);
        input.value = '';
    }
});