// Detay sayfasındaki "Sil" düğmesi onay penceresini açar.
const deleteDialog = document.querySelector("#delete-dialog");

document.querySelector("#open-delete").addEventListener("click", () => {
    deleteDialog.showModal();
});
