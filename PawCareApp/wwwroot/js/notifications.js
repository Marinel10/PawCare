document.addEventListener("DOMContentLoaded", function () {

    const successMessage = document.getElementById("success-message");
    const errorMessage = document.getElementById("error-message");

    if (successMessage) {
        Swal.fire({
            icon: "success",
            title: "Success!",
            text: successMessage.dataset.message,
            confirmButtonText: "OK",
            timer: 3000,
            timerProgressBar: true
        });
    } else if (errorMessage) {
        Swal.fire({
            icon: "error",
            title: "Error!",
            text: errorMessage.dataset.message,
            confirmButtonText: "OK"
        });
    }
});