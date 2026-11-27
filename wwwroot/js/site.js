// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener("DOMContentLoaded", function () {
    console.log("Healthcare AI site loaded!");

    // logo click eventlistener
    const logo = document.querySelector(".navbar-brand");
    if (logo) {
        logo.addEventListener("click", function () {
            alert("Welcome to Healthcare AI!");
        });
    }

    // upload message
    const messageDiv = document.getElementById("uploadMessage");
    if (messageDiv) {
        const msg = messageDiv.dataset.message;
        if (msg && msg.trim() !== "") {
            const alertBox = document.createElement("div");
            alertBox.textContent = msg;
            alertBox.className = "alert alert-success text-center m-0 rounded-0";
            document.querySelector("main").prepend(alertBox);

            setTimeout(() => {
                alertBox.style.transition = "opacity 1s ease";
                alertBox.style.opacity = "0";
                setTimeout(() => alertBox.remove(), 1000);
            }, 5000);
        }
    }

    // Hover to the ai image block
    const blocks = document.querySelectorAll(".scroll-block, .aiimage-row, .timeline-item");
    if (blocks.length) {
        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.intersectionRatio >= 0.3) {
                    entry.target.classList.add("visible");
                } else {
                    entry.target.classList.remove("visible");
                }
            });
        }, { threshold: [0, 0.3, 1.0] });

        blocks.forEach(block => {
            block.classList.add("reveal");
            observer.observe(block);
        });
    }

    // current time function
    const uploadDateInput = document.querySelector(".aiimage-form[action*='Create'] #UploadDate");
    if (uploadDateInput) {
        const pad = n => (n < 10 ? "0" + n : n);
        const localValue = date =>
            `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`;

        uploadDateInput.value = localValue(new Date());
        uploadDateInput.form.addEventListener("submit", function () {
            uploadDateInput.value = localValue(new Date());
        });
    }

    // ai image check
    document.querySelectorAll("input[type='file'][data-preview]").forEach(input => {
        const preview = document.getElementById(input.dataset.preview);
        if (!preview) return;
        input.addEventListener("change", function () {
            if (input.files && input.files[0]) {
                preview.src = URL.createObjectURL(input.files[0]);
            }
        });
    });
});
