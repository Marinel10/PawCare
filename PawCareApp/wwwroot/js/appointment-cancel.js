document.querySelectorAll(".cancel-appointment-btn")
    .forEach(button => {

        button.addEventListener("click", async function () {

            const appointmentId = this.dataset.id;

            const result = await Swal.fire({
                title: "Cancel appointment?",
                text: "Are you sure you want to cancel this appointment?",
                icon: "warning",
                showCancelButton: true,
                confirmButtonColor: "#dc3545",
                cancelButtonColor: "#6c757d",
                confirmButtonText: "Yes, cancel it!",
                cancelButtonText: "No, keep it",
                reverseButtons: true
            });

            if (!result.isConfirmed) {
                return;
            }

            this.disabled = true;

            try {
                const token = document.querySelector(
                    'input[name="__RequestVerificationToken"]'
                ).value;

                const response = await fetch(
                    `/api/AppointmentApi/Cancel/${appointmentId}`,
                    {
                        method: "POST",
                        headers: {
                            "RequestVerificationToken": token
                        }
                    }
                );

                if (!response.ok || response.redirected) {
                    throw new Error("Unable to cancel appointment.");
                }

                const data = await response.json();

                await Swal.fire({
                    icon: "success",
                    title: "Cancelled!",
                    text: data.message,
                    confirmButtonText: "OK"
                });

                window.location.reload();

            } catch (error) {

                await Swal.fire({
                    icon: "error",
                    title: "Error!",
                    text: error.message
                });

            } finally {
                this.disabled = false;
            }
        });
    });