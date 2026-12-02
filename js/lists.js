// Lists page: reactive filtering and simple placeholder list creation.
document.addEventListener("DOMContentLoaded", () => {
  const search = document.getElementById("list-search");
  const grid = document.getElementById("lists-grid");
  const newListButton = document.getElementById("new-list-button");

  let lists = Array.from({ length: 6 }, (_, index) => ({
    id: index + 1,
    name: `List ${index + 1}`
  }));

  function render() {
    const term = search.value.trim().toLowerCase();
    const filtered = lists.filter(list => list.name.toLowerCase().includes(term));

    grid.innerHTML = filtered.map(list =>
      `<button class="list-item" type="button" data-list-id="${list.id}">${list.name}</button>`
    ).join("");

    if (!filtered.length) {
      grid.innerHTML = '<p class="empty-message">No lists found.</p>';
    }
  }

  search.addEventListener("input", render);

  newListButton.addEventListener("click", () => {
    const nextId = Math.max(0, ...lists.map(list => list.id)) + 1;
    lists.push({ id: nextId, name: `List ${nextId}` });
    render();
  });

  grid.addEventListener("click", event => {
    const listButton = event.target.closest("[data-list-id]");
    if (!listButton) return;

    const selected = lists.find(list => list.id === Number(listButton.dataset.listId));
    sessionStorage.setItem("selectedListName", selected.name);
    sessionStorage.setItem("selectedListId", String(selected.id));
    window.location.href = "list-games.html";
  });

  render();
});
