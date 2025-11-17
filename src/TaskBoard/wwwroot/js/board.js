// Board drag-and-drop handler for Task Board
(function() {
    let draggedTaskId = null;

    // Set up drag-and-drop event listeners on page load
    document.addEventListener('DOMContentLoaded', function() {
        initializeDragAndDrop();
    });

    function initializeDragAndDrop() {
        // Add drag listeners to all task cards
        const taskCards = document.querySelectorAll('.task-card');
        const taskLists = document.querySelectorAll('.task-list');

        taskCards.forEach(card => {
            card.setAttribute('draggable', 'true');
            card.addEventListener('dragstart', handleDragStart);
            card.addEventListener('dragend', handleDragEnd);
        });

        // Add drop listeners to all task lists (columns)
        taskLists.forEach(list => {
            list.addEventListener('dragover', handleDragOver);
            list.addEventListener('drop', handleDrop);
            list.addEventListener('dragleave', handleDragLeave);
        });
    }

    function handleDragStart(e) {
        draggedTaskId = this.getAttribute('data-task-id');
        this.classList.add('dragging');
        e.dataTransfer.effectAllowed = 'move';
        e.dataTransfer.setData('text/html', this.innerHTML);
    }

    function handleDragEnd(e) {
        this.classList.remove('dragging');
        document.querySelectorAll('.task-list').forEach(list => {
            list.classList.remove('drag-over');
        });
    }

    function handleDragOver(e) {
        e.preventDefault();
        e.dataTransfer.dropEffect = 'move';
        this.classList.add('drag-over');
    }

    function handleDragLeave(e) {
        // Only remove class if we're actually leaving the element
        if (e.target === this) {
            this.classList.remove('drag-over');
        }
    }

    function handleDrop(e) {
        e.preventDefault();
        this.classList.remove('drag-over');

        if (!draggedTaskId) return;

        // Get the target column's status
        const columnElement = this.closest('.board-column');
        const newStatus = columnElement ? columnElement.getAttribute('data-status') : null;

        if (newStatus) {
            // Notify server of status change via fetch API
            updateTaskStatus(draggedTaskId, newStatus);
        }

        draggedTaskId = null;
    }

    function updateTaskStatus(taskId, newStatus) {
        const payload = {
            status: newStatus
        };

        fetch(`/api/tasks/${taskId}`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(payload)
        })
            .then(response => {
                if (!response.ok) {
                    console.error('Failed to update task status', response.status);
                }
                // Refresh the page or update UI via Blazor
                window.location.reload();
            })
            .catch(error => console.error('Error updating task:', error));
    }

    // Re-initialize drag-and-drop when Blazor re-renders
    if (window.Blazor) {
        window.addEventListener('blazor:navigated', function() {
            initializeDragAndDrop();
        });
    }
})();
