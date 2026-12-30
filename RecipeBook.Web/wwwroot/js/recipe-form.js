// Tarif formundaki malzeme satırları: ekleme, çıkarma ve yeniden numaralandırma.
const ingredients = document.querySelector("#ingredients");
const list = ingredients.querySelector(".ingredient-rows");
const template = ingredients.querySelector("template");
const addButton = ingredients.querySelector("#add-ingredient");

// ASP.NET Core satırları adlarındaki sayıdan tanır: Ingredients[0].Name, Ingredients[1].Name...
// Sayılar arada boşluk olmadan gitmeli. 0 ve 2 gelirse 2 numaralı satır kaybolur.
function renumber() {
    [...list.children].forEach((row, index) => {
        row.querySelectorAll("input").forEach(input => {
            input.name = input.name.replace(/\[.*?\]/, `[${index}]`);
        });
    });
}

addButton.addEventListener("click", () => {
    list.append(template.content.cloneNode(true));
    renumber();
    list.lastElementChild.querySelector("input").focus();
});

list.addEventListener("click", event => {
    const button = event.target.closest(".ingredient-row__remove");
    if (!button) return;

    button.closest(".ingredient-row").remove();
    renumber();
    addButton.focus();
});
