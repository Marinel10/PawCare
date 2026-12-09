$(document).ready(function () {

    const dateInput = $("#appointmentDate");
    const availableHours = $("#availableHours");
    const hoursMessage = $("#hoursMessage");
    const startTimeInput = $("#StartTime");

    const appointmentId = $("#Id").val();

    let currentRequest;

    function loadAvailableHours(selectedDate, selectedTime = "") {

        if (currentRequest) {
            currentRequest.abort();
        }

        availableHours.empty();
        startTimeInput.val("");

        hoursMessage
            .removeClass("text-danger")
            .addClass("text-muted");

        if (!selectedDate) {
            hoursMessage.text("Select a date to view available hours.");
            return;
        }

        // Check for non-working days
        const dayOfWeek = new Date(`${selectedDate}T00:00:00`).getDay();

        if (dayOfWeek === 0 || dayOfWeek === 6) {

            hoursMessage
                .text("The clinic is closed on weekends.")
                .removeClass("text-muted")
                .addClass("text-danger");

            return;
        }

        hoursMessage.text("Loading available hours...");

        currentRequest = $.ajax({

            url: "/api/AppointmentApi/GetAvailableHours",
            method: "GET",

            data: {
                date: selectedDate,
                appointmentId: appointmentId
            },

            success: function (response) {

                if (response.length === 0) {

                    hoursMessage.text(
                        "No available hours for the selected date."
                    );

                    return;
                }

                hoursMessage.text("Please select an available hour.");

                for (const hour of response) {

                    const button = $("<button>")
                        .attr("type", "button")
                        .addClass("btn btn-outline-info")
                        .text(hour);

                    button.on("click", function () {

                        availableHours.find("button")
                            .removeClass("btn-info")
                            .addClass("btn-outline-info");

                        $(this)
                            .removeClass("btn-outline-info")
                            .addClass("btn-info");

                        startTimeInput.val(`${selectedDate}T${hour}`);

                        hoursMessage.text(`Selected time: ${hour}`);
                    });

                    availableHours.append(button);

                    // Restore selected time on Edit
                    if (hour === selectedTime) {
                        button.trigger("click");
                    }
                }
            },

            error: function (xhr, textStatus) {

                if (textStatus === "abort") {
                    return;
                }

                let errorMessage = "Unable to load available hours.";

                console.error("Raw Response:", xhr.responseText);

                if (xhr.responseJSON) {

                    errorMessage =
                        xhr.responseJSON.title ||
                        xhr.responseJSON.message ||
                        errorMessage;
                }

                hoursMessage
                    .text(errorMessage)
                    .removeClass("text-muted")
                    .addClass("text-danger");

                Swal.fire("Error!", errorMessage, "error");
            }
        });
    }

    // Load available hours when date changes
    dateInput.on("change", function () {

        const selectedDate = $(this).val();

        loadAvailableHours(selectedDate);
    });

    // Restore existing date and time on Edit
    if (startTimeInput.val()) {

        const [date, time] = startTimeInput.val().split("T");

        if (date && time && date >= dateInput.attr("min")) {

            dateInput.val(date);

            loadAvailableHours(date, time.substring(0, 5));
        }
    }

    // Validate selected appointment time
    startTimeInput.closest("form").on("submit", function (e) {

        if (!startTimeInput.val()) {

            e.preventDefault();

            Swal.fire(
                "Select an appointment time",
                "Please select an available hour.",
                "warning"
            );
        }
    });

});