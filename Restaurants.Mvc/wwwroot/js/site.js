(function () {
    "use strict";

    const root = document.documentElement;

    document.querySelectorAll("[data-theme-toggle]").forEach(function (button) {
        button.addEventListener("click", function () {
            const next = root.getAttribute("data-bs-theme") === "dark" ? "light" : "dark";
            root.setAttribute("data-bs-theme", next);
            try {
                localStorage.setItem("theme", next);
            } catch (e) { }
        });
    });

    document.querySelectorAll("[data-dismiss-alert]").forEach(function (button) {
        button.addEventListener("click", function () {
            button.closest(".app-alert").remove();
        });
    });

    document.querySelectorAll("[data-auto-dismiss]").forEach(function (alert) {
        setTimeout(function () {
            alert.style.transition = "opacity .4s ease";
            alert.style.opacity = "0";
            setTimeout(function () { alert.remove(); }, 400);
        }, 6000);
    });

    document.querySelectorAll("[data-confirm]").forEach(function (form) {
        form.addEventListener("submit", function (event) {
            if (!window.confirm(form.getAttribute("data-confirm"))) {
                event.preventDefault();
            }
        });
    });
})();
