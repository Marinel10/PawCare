const deleteModal = document.getElementById('deleteModal');

if (deleteModal) {

    deleteModal.addEventListener('show.bs.modal', function (event) {

        const button = event.relatedTarget;

        const entityId = button.dataset.entityId;
        const entityName = button.dataset.entityName;
        const entityType = button.dataset.entityType;
        const deleteUrl = button.dataset.deleteUrl;

        const isHardDelete = button.dataset.deleteType === 'hard';

        const form = document.getElementById('deleteForm');
        const title = document.getElementById('deleteModalTitle');
        const warning = document.getElementById('deleteWarning');
        const submitButton = document.getElementById('deleteSubmitButton');

        if (!deleteUrl || !entityId) {
            event.preventDefault();
            return;
        }

        form.action = deleteUrl;

        document.getElementById('deleteEntityId').value = entityId;

        document.getElementById('deleteEntityName').textContent =
            entityName;

        title.textContent = isHardDelete
            ? 'Confirm permanent deletion'
            : 'Confirm deletion';

        warning.className = isHardDelete
            ? 'alert alert-danger mb-0'
            : 'alert alert-warning mb-0';

        warning.textContent = isHardDelete
            ? `This action cannot be undone. The ${entityType} will be permanently removed from the database.`
            : `The ${entityType} will be marked as deleted and can be restored later.`;

        submitButton.textContent = isHardDelete
            ? 'Delete permanently'
            : 'Delete';
    });
}