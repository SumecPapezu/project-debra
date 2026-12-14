(() => {
    const list = document.querySelector("[data-record-list]");
    const editor = document.querySelector("[data-editor]");
    const form = document.querySelector("[data-record-form]");

    if (!list || !editor || !form) {
        return;
    }

    const editorTitle = editor.querySelector("[data-editor-title]");
    const idField = form.querySelector('input[type="hidden"][name$="Id"]');
    const fields = () => Array.from(form.querySelectorAll("[name]"));
    const fieldName = (field) => field.name.split(".").pop();

    const setEditorVisible = (visible) => {
        editor.classList.toggle("is-visible", visible);
        if (!visible) {
            form.reset();
        }
    };

    document.querySelector("[data-new-record]")?.addEventListener("click", () => {
        form.reset();
        idField.value = "0";
        form.querySelectorAll('input[name$=".SelectedCategoryIds"]').forEach((field) => {
            field.checked = false;
        });
        editorTitle.textContent = `New ${form.querySelector('[name$=".CategoryName"]') ? "category" : "product"}`;
        setEditorVisible(true);
        editor.scrollIntoView({ behavior: "smooth", block: "start" });
        form.querySelector('input:not([type="hidden"]), textarea, select')?.focus();
    });

    list.addEventListener("click", (event) => {
        const button = event.target.closest("[data-edit-record]");
        if (!button) {
            return;
        }

        const row = button.closest("tr");
        idField.value = row.dataset.id;
        const selectedCategoryIds = row.querySelector('[data-field="CategoryIds"]')
            ?.dataset.value.split(",").filter(Boolean) ?? [];
        fields().forEach((field) => {
            if (field.name === "__RequestVerificationToken") {
                return;
            }

            const name = fieldName(field);
            if (name === "SelectedCategoryIds") {
                field.checked = selectedCategoryIds.includes(field.value);
            } else if (name !== "ProductId" && name !== "CategoryId") {
                field.value = row.querySelector(`[data-field="${name}"]`)?.dataset.value
                    ?? row.querySelector(`[data-field="${name}"]`)?.textContent.trim()
                    ?? "";
            }
        });

        editorTitle.textContent = "Edit details";
        setEditorVisible(true);
        editor.scrollIntoView({ behavior: "smooth", block: "start" });
    });

    editor.querySelectorAll("[data-close-editor], [data-cancel-editor]").forEach((button) => {
        button.addEventListener("click", () => setEditorVisible(false));
    });
})();
