// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.



document.addEventListener("DOMContentLoaded", function () {
    const searchInput = document.getElementById("animalSearch");
    const stateFilter = document.getElementById("stateFilter");
    const typeFilter = document.getElementById("typeFilter");
    const ageFilter = document.getElementById("ageFilter");
    const animals = document.querySelectorAll(".animal-item");

    const count = document.getElementById("animalCount");
    const noResults = document.getElementById("noFilterResults");

    if (!searchInput) return;

    function filterAnimals() {
        const search = searchInput.value.toLocaleLowerCase("cs").trim();

        const state = stateFilter?.value || "";
        const type = typeFilter?.value || "";
        const age = ageFilter?.value || "";

        let visibleCount = 0;

        animals.forEach(animal => {
            const name = (animal.dataset.name || "")
                .toLocaleLowerCase("cs");

            const description = (animal.dataset.description || "")
                .toLocaleLowerCase("cs");

            const animalState = animal.dataset.state;
            const animalType = animal.dataset.category;
            const animalAge = Number(animal.dataset.age);

            const matchesSearch =
                name.includes(search) ||
                description.includes(search);

            const matchesState =
                !state || animalState === state;

            const matchesType =
                !type || animalType === type;

            let matchesAge = true;

            if (age === "0-1") {
                matchesAge = animalAge <= 1;
            } else if (age === "2-5") {
                matchesAge = animalAge >= 2 && animalAge <= 5;
            } else if (age === "6+") {
                matchesAge = animalAge >= 6;
            }

            const visible =
                matchesSearch &&
                matchesState &&
                matchesType &&
                matchesAge;

            animal.classList.toggle("d-none", !visible);

            if (visible) visibleCount++;
        });

        if (count) {
            count.textContent = `Počet zvířat: ${visibleCount}`;
        }

        if (noResults) {
            noResults.classList.toggle(
                "d-none",
                visibleCount > 0 || animals.length === 0
            );
        }
    }

    searchInput.addEventListener("input", filterAnimals);
    stateFilter?.addEventListener("change", filterAnimals);
    typeFilter?.addEventListener("change", filterAnimals);
    ageFilter?.addEventListener("change", filterAnimals);

    filterAnimals();
});
