// Games page: live search and incremental loading of placeholder game tiles.
document.addEventListener("DOMContentLoaded", () => {
  const search = document.getElementById("game-search");
  const grid = document.getElementById("games-grid");
  const scroller = document.getElementById("games-scroll");
  const loadingMessage = document.getElementById("loading-message");

  let searchTerm = "";
  let loadedCount = 12;
  const batchSize = 12;
  let nextGameId = 1;

  // A larger placeholder catalogue stands in for data from a future API.
  const catalogue = Array.from({ length: 240 }, () => ({
    id: nextGameId,
    name: `Game ${nextGameId++}`
  }));

  function getMatches() {
    return catalogue.filter(game => game.name.toLowerCase().includes(searchTerm));
  }

  function render() {
    const matches = getMatches();
    const visibleGames = matches.slice(0, loadedCount);
    grid.innerHTML = visibleGames.map(game =>
      `<button class="game-tile" type="button" data-game-id="${game.id}">${game.name}</button>`
    ).join("");

    if (!visibleGames.length) {
      grid.innerHTML = '<p class="empty-message">No games found.</p>';
    }
    loadingMessage.hidden = true;
  }

  search.addEventListener("input", () => {
    searchTerm = search.value.trim().toLowerCase();
    loadedCount = batchSize;
    scroller.scrollTop = 0;
    render();
  });

  scroller.addEventListener("scroll", () => {
    const nearBottom = scroller.scrollTop + scroller.clientHeight >= scroller.scrollHeight - 100;
    if (nearBottom && loadedCount < getMatches().length) {
      loadingMessage.hidden = false;
      loadedCount = Math.min(loadedCount + batchSize, getMatches().length);
      render();
    }
  });

  render();
});
