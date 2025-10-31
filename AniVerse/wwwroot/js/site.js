document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll(".toggle-desc").forEach(function (link) {
        link.addEventListener("click", function () {
            var td = link.parentElement;
            var shortDesc = td.querySelector(".short-desc");
            var fullDesc = td.querySelector(".full-desc");

            if (fullDesc.style.display === "none") {
                fullDesc.style.display = "inline";
                shortDesc.style.display = "none";
                link.textContent = "Daha az göster";
            } else {
                fullDesc.style.display = "none";
                shortDesc.style.display = "inline";
                link.textContent = "Daha fazlasını gör";
            }
        });
    });
});
