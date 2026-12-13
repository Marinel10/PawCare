const speciesSelect = document.getElementById("SpeciesId");
const breedSelect = document.getElementById("BreedId");

speciesSelect.addEventListener("change", async function () {

    const speciesId = this.value;

    breedSelect.innerHTML =
        '<option value="">-- Select Breed --</option>';

    if (!speciesId) {
        return;
    }

    try {
        const response = await fetch(
            `/api/PetsApi/GetPetBreeds?speciesId=${speciesId}`
        );

        if (!response.ok) {
            throw new Error("Unable to load breeds.");
        }

        const breeds = await response.json();

        if (speciesSelect.value !== speciesId) {
            return;
        }

        breeds.forEach(breed => {
            const option = document.createElement("option");

            option.value = breed.id;
            option.textContent = breed.name;

            breedSelect.appendChild(option);
        });

    } catch (error) {
        console.error(error);
    }
});