// Individual list page: placeholder game tiles and a final add (+) tile.
document.addEventListener("DOMContentLoaded", () => {
  const title = document.getElementById("list-title");
  const grid = document.getElementById("list-games-grid");

  const selectedListName = sessionStorage.getItem("selectedListName") || "List name";
  title.textContent = selectedListName;

  // Placeholder contents for the selected list.
  const listGames = Array.from({ length: 11 }, (_, index) => `Game ${index + 1}`);

  grid.innerHTML = listGames.map(name =>
    `<button class="game-tile" type="button">${name}</button>`
  ).join("") + '<button class="add-tile" type="button" aria-label="Add a game" title="Add a game">+</button>';
});
