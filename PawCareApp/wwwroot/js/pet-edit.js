
const editCard = document.querySelector(".pet-edit-card");

const imageInput = document.getElementById("PetImageUrl");
const imagePreview = document.getElementById("petImagePreview");
const backgroundPreview = document.getElementById("petBlurBackground");
const genderSelect = document.getElementById("Gender");

imageInput.addEventListener("input", function () {
    const url = this.value.trim();

    imagePreview.src = url;
    backgroundPreview.style.backgroundImage =
        `url("${url.replace(/["\\\r\n]/g, "")}")`;
});

const nameInput = document.getElementById("Name");
const namePreview = document.getElementById("petNamePreview");

nameInput.addEventListener("input", function () {
    namePreview.textContent = this.value.trim() || "Your Pet";
});


genderSelect.addEventListener("change", function () {

    const isFemale = this.value === "2";

    editCard.classList.toggle("paw-female", isFemale);

});